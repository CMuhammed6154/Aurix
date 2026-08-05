# Firma Database Migration ve Sync Kontrol (V1 Sprint 0)

ERP modülü / Cari-Stok-Satış tabloları / yeni iş ekranı eklenmedi. Yalnızca tenant DB sürüm takibi ve şube sync kontrol altyapısı.

## 1. Mevcut migration yapısı (önce)

- Firma DB: `FirmaDatabaseOlusturucu` + `FirmaSemaOlusturucu` ile tek seferlik şema kurulumu
- Merkez DB: EF / SQL script; tenant tarafında sürüm tablosu yoktu
- Şube: `FirmaSube` (merkez mirror) ↔ `Subeler` (firma SoT) senkron servisi vardı; **drift kontrol raporu** yoktu
- Admin firma detayında `DatabaseVersiyon` / `MigrationDurumu` yoktu

## 2. Yeni yapı

### SistemVersiyon (firma DB)

| Alan | Tip |
|------|-----|
| Id | SERIAL PK |
| Versiyon | INTEGER |
| MigrationAdi | VARCHAR(200) |
| UygulamaVersiyonu | VARCHAR(50) |
| BasariliMi | BOOLEAN |
| OlusturmaTarihi | TIMESTAMP |
| HataMesaji | TEXT (opsiyonel; hata kaydı) |

Başarılı versiyonlar için partial unique index: `IX_SistemVersiyon_Versiyon_Basarili`.

### Migration runner

- Kayıt defteri: `FirmaMigrasyonKayitDefteri` (embedded SQL, sıralı versiyon)
- Baseline v1: `20260805_001_SistemVersiyon`
- `DurumGetirAsync`: mevcut versiyon, eksikler, şube sync
- `EksikleriUygulaAsync`: sırayla uygula; hata → `SistemVersiyon` (BasariliMi=false) + HataLog + SistemLog + **dur**
- Yeni firma: şema kurulumu sonrası `BaselineKaydetAsync` (SQL tekrar çalıştırılmaz)

### Şube sync kontrol

Merkez `FirmaSube` ↔ Firma `Subeler` (Id + Guid):

- Eksik şube (merkezde var, firmada yok)
- Fazla şube (firmada var, merkezde yok)
- Id uyuşmazlığı (aynı Id, farklı Guid)

### Admin API (ekran yok; servis hazır)

| Endpoint | Açıklama |
|----------|----------|
| `GET /api/firma/{id}/detay` | `VeritabaniDurum` içinde `DatabaseVersiyon`, `SonMigration`, `MigrationDurumu` |
| `GET /api/firma/{id}/veritabani-durum` | Aynı durum + `SubeSync` |
| `POST /api/firma/{id}/veritabani/migrasyon` | Eksik migration uygula |

`MigrationDurumu`: `Guncel` | `EksikMigrationVar` | `BaglantiYok` | `Hata`  
`SubeSync.Durum`: `Eslesik` | `DriftVar` | `KontrolEdilemedi`

## 3. Değiştirilen / eklenen dosyalar

| Dosya | Değişiklik |
|-------|------------|
| `Aurix.Api/FirmaDatabase/Migrasyon/FirmaMigrasyonKayitDefteri.cs` | Yeni — kayıt defteri |
| `Aurix.Api/FirmaDatabase/Migrasyon/FirmaDbMigrasyonServisi.cs` | Yeni — runner |
| `Aurix.Api/FirmaDatabase/Migrasyon/FirmaSubeSyncKontrolServisi.cs` | Yeni — sync kontrol |
| `Aurix.Api/DTOs/FirmaVeritabaniDurumDto.cs` | Yeni — durum DTO’ları |
| `Aurix.Api/DTOs/FirmaDetayDto.cs` | `VeritabaniDurum` |
| `Aurix.Api/FirmaDatabase/FirmaSemaOlusturucu.cs` | `SistemVersiyon` tablosu |
| `Aurix.Api/Services/FirmaOlusturmaServisi.cs` | Baseline kaydı |
| `Aurix.Api/Services/FirmaYonetimServisi.cs` | Detayda durum |
| `Aurix.Api/Controllers/FirmaController.cs` | durum + migrasyon endpoint |
| `Aurix.Api/Program.cs` | DI |
| `sql/aurix_sema.sql` | SistemVersiyon + tüm CREATE (tek dosya) |
| `Aurix.Api.Tests/FirmaMigrasyonKayitDefteriTests.cs` | Birim testler |
| `docs/firma-db-migrasyon.md` | Bu doküman |

## 4. SQL değişiklikleri

- Yeni firmalar: `FirmaSemaOlusturucu` içinde `SistemVersiyon` + oluşturma sonrası baseline satırı
- Mevcut firmalar: `sql/aurix_sema.sql` BÖLÜM 2 veya `POST .../veritabani/migrasyon` (v1 idempotent CREATE IF NOT EXISTS + başarı kaydı)

## 5. Kullanım senaryosu

1. **Yeni firma** → DB + şema → `BaselineKaydet` → versiyon=1, durum=`Guncel`
2. **Admin detay** → `GET /api/firma/{id}/detay` → `VeritabaniDurum.DatabaseVersiyon` / `SonMigration` / `MigrationDurumu`
3. **Eski firma (tablosuz)** → `POST /api/firma/{id}/veritabani/migrasyon` → v1 uygulanır
4. **Şube drift** → durum endpoint’inde `SubeSync.Durum=DriftVar` + eksik/fazla/uyumsuz listeleri
5. **Migration hatası** → işlem durur; HataLog’da `FirmaId`; `SistemVersiyon` başarısız satır

## 6. Test sonuçları

`dotnet test` → **30/30 başarılı** (önceki 22 + 8 yeni: kayıt defteri + şube sync karşılaştırıcı).
