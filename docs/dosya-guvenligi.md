# Aurix Dosya Güvenliği

## Erişim modeli

- `uploads/` klasörü **public StaticFiles ile yayınlanmaz**
- İndirme: `GET /api/dosyalar/{id}/indir` (JWT + firma sahipliği + aktif kayıt)
- Yetkisiz firma → **403**, bulunamadı/pasif → **404**

## Yükleme kuralları

| Kural | Değer |
|-------|--------|
| Uzantılar | jpg, jpeg, png, webp, pdf |
| Logo / resim | jpg, jpeg, png, webp (SVG yok) |
| Logo boyutu | 5 MB |
| Doküman boyutu | 20 MB |
| Disk adı | `{Guid:N}{uzanti}` |
| Orijinal ad | `OrjinalDosyaAdi` alanında |

## Path

Kök dizinin dışına çıkış (`..`, sibling path) reddedilir.

## Log işlemleri

`DosyaYukleme`, `DosyaIndirme`, `DosyaSilme` → SistemLog

## Client önizleme

`ErisimUrl` = `/api/dosyalar/{id}/indir` — `img` için Authorization gönderilemediğinden Client blob URL üretir (`dosyaOnizlemeBlobUrlAl`).
