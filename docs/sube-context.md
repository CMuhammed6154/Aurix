# Aktif Şube Context Sistemi (V1 Sprint 0)

ERP modülü / ekran eklenmedi. Yalnızca şube request bağlamı altyapısı.

## 1. Mevcut yapı (önce)

- JWT: `FirmaId`, `KullaniciId`, çoklu `SubeId` claim (yetkili şubeler)
- Aktif şube yalnızca Client `sessionStorage` (`AktifSubeId`)
- API’ye şube bilgisi gitmiyordu
- Middleware: `IstekId` → `YavasIstek` → Auth → Authorization

## 2. Yeni yapı

### Header

```
X-Sube-Id: {Subeler.Guid}
```

`Subeler.Id` (int) ERP FK için kullanılır; header **Guid** taşır.

### SubeContext

| Alan | Tip | Açıklama |
|------|-----|----------|
| FirmaId | int | JWT |
| KullaniciId | int | JWT |
| SubeId | int | Operasyonel PK |
| SubeGuid | Guid | Header değeri |

### Akış

```
Request → JWT → (Firma JWT ise) X-Sube-Id
  → Guid parse → FirmaSube (merkez) lookup
  → FirmaId eşleşmesi → AktifMi → JWT SubeId yetkisi
  → ISubeContextAccessor.Current
```

- Header **yok**: bağlam boş (mevcut ayar/kullanıcı/rol endpoint’leri çalışmaya devam eder)
- Header **var ama hatalı**: istek reddedilir
- Zorunlu endpoint: `[SubeContextGerekli]` → `ERR_SUBE_REQUIRED`

### Hata kodları

| Kod | HTTP | Durum |
|-----|------|--------|
| `ERR_SUBE_REQUIRED` | 400 | Header yok / geçersiz Guid |
| `ERR_SUBE_YETKI` | 403 | Başka firma, yetkisiz, bulunamadı |
| `ERR_SUBE_PASIF` | 403 | Pasif şube |

### Servis kullanımı

```csharp
public class OrnekServis(ISubeContextAccessor sube)
{
    public void Islem()
    {
        var ctx = sube.Gerekli(); // veya sube.Current
        // ctx.SubeId, ctx.FirmaId, ctx.KullaniciId
    }
}
```

HttpContext’ten şube okunmaz.

### Doğrulama endpoint’i (altyapı)

`GET /api/firma-oturum/sube-baglam` + `[SubeContextGerekli]`  
ERP ekranı değildir; bağlamı doğrulamak içindir.

## 3. Değiştirilen / eklenen dosyalar

**Yeni**

- `Aurix.Api/SubeContext/*`
- `Aurix.Api/Middleware/SubeContextMiddleware.cs`
- `Aurix.Api/Filters/SubeContextGerekliAttribute.cs`
- `Aurix.Api.Tests/SubeContextKurucuTests.cs`

**Güncellenen**

- `Program.cs` (DI + middleware sırası: Auth sonrası)
- `HataKodlari`, `KimlikYardimcisi`, `AurixException`
- Login / oturum şube DTO’larına `SubeGuid`
- Client: `apiIstemci` → `X-Sube-Id`, oturum modeline `SubeGuid`

## 4. Kullanım örneği

```http
GET /api/firma-oturum/sube-baglam
Authorization: Bearer {firmaJwt}
X-Sube-Id: 3fa85f64-5717-4562-b3fc-2c963f66afa6
```

Başarı:

```json
{
  "basarili": true,
  "veri": {
    "firmaId": 1,
    "kullaniciId": 2,
    "subeId": 5,
    "subeGuid": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
  }
}
```

V1 ERP controller örneği:

```csharp
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[SubeContextGerekli]
[FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
public class CariController : ControllerBase { ... }
```

## 5. Test sonuçları

`Aurix.Api.Tests` — **22/22** başarılı (önceki 9 + şube context senaryoları):

1. Geçerli şube → context oluşur  
2. Başka firma şubesi → `ERR_SUBE_YETKI`  
3. Yetkisiz kullanıcı şubesi → `ERR_SUBE_YETKI`  
4. Pasif şube → `ERR_SUBE_PASIF`  
5. Header yok / geçersiz Guid → parse fail / `ERR_SUBE_REQUIRED` (accessor)

Pipeline: Auth → **SubeContextMiddleware** → Authorization → Controllers.
