# Aurix V0 — Performans Düzenlemeleri

İş kuralları ve ERP kapsamı değişmedi. Hedef: V1 öncesi liste/sorgu altyapısını sertleştirmek.

## Standart sayfalama

| Parametre | Varsayılan | Maksimum |
|-----------|------------|----------|
| `sayfa` | 1 | — |
| `sayfaBoyutu` | 20 | 100 |

Yanıt: `SayfalamaYanit<T>` (`toplamKayit`, `sayfa`, `sayfaBoyutu`, `toplamSayfa`, `veriler`).

Yardımcı: `SayfalamaYardimcisi` (`NormalizeEt`, `Olustur`, `SorgulaAsync`).

## Sayfalama uygulanan liste API’leri

- `/api/firma`
- `/api/lisans`
- `/api/lisans-paketleri`
- `/api/sistemyoneticisi`
- `/api/guncelleme`
- `/api/subeler`, `/api/firma/{id}/sube`
- `/api/sistem-loglari`, `/api/log`, `/api/sistem-loglari/firma/{id}`
- `/api/hata-loglari`
- `/api/yedekleme/liste`
- `/api/kullanici`, `/api/rol`

İç senkron / oluşturma yolları (ör. şube senkron, paket lookup) sınırsız çekmeye devam edebilir; HTTP listeleri sınırlıdır.

## Sorgu iyileştirmeleri

- Firma listesi: sayfa bazlı lisans özeti (projection), N+1 yok.
- Lisans listesi: `Include` yerine Select projection + DB Skip/Take.
- Sistem/Hata log: bellek içi sayfalama kaldırıldı; Count + Skip/Take + projection.
- Kullanıcı listesi: LIMIT/OFFSET + roller/şubeler toplu doldurma (N+1 giderildi).
- Rol listesi: LIMIT/OFFSET.

## Async / blocking

- `YetkiYanitYardimcisi.YetkiReddiLogla`: `GetAwaiter().GetResult()` kaldırıldı; fire-and-forget async log.

## Yavaş istek logu

- `YavasIstekMiddleware` (≥ 1000 ms) → `ILogger` + `SistemLog` (`YavasIstek`).
- Pipeline: `IstekIdMiddleware` sonrası kayıtlı.

## Index’ler

Merkez: `sql/performans_indexleri.sql` (+ `aurix_sema.sql` güncellendi).

Yeni firma DB: `FirmaSemaOlusturucu` içinde `Kullanici`/`Rol` AktifMi ve AdSoyad index’leri.

Mevcut tenant’lar için script yorum satırlarındaki komutlar çalıştırılmalı.

## Cache (henüz eklenmedi — öneriler)

| Alan | Gerekçe |
|------|---------|
| Lisans paketleri (aktif) | Seyrek değişir; dropdown’larda sık okunur |
| Yetki / sayfa kataloğu | Oturum başına tekrarlanır |
| Sistem ayarları | Tek satır / az kayıt, yüksek okuma |
| Firma şube özeti (aktif) | Oturum ve kullanıcı formlarında |
| Dashboard sayaçları | Kısa TTL (30–60 sn) ile DB yükünü azaltır |

Uygulama önerisi (V1): `IMemoryCache` veya dağıtık cache; invalidation CRUD sonrası.

## Frontend

- Admin/Client: `sayfalama.ts` + liste servisleri `veriler` zarfını okur.
- Firmalar: sunucu tarafı arama/filtre/sayfalama; 300 ms debounce; stale yanıt koruması.

## Test

`Aurix.Api.Tests`: 9/9 başarılı.
