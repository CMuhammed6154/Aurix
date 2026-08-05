# Aurix V0 — Release Readiness (Yayın Hazırlığı)

**Tarih:** 2026-08-05  
**Kapsam:** Yalnızca analiz. Yeni özellik / ekran / modül eklenmedi.  
**Soru:** Aurix V0, V1 Kuyumcu ERP geliştirmesine başlamaya hazır mı?

---

## 1. Genel Değerlendirme

Aurix V0, **çok kiracılı SaaS platform iskeleti** olarak tamamlanmıştır:

| Bileşen | Durum |
|---------|--------|
| `Aurix.Api` (.NET 8) | Merkez + firma DB, dual JWT, operasyonel API’ler |
| `Aurix.Admin` (React 19 / Vite) | Firma, lisans, şube, log, yedek, ayar |
| `Aurix.Client` (React 19 / Vite) | Login, dashboard, ayarlar, kullanıcı/rol, ERP placeholder |
| `Aurix.Api.Tests` | 9 unit test (zarf + validation) |
| `docs/` + `sql/` | Platform standartları ve şema script’leri |

V0 bilerek **Cari / Ürün / Stok / Alış / Satış / Kasa / Rapor** domain tablolarını ve API’lerini içermez. Bu eksiklik değildir; V1 kapsamıdır.

**V1 geliştirmeye hazırlık puanı: 78/100**  
**Public internet prod deploy (ayrı eksen): ~62/100** — V1’e başlamayı engellemez.

---

## 2. Güçlü Yönler

1. **Katmanlı API:** Controller → Service → Repository (merkez); policy ile Admin / Firma ayrımı.
2. **Tenant izolasyonu:** JWT `FirmaId` → şifreli bağlantı → firma DB; dosya sahiplik kontrolü.
3. **Yetki standardı:** `SistemYoneticisi` / `FirmaKullanici` / `FirmaYoneticisi`; `YetkiKodlari` (V1 + legacy); `ERR_YETKI`.
4. **API standardı:** `ApiYanit` zarfı, FluentValidation (422), `X-Istek-Id`, global exception → HataLog.
5. **Şube mimarisi:** Firma `Subeler` operasyonel kaynak; merkez `FirmaSube` mirror; Id hizalama tasarımı.
6. **Sayfalama:** Liste endpoint’lerinde `sayfa` / `sayfaBoyutu` (varsayılan 20, max 100).
7. **Güvenlik temeli:** PBKDF2 şifre, secret’lar User Secrets / `AURIX_*`, hassas veri temizleyici, dosya allowlist.
8. **İzlenebilirlik:** SistemLog, HataLog, YavasIstek (≥1s), YetkiReddi.
9. **Dokümantasyon:** secret, şifre, hassas veri, dosya, yetki, API/validation, şube, performans.
10. **FE iskeleti:** Ortak `ax-*` design system; Admin list/filter standardı; Client route guard’ları.

---

## 3. Tespit Edilen Eksikler

| Seviye | Eksik |
|--------|--------|
| Yüksek | Mevcut ortamlarda `performans_indexleri` / `subeler_v1_migration` uygulanma durumu doğrulanmamış |
| Yüksek | Şube sync hata yutma → merkez ↔ tenant Id drift riski |
| Yüksek | Aktif şube seçimi Client’ta local; API isteklerine taşınmıyor |
| Orta | Entegrasyon / auth / tenant testleri yok |
| Orta | Prod CORS ve API taban URL hâlâ localhost |
| Orta | Login rate-limit / lockout yok |
| Orta | SistemLog / HataLog retention yok |
| Düşük | Bildirim ve yedekleme ayar listelerinde tam sayfalama yok |
| Düşük | FluentValidation tüm yazma DTO’larını kapsamıyor |
| Düşük | Client canlı menüde ERP placeholder’ları yok (route stub var) |

---

## 4. Düzeltilmesi Tavsiye Edilen Noktalar

- Şube senkron başarı/başarısızlık için health veya metrik.
- Refresh token hash + reuse tespiti.
- Admin access token süresi veya admin refresh.
- Upload’da magic-byte / içerik doğrulama.
- Host logger’a giden raw exception scrub.
- `AurixException` ile tutarlı iş kuralı hataları (şu an çoğunlukla `(sonuç, hata)` + 400).
- Çift firma login yüzeyi (`api/auth` vs `api/firma-kimlik`) sadeleştirme.

---

## 5. Teknik Borçlar

- Büyük ADO servisleri (`FirmaKullaniciYonetimServisi`, `FirmaKimlikDogrulamaServisi`, `YedeklemeService`).
- Firma-tenant repository soyutlaması yok.
- Tek proje monolit (Domain/Application ayrımı yok) — V1 modülleri büyüdükçe risk.
- Admin/Client TypeScript / lint tooling farkı.
- Kullanılmayan eski Client menü bileşenleri.
- Cache bilinçli olarak yok (V1 yükünde yeniden değerlendirilecek).

---

## 6. V1 İçin Riskler

| Alan | Risk | Azaltma |
|------|------|---------|
| Cari / Stok / Satış | SubeId olmadan yazım → yeniden yazım | İlk sprint: şube header + sunucu doğrulama |
| Tüm ERP | Şube Id drift | Migration + sync doğrulama |
| Stok / Kasa | Transaction standardı henüz yok | V1’de Npgsql transaction kalıbı |
| Lisanslı modüller | ModulListesi enforce zayıf kalabilir | Paket modül gate |
| Genel | İnce test ağı | En az smoke integration testleri |

**V1 altyapı yeterliliği (modül bazlı):**

| Modül | Altyapı | Not |
|-------|---------|-----|
| Cari | Yeterli başlangıç | Yetki + şube + tenant hazır; tablo/API yok |
| Ürün | Yeterli başlangıç | Aynı |
| Stok | Yeterli başlangıç | Şube + transaction kalıbı şart |
| Alış | Yeterli başlangıç | Cari/Ürün/Stok ile bağımlı tasarım |
| Satış | Yeterli başlangıç | Aynı |
| Kasa | Yeterli başlangıç | Şube + kasa hareket tutarlılığı |
| Raporlama | Kısmen | Okuma modeli ve yetki var; rapor motoru yok |

---

## 7. V1 Öncesi Yapılması Zorunlu İşler

1. Merkez DB’de `sql/performans_indexleri.sql` uygulandığını doğrula.
2. Her mevcut firma DB’de `sql/subeler_v1_migration.sql` (+ seed/sync) uygulandığını doğrula.
3. Örnek firmada `FirmaSube.Id` ↔ `Subeler.Id` eşleşmesini kontrol et.
4. V1 kod standardını kilitle: aktif şube request bağlamı (ör. `X-Sube-Id`) + sunucu tarafı doğrulama (kullanıcının şube yetkisi).
5. **Public prod’a açılacaksa** (V1’den bağımsız): CORS origins, HTTPS API URL, Admin≠Firma secret, login rate-limit.

---

## 8. V1 Öncesi Yapılması Faydalı İşler

- 2–3 integration smoke test (Admin login, Firma login, 403 yetki, tenant dosya).
- Log retention / arşiv politikası.
- Client ERP menü + placeholder hizalama.
- Bildirim listesinde standart sayfalama.
- Bağlantı şifrelemede AES-GCM / bütünlük.
- Yedek zamanlayıcı çok-firma yük gözlemi.

---

## 9. Yayın Hazırlık Puanı (0–100)

| Eksen | Puan | Açıklama |
|-------|------|----------|
| **V1 geliştirmeye hazırlık** | **78** | Platform sözleşmeleri yeterli |
| Public prod deploy | ~62 | CORS/URL/rate-limit eksik |

Puan kırılımı (V1 ekseni): platform +30, güvenlik temeli +20, API/log/sayfalama +15, FE iskeleti +10; eksi test (−8), şube HTTP (−6), ops migration (−5), prod config (−3).

---

## 10. Sonuç

Aurix V0, Kuyumcu ERP’nin kendisi değildir; **üzerine ERP kurulacak çok kiracılı platformdur**. Kimlik, yetki, şube, API standardı, Admin/Client kabukları ve operasyonel servisler yerindedir. Domain tablolarının olmaması V0 için doğrudur.

Ortam migration doğrulaması ve şube request bağlamı V1’in ilk iş paketi olarak ele alınmalıdır; bunlar platformun “yokluğu” değil, V1 başlangıç disiplinidir.

### Karar

**V1 geliştirmesine başlanabilir.**

---

*İnceleme alanları: mimari, güvenlik, veritabanı, API, frontend, performans, log, V1 hazırlık. Kod değişikliği yapılmamıştır.*
