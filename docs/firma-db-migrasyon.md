# Firma Database Migration Standardı

ERP şema değişiklikleri **Firma DB** üzerinde numaralı gömülü migration’larla ilerler.

## Kaynaklar

| Kaynak | Rol |
|--------|-----|
| `sql/aurix_sema.sql` | Tek referans şema + manuel CREATE/yükseltme |
| `FirmaMigrasyonKayitDefteri.Gomulu` | API runtime (yeni firma / EksikleriUygula) |
| `MerkezMigrasyonKayitDefteri.Gomulu` | Merkez API startup migration |

Ayrı `sql/firma-migrasyon/` klasörü kullanılmaz (gömülü yedek birincil).

## Kurallar

| Kural | Açıklama |
|-------|----------|
| Ad | `NNN_KisaAd` (örn. `010_Cari`) |
| Versiyon | Integer NNN |
| SQL | PostgreSQL, idempotent |
| SistemVersiyon INSERT | Runner yazar |

## Çalıştırma

1. `IFirmaMigrasyonDosyaOkuyucu` — isteğe bağlı klasör yoksa → `Gomulu`
2. `FirmaDbMigrasyonServisi` → `SistemVersiyon` üzerinden eksikleri uygular

## Yeni ERP modülü

1. `FirmaMigrasyonKayitDefteri.Gomulu` içine ekle  
2. `sql/aurix_sema.sql` BÖLÜM 2 (+ gerekirse 3B) güncelle  

## İlgili kod

| Bileşen | Konum |
|---------|--------|
| Gömülü kayıt | `FirmaMigrasyonKayitDefteri.cs` |
| Runner | `FirmaDbMigrasyonServisi.cs` |
| Şema | `sql/aurix_sema.sql` |
