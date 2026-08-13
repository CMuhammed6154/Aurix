# Aurix Secret Yönetimi

Hassas bilgiler kaynak koda (`appsettings*.json`, `launchSettings.json`) yazılmaz.
Okuma sırası her secret için:

1. İlgili `AURIX_*` ortam değişkeni
2. Yapılandırma (Development’ta **User Secrets**, Production’da `Jwt__AdminSecret` vb.)
3. Yoksa uygulama **başlamadan** açık hata mesajı verir

---

## Local geliştirme kurulumu

`Aurix.Api` klasöründe:

```powershell
cd Aurix.Api

dotnet user-secrets set "BaglantiDizeleri:MerkezVeritabani" "Host=localhost;Port=5432;Database=aurix_merkez;Username=postgres;Password=123"
dotnet user-secrets set "Jwt:AdminSecret" "AurixAdminJwtLocalSecretKey-EnAz32Karakter!"
dotnet user-secrets set "Jwt:FirmaSecret" "AurixFirmaJwtLocalSecretKey-EnAz32Karakter!"
dotnet user-secrets set "Sifreleme:BaglantiAnahtari" "AurixLocalGelistirmeAnahtari-Guvenli-2026"
```

Kontrol:

```powershell
dotnet user-secrets list
dotnet run --urls http://localhost:5159
```

> **Önemli:** `Sifreleme:BaglantiAnahtari` / `AURIX_DB_ENCRYPTION_KEY` değeri, daha önce şifrelenmiş firma bağlantılarıyla **aynı** olmalıdır. Değiştirirseniz mevcut `SifreliBaglantiBilgisi` çözülemez.

JWT secret’lar **en az 32 karakter** olmalıdır. Admin ve Firma secret’ları **farklı** tutun.

---

## Production ortam değişkenleri

| Ortam değişkeni | Alternatif (ASP.NET) | Açıklama |
|-----------------|----------------------|----------|
| `AURIX_MERKEZ_BAGLANTI` | `BaglantiDizeleri__MerkezVeritabani` | Merkez PostgreSQL connection string |
| `AURIX_JWT_ADMIN_SECRET` | `Jwt__AdminSecret` | Yönetim paneli JWT imza anahtarı |
| `AURIX_JWT_FIRMA_SECRET` | `Jwt__FirmaSecret` | Firma (Client) JWT imza anahtarı |
| `AURIX_DB_ENCRYPTION_KEY` | `Sifreleme__BaglantiAnahtari` | Firma DB bağlantı şifreleme anahtarı |

Örnek (PowerShell, oturum):

```powershell
$env:AURIX_MERKEZ_BAGLANTI = "Host=...;Database=aurix_merkez;Username=...;Password=..."
$env:AURIX_JWT_ADMIN_SECRET = "<güçlü-admin-secret-32+>"
$env:AURIX_JWT_FIRMA_SECRET = "<güçlü-firma-secret-32+>"
$env:AURIX_DB_ENCRYPTION_KEY = "<üretim-şifreleme-anahtarı>"
```

Linux / Docker:

```bash
export AURIX_MERKEZ_BAGLANTI='Host=...;Database=aurix_merkez;...'
export AURIX_JWT_ADMIN_SECRET='...'
export AURIX_JWT_FIRMA_SECRET='...'
export AURIX_DB_ENCRYPTION_KEY='...'
```

`appsettings.json` içinde yalnızca Issuer, Audience, süreler ve dosya/yedek ayarları kalır; secret yoktur.

---

## Eksik secret hata mesajları

| Eksik ayar | Örnek hata |
|------------|------------|
| Bağlantı dizesi | `Merkez veritabanı bağlantı dizesi tanımlı değil.` + User Secrets / `AURIX_MERKEZ_BAGLANTI` yönergesi |
| Admin JWT | `JWT Admin secret tanımlı değil.` + `Jwt:AdminSecret` / `AURIX_JWT_ADMIN_SECRET` |
| Firma JWT | `JWT Firma (Client) secret tanımlı değil.` + `Jwt:FirmaSecret` / `AURIX_JWT_FIRMA_SECRET` |
| Şifreleme | `Firma bağlantı şifreleme anahtarı tanımlı değil.` + `Sifreleme:BaglantiAnahtari` / `AURIX_DB_ENCRYPTION_KEY` |
| Kısa JWT | `Jwt:AdminSecret en az 32 karakter olmalıdır...` |

Kod: `Aurix.Api/Helpers/GizliAyarOkuyucu.cs`

---

## JWT ayrımı

| Kullanım | Config | Scheme |
|----------|--------|--------|
| Yönetim paneli (Admin) | `Jwt:AdminSecret` | Varsayılan Bearer |
| Firma Client | `Jwt:FirmaSecret` | `FirmaBearer` |

Aynı secret paylaşılmaz; Admin token’ı Firma API’sinde, Firma token’ı Admin API’sinde doğrulanmaz (audience + ayrı imza anahtarı).

---

## Production CORS (frontend origin)

CORS tenant güvenliği değildir. Tenant çözümleme: Host / `X-AltAlanAdi` + Merkez DB.

Production’da `appsettings.Production.json` içinde origin listesi **bilinçli boş** bırakılır (domain uydurulmaz). Deploy sırasında ortam değişkeni ile doldurun:

| Ortam değişkeni | Açıklama |
|-----------------|----------|
| `Cors__IzinliOriginler__0` | Tam origin (örn. `https://www.GERCEK_DOMAIN`) |
| `Cors__IzinliOriginler__1` | Yönetim paneli origin (örn. `https://yonetim.GERCEK_DOMAIN`) |
| `Cors__IzinliHostSonEki__0` | Firma subdomain son eki (örn. `.GERCEK_DOMAIN`) |
| `Cors__HttpsZorunluMu` | Production: `true` |

Kurallar (`CorsOriginKurallari`):

- `AllowAnyOrigin` yok; `AllowCredentials` yok (Bearer `Authorization`)
- Production’da localhost / 127.0.0.1 asla izinli değil
- Host son eki ile yalnızca https (HttpsZorunluMu iken)

Development: `appsettings.Development.json` → Vite portları `5173`–`5175`.

---

## Frontend API URL (Vite)

| Dosya | Değişken |
|-------|----------|
| `Aurix.Client/.env.development` | `VITE_API_URL=http://localhost:5159` |
| `Aurix.Client/.env.production` | `VITE_API_URL=https://API_DOMAIN` (placeholder — gerçek domain ile değiştirin) |
| `Aurix.Admin/.env.development` | `VITE_API_URL`, `VITE_CLIENT_URL` |
| `Aurix.Admin/.env.production` | aynı, production placeholder |

Production build’de `VITE_API_URL` boş bırakılırsa localhost’a düşülmez (`apiAyarlari.ts` + `FrontendApiUrlKurallari`). Frontend env’e JWT/DB secret koymayın (public bundle).
