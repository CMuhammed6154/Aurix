# Şube Mimari Düzenleme (V0 → V1 hazırlık)

## Karar özeti

| Katman | Tablo | Rol |
|--------|--------|-----|
| Firma DB | `Subeler` | Operasyonel kaynak (V1 Cari/Stok/Satış/Kasa `SubeId`) |
| Merkez DB | `FirmaSube` | Admin + lisans mirror — **kaldırılmaz** |
| Firma DB | `KullaniciSube` | Kullanıcı ↔ şube yetkisi (1 veya N) |
| Firma DB | `Kullanici.VarsayilanSubeId` | Kullanıcının aktif çalışma şubesi |
| Firma DB | `FirmaAyar.VarsayilanSubeId` | Firma seviyesinde varsayılan |

**Id kuralı:** `Subeler.Id` = `FirmaSube.Id` (birebir senkron).

## Yetki modeli

- **Aurix Admin:** şube oluşturur, aktif/pasif yapar, lisans `MaxSubeSayisi` yönetir.
- **Firma kullanıcı:** şubeleri görür; yetkisi varsa iletişim alanlarını düzenler; oluşturamaz / lisans değiştiremez.
- **Lisans:** aktif şube sayısı ≥ paket limiti ise yeni aktif şube engellenir.

## SQL

1. Her firma DB: `sql/aurix_sema.sql` BÖLÜM 2 (`Subeler` + FK’ler)
2. Seed: Admin şube listesi (otomatik sync) veya yeni firma oluşturma pipeline
3. Yeni firmalar: `FirmaSemaOlusturucu` zaten `Subeler` ile kurar

## API senkron

`IFirmaSubeSenkronServisi` — Admin create/update/aktif/pasif ve firma iletişim güncellemesi sonrası firma DB `Subeler` upsert.
