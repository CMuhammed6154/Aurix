# Aurix — Mimari ve Hazırlık Durumu

**Son güncelleme:** 2026-12-05 (kodla karşılaştırılarak revize edildi; ilk sürüm 2026-08-05 V0 analiziydi)  
**Kapsam:** Mevcut kodun durumu. Yazılı bir roadmap bu repoda yoktur; bu doküman roadmap içermez.

---

## 1. Genel durum

Aurix, çok kiracılı (multi-tenant) kuyumcu ERP'dir. V0 platform iskeleti, V1 ERP modülleri kodda mevcuttur.

| Bileşen | Durum |
|---------|--------|
| `Aurix.Domain` | Entity (merkez + firma), `Rules/` iş kuralları, `ValueObjects/` |
| `Aurix.Application` | DTO, arayüzler, servisler, FluentValidation, yetki sabitleri, `CalismaContext` / `SubeContext` |
| `Aurix.Infrastructure` | Dapper repository'ler, merkez `AurixMerkezDbContext` (EF Core), migration çalıştırıcıları, tenant, dış servisler |
| `Aurix.Api` (.NET 8) | 35 controller, dual JWT, `ApiYanit` zarfı, middleware ve filtreler |
| `Aurix.Admin` (React 19 / Vite 8, port 5173) | Firma, şube, lisans, lisans paketi, sistem yöneticisi, güncelleme, sistem/hata logu, yedekleme, ayar |
| `Aurix.Client` (React 19 / Vite 8, port 5174) | Cari, ürün, tamir, stok, alış, satış, kasa, banka, kur, rapor, duyuru, kullanıcı/rol, firma ayarları |
| `Aurix.Api.Tests` | 943 test (domain kuralları, yardımcılar, kaynak taramaları); gerçek DB veya HTTP entegrasyon testi yok |
| `docs/` + `sql/` | Platform standartları, `sql/aurix_sema.sql` referans şeması ve modül script'leri |

## 2. Mimari özeti

- **Katmanlar:** Domain ← Application ← Infrastructure ← Api. Controller → Application servisi → Repository.
- **Merkez DB (`aurix_merkez`):** Firma, Lisans, LisansPaketi, SistemYoneticisi (+ refresh token), FirmaSube, Guncelleme, SistemAyar, SistemLog, HataLog, YedekKayit, YedeklemeAyar, Bildirimler, DosyaBilgileri, SistemVersiyonlari.
- **Firma DB (firma başına ayrı veritabanı):** `Subeler`, kullanıcı/rol/yetki, `Cari*`, `Urun*`, `Stok*`, `Kasa*`, `BankaHesap/Hareket`, `Satis*`, `Alis*`, `Kur`, `FiyatListesi*`, `Tamir`, muhasebe entegrasyon tabloları vb. Veri erişimi Dapper ile (EF yalnızca merkezde).
- **Tenant:** `TenantMiddleware` `X-AltAlanAdi` header'ı veya host alt alanından firmayı çözer; firma aktif ve lisans geçerli olmalıdır. Firma bağlantısı merkezde şifreli saklanır (`BaglantiSifrelemeYardimcisi`), `TenantContext` ile kullanılır.
- **Kimlik:** Admin ve Firma için ayrı JWT şeması ve ayrı secret (`Jwt:AdminSecret`, `Jwt:FirmaSecret`); refresh token'lar hash'li saklanır.
- **Şube:** `X-Sube-Id` header'ı + `SubeContextMiddleware` + sunucu tarafı şube yetki doğrulaması (`SubeContextDogrulayici`).
- **Güvenlik katmanları:** login rate limit (`RateLimiting`), başarısız giriş kilidi (`GirisGuvenlik`), PBKDF2 parola, `HassasVeriTemizleyici`, dosya uzantı allowlist, CORS allowlist (`AllowAnyOrigin` yok).
- **İzlenebilirlik:** SistemLog, HataLog, yavaş istek (`YavasIstekMiddleware`), `X-Istek-Id`.
- **Arka plan servisleri:** yedekleme zamanlayıcı, muhasebe gönderimi, otomatik kur güncelleme.

## 3. Migration durumu

- **Kaynaklar:** firma migration'ları `FirmaMigrasyonKayitDefteri.Gomulu` (versiyon 1–103), merkez migration'ları `MerkezMigrasyonKayitDefteri.Gomulu` (001–002), referans şema `sql/aurix_sema.sql`. Ayrı migration klasörü kullanılmaz (bkz. `firma-db-migrasyon.md`).
- **Merkez:** API her açılışta eksik merkez migration'ını uygular.
- **Firma:** yeni firma oluşturulurken şema kurulur, baseline yazılır, ardından eksik migration'lar sırayla uygulanır. Hata olursa oluşturulan firma veritabanı ve merkez kayıtları geri alınır.
- **Doğrulama (2026-12-05):** geçici bir veritabanında akış uçtan uca denendi; 2–103 arası 32 migration sırayla ve hatasız uygulandı, `SistemVersiyon` kaydında başarısız satır yok. Admin panelinden oluşturulan gerçek bir firmada da son versiyon 103, başarısız kayıt 0.
- **Düzeltilen hata:** 103 migration'ında `SELECT DISTINCT ... NULL` ifadesi `UstGrupId` kolonuna text olarak gidiyordu (`42804`); `NULL::INTEGER` ile giderildi (`aurix_sema.sql` dahil).
- **Not:** 010 ve 020 migration'ları, sonraki migration'lar tamamlandıktan sonra elle yeniden çalıştırılırsa `MuhasebeKodu` kolonu bulunamadığı için hata verir. Migration'lar sürüme göre bir kez uygulandığından normal akışı etkilemez.

## 4. Güçlü yönler

1. Katmanlı mimari ve ortak API standardı (`ApiYanit`, FluentValidation 422, global exception handler).
2. Tenant izolasyonu: tenant çözümleme, bağlantı doğrulama (`TenantBaglantiGuvenligi`), şifreli firma bağlantısı.
3. Yetki standardı: `SistemYoneticisi` / `FirmaKullanici` / `FirmaYoneticisi` politikaları, `YetkiKodlari`.
4. Şube bağlamının HTTP'ye taşınması ve sunucuda doğrulanması.
5. Firma DB transaction altyapısı (`FirmaDbTransactionServisi`, bkz. `firma-db-transaction.md`) ve ortak repository temeli (`FirmaDbRepositoryTemeli`).
6. Secret'ların User Secrets / `AURIX_*` ortam değişkenlerinden okunması; `appsettings` içinde gizli değer yok.
7. Geniş birim test kapsamı (943 test).

## 5. Bilinen eksikler ve riskler

| Seviye | Madde |
|--------|--------|
| Orta | Entegrasyon testi yok (gerçek DB, HTTP, tenant akışı); testler birim düzeyinde. |
| Orta | Production CORS listesi `appsettings.json` içinde boş; deploy'da tanımlanmalı (boşsa başlangıçta uyarı loglanır). |
| Orta | `appsettings.json` içindeki `pg_dump` / `pg_restore` yolları Windows'a sabit (`C:\psql\18\bin`). |
| Orta | Merkez veritabanı otomatik yedeği kapalı (`YedeklemeAyar`, merkez için `AktifMi = false`); sonraki iş olarak planlandı. |
| Düşük | Log (SistemLog / HataLog) için saklama/arşiv politikası kodda bulunamadı; yedeklerde `SaklamaGunSayisi` var. |
| Düşük | Yüklenen dosyalarda içerik (magic-byte) doğrulaması bulunamadı; uzantı allowlist ve boyut sınırı var. |
| Düşük | Bazı büyük ADO servisleri (`FirmaKullaniciYonetimServisi`, `FirmaKimlikDogrulamaServisi`, `YedeklemeService`). |
| Düşük | Lisans modül kısıtı `FirmaYetkiGerekliAttribute` içinde okunuyor; tüm uç noktalarda uygulanıp uygulanmadığı doğrulanmadı. |
| Düşük | Client JS paketi yaklaşık 718 kB (Vite boyut uyarısı). |

## 6. Bağımlılık güvenliği

- NuGet: restore ve build hatasız, bilinen derleme uyarısı 1 (`KurOtomatikGuncellemeServisi.cs` olası null).
- npm: Admin ve Client'ta `npm audit fix` (semver uyumlu) ile `vite` 8.4.x, `react-router-dom` 7.18.7 ve geçişli paketler güncellendi; `npm audit` 0 açık gösteriyor. `package.json` değişmedi, yalnızca `package-lock.json`.

## 7. Geliştirmeye başlarken

- Yeni ERP modülü: `FirmaMigrasyonKayitDefteri.Gomulu` + `sql/aurix_sema.sql` birlikte güncellenir; seçmeli alanlar Ayarlar > Tanımlamalar tablolarından gelir (bkz. `CLAUDE.md`, `.cursor/rules`).
- Cari grubu bu kurala uyar: `CariGrubu` tanım tablosu (migration 083), `Cari.CariGrubuId` FK, Tanımlamalar sekmesinde CRUD ve pasife alma, formda Select. Eski `Cari.CariGrubu` metin kolonu geçiş için tutulur.
- API çalışırken `dotnet build` DLL kilidi verir; önce API sürecini durdurun.

---

*Bu doküman mevcut kodla doğrulanan bilgileri içerir; doğrulanmayan noktalar açıkça belirtilmiştir.*
