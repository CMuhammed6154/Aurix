# Aurix Hassas Veri Temizliği

## Firma bağlantısı

- Entity `Firma.SifreliBaglantiBilgisi` yalnızca backend'de kalır
- API yanıtı: `BaglantiVarMi` (boolean)
- `FirmaGuncelleDto` bağlantı alanı içermez; istemci yazamaz

## API hata cevabı

```json
{ "hataId": "...", "mesaj": "...", "kod": "ERR_500" }
```

StackTrace, SQL, sunucu path, connection string istemciye gitmez.

## Log maskeleme

`HassasVeriTemizleyici`: password / token / Bearer / JWT / Host=Password= / dosya yolları → `***`

## Frontend saklama

| Depo | İçerik | Not |
|------|--------|-----|
| sessionStorage | Access/Refresh token, kullanıcı özeti | Oturum için gerekli; connection yok |
| localStorage | UI tercihi, alt alan adı | Hassas değil |

## JWT claim (Firma)

`KullaniciId`, `FirmaId`, `AdSoyad`, email, `Rol`, `Yetki`, `SubeId` — tekrarlayan / gereksiz claim'ler kaldırıldı.
