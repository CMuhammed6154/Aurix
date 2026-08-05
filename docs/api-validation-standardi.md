# API & Validation Standardı (V0)

## Başarılı cevap

```json
{
  "basarili": true,
  "mesaj": "İşlem başarılı.",
  "veri": { },
  "tarih": "2026-08-05T11:00:00Z",
  "istekId": "guid"
}
```

Dosya indirme (`PhysicalFile` / `File`) zarflanmaz.

## Hatalı cevap

```json
{
  "basarili": false,
  "kod": "ERR_VALIDATION",
  "mesaj": "...",
  "hatalar": ["..."],
  "tarih": "...",
  "istekId": "...",
  "hataId": "..."
}
```

| Kod | HTTP |
|-----|------|
| ERR_VALIDATION | 422 (tercihen) / 400 |
| ERR_401 | 401 |
| ERR_YETKI | 403 |
| ERR_404 | 404 |
| ERR_CONFLICT | 409 |
| ERR_BUSINESS | 400 |
| ERR_500 | 500 |

## IstekId

- Middleware her istekte üretir (`X-Istek-Id` header + gövde `istekId`)
- İstemci `X-Istek-Id` gönderirse o değer kullanılır
- Loglarda `IstekId=...` olarak yer alır

## Validation

FluentValidation otomatik doğrulama. Ortak kurallar: `Validation/DogrulamaKurallari.cs`.

## Sayfalama

`SayfalamaYanit<T>`: `toplamKayit`, `sayfa`, `sayfaBoyutu`, `toplamSayfa`, `veriler`.

Örnek: `GET /api/sistem-loglari?sayfa=1&sayfaBoyutu=50`  
`sayfa` yoksa eski dizi cevabı (zarf içinde `veri: []`) devam eder.

## İstemci

Admin/Client `apiGovdeOku` ile `veri` alanını çözer.
