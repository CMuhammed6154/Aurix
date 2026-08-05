# Yetki Kontrol Standardı (V0)

## Akış

Authentication → Firma doğrulaması → Rol kontrolü → İzin (Yetki) kontrolü → İşlem

## Seviyeler

| Seviye | Nasıl |
|--------|--------|
| SistemYoneticisi | Admin JWT + `SistemYoneticisiId` |
| FirmaYoneticisi | Firma JWT + rol Admin/Yönetici/Firma Sahibi |
| NormalKullanici | Firma JWT + yazma yetkisi |
| SaltOkuma | Firma JWT + yalnızca `*.Goruntule` |

## Policy

- `SistemYoneticisi` — yalnızca Admin Bearer
- `FirmaKullanici` — FirmaBearer + `FirmaId`
- `FirmaYoneticisi` — FirmaBearer + yönetici rolü
- FallbackPolicy = SistemYoneticisi

## Yetki kodları

V1: `Cari.Goruntule`, `Cari.Ekle`, `Cari.Guncelle`, `Cari.Sil`, …  
Legacy eşdeğer: `CARI_GORUNTULE` / `CARI_DUZENLE` (JWT’de ikisi de üretilir)

## 403

```json
{ "basarili": false, "hataId": "...", "kod": "ERR_YETKI", "mesaj": "Bu işlem için yetkiniz bulunmamaktadır." }
```

Yetki reddi `YetkiReddi` sistem loguna yazılır.
