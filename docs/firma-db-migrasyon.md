# Firma Database Migration Standardı (V1 Sprint 0 — Madde 2)

ERP modül tabloları (Cari / Stok / Satış) bu aşamada eklenmez. Amaç: Firma DB değişikliklerinin numaralı SQL dosyalarıyla standart yönetimi.

## Mimari

```
Merkez DB → Firma → Firma DB → Şube bazlı ERP kayıtları
```

Tüm ERP şema değişiklikleri **Firma DB** üzerinde `sql/firma-migrasyon/` ile ilerler.

## Dosya standardı

```
sql/firma-migrasyon/
 ├── 000_STANDART.sql
 ├── 001_SistemVersiyon.sql
 ├── 002_RefreshTokenHash.sql
 ├── 003_KullaniciGirisGuvenlik.sql
 ├── 010_Cari.sql
 └── (ileride) 020_Stok.sql, …
```

| Kural | Açıklama |
|-------|----------|
| Ad | `NNN_KisaAd.sql` |
| Versiyon | Dosya adındaki `NNN` (integer) |
| MigrationAdi | Uzantısız dosya adı (`001_SistemVersiyon`) |
| SQL | PostgreSQL, idempotent (`IF NOT EXISTS` / güvenli `ALTER`) |
| SistemVersiyon INSERT | Runner yazar; SQL içinde yazılmaz |
| 000 / STANDART | Atlanır |

## Çalıştırma sırası

1. `IFirmaMigrasyonDosyaOkuyucu` → klasör bulursa dosyaları okur  
2. Klasör yoksa → `FirmaMigrasyonKayitDefteri.Gomulu`  
3. `FirmaDbMigrasyonServisi` → `SistemVersiyon` üzerinden eksikleri sırayla uygular (hata = dur)

Klasör arama: `ContentRoot/sql/firma-migrasyon` → çıktı dizini → repo kökü.

## SistemVersiyon (takip)

| Alan | Tip |
|------|-----|
| Versiyon | INTEGER |
| MigrationAdi | VARCHAR(200) |
| BasariliMi | BOOLEAN |
| … | (UygulamaVersiyonu, OlusturmaTarihi, HataMesaji) |

Başarılı versiyonlar: partial unique index `IX_SistemVersiyon_Versiyon_Basarili`.

## Admin API

| Endpoint | Açıklama |
|----------|----------|
| `GET /api/firma/{id}/veritabani-durum` | Versiyon + bekleyen migration + şube sync |
| `POST /api/firma/{id}/veritabani/migrasyon` | Eksikleri uygula |

## Yeni ERP modülü eklerken

1. Sonraki boş numarayı seç (`010_Cari.sql` vb.)  
2. SQL dosyasını `sql/firma-migrasyon/` altına koy  
3. Gömülü yedek gerekirse `FirmaMigrasyonKayitDefteri.Gomulu` güncelle  
4. Cari/Stok tablolarını bu madde kapsamında oluşturma — ilgili sprint’te

## İlgili kod

| Bileşen | Konum |
|---------|--------|
| Dosya okuyucu | `Aurix.Infrastructure/.../FirmaMigrasyonDosyaOkuyucu.cs` |
| Kayıt defteri (gömülü) | `FirmaMigrasyonKayitDefteri.cs` |
| Runner | `FirmaDbMigrasyonServisi.cs` |
| Şema referansı | `sql/aurix_sema.sql` BÖLÜM 2 |
