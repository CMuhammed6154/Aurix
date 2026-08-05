# Yetki Kontrol Standardı

## Akış

Authentication → Firma doğrulaması → Rol kontrolü → İzin (Yetki) kontrolü → İşlem

## Seviyeler

| Seviye | Nasıl |
|--------|--------|
| SistemYoneticisi | Admin JWT + `SistemYoneticisiId` |
| FirmaYoneticisi | Firma JWT + `Admin` / `FirmaYonetici` / `Yönetici` / `Firma Sahibi` |
| NormalKullanici | Firma JWT + yazma yetkisi |
| SaltOkuma | Firma JWT + yalnızca `*.Goruntule` |

## Policy

- `SistemYoneticisi` — yalnızca Admin Bearer
- `FirmaKullanici` — FirmaBearer + `FirmaId`
- `FirmaYoneticisi` — FirmaBearer + yönetici rolü
- FallbackPolicy = SistemYoneticisi

## Yetki kodları (V1)

Format: `Modul.Islem` — örn. `Cari.Goruntule`, `Stok.Hareket`, `Satis.Olustur`  
Legacy eşdeğer: `CARI_GORUNTULE` / `CARI_DUZENLE` (JWT’de ikisi de üretilir; `Esdegerler` ile kontrol)

Detay: [erp-yetki-standardi.md](erp-yetki-standardi.md)

## Varsayılan roller

Admin, FirmaYonetici, SatisPersoneli, DepoPersoneli, Muhasebe

## Endpoint

```csharp
[FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
```

## 403

```json
{ "basarili": false, "hataId": "...", "kod": "ERR_YETKI", "mesaj": "Bu işlem için yetkiniz bulunmamaktadır." }
```

Yetki reddi `YetkiReddi` sistem loguna yazılır.

## Frontend

- Menü: yetkisiz modül gizlenir (`sayfaGorebilirMi` + V1/legacy eşdeğer)
- Rota: `YetkiKorumaliRoute` → `/firma/yetkisiz`
- Yönetici rolleri ayarlar menüsüne erişir
