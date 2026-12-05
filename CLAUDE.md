# Aurix — Çalışma Kuralları

Çok kiracılı (multi-tenant) kuyumcu ERP. Merkez DB: `aurix_merkez`; her firmanın ayrı PostgreSQL veritabanı vardır.

## Genel kurallar

- Sadece istenen modül üzerinde çalış; ilgisiz dosyaları inceleme, tüm projeyi gereksiz tarama.
- Mevcut mimariyi koru. Önce mevcut kodu incele, sonra değiştir.
- Mock data üretme.
- Türkçe tablo ve property isimlendirme standardını koru.
- Onay almadan veritabanı verilerini silme. Şema değişiklikleri için aşağıdaki "Şema yönetimi" bölümü geçerlidir; bunun dışında veritabanında değişiklik yapma.
- Sadece değişen dosyaları test et; aynı işi tekrar tekrar analiz etme.
- Gereksiz açıklama ve uzun rapor yazma. İş sonunda değişen dosyaları ve test sonuçlarını kısa raporla.
- Hata ve eksik düzeltmeleri için (kullanıcının bildirdiği veya kontrol sırasında bulunan) onay isteme; tespit et, düzelt, doğrula ve kısaca raporla. Onay yalnızca aşağıdakilerde istenir: veri/tablo/kolon silme, kolon tipi değiştirme, mevcut veriyi dönüştürme veya veri kaybı riski, geriye uyumsuz değişiklik, mimari değişiklik, commit/push/pull, secret ve güvenlik ayarları. Mevcut paket/kayıt verisine eksik öğe eklemek (örn. lisans paketine eksik modül) hata düzeltmesi sayılır ve migration ile onaysız yapılır.
- Commit, push, pull yapma; commit kararı kullanıcıdadır.
- Secret, parola, token ve bağlantı dizesi değerlerini kaynak koda yazma, yazdırma veya commit'leme.

## Mimari

| Proje | Rol |
|---|---|
| `Aurix.Domain` | Entity, `Rules/`, `ValueObjects/` |
| `Aurix.Application` | DTO, arayüzler, servisler, validator, yetki sabitleri |
| `Aurix.Infrastructure` | Dapper repository'ler, merkez `DbContext`, migration, tenant, dış servisler |
| `Aurix.Api` | Controller → Service → Repository, middleware, filtreler |
| `Aurix.Admin` | Sistem yöneticisi paneli (React 19 + Vite, port 5173) |
| `Aurix.Client` | Firma ERP uygulaması (React 19 + Vite, port 5174) |
| `packages/Aurix.UI` | Ortak UI paketi |

- Controller'da SQL yok; iş mantığı Application servislerinde, erişim Repository'de.
- Tenant: `TenantMiddleware` alt alan / `X-AltAlanAdi` ile çözer, firma DB'ye `TenantContext` üzerinden bağlanılır. İstemciden bağlantı dizesi alınmaz.
- İki JWT şeması: Admin (`SistemYoneticisi`) ve Firma (`FirmaBearer`).

## Migration kuralı (yeni firma modülü)

Yalnızca frontend + API yetmez. Şunların hepsi yapılır:

1. `FirmaMigrasyonKayitDefteri.Gomulu` içine yeni `NNN_ModulAdi` SQL ekle (idempotent).
2. `sql/aurix_sema.sql` BÖLÜM 2'yi güncelle; mevcut tenant için gerekirse BÖLÜM 3B'ye idempotent ALTER/DO ekle.
3. Domain / Repository / Service / DTO / Client (Clean Architecture).
4. Menü ve yetki: mevcut `Sayfa` / yetki kodları.

Yapma: ayrı `sql/` migration klasörü açma, `SistemVersiyon` INSERT'ini SQL içine yazma, Admin'e "Uygula" butonu ekleme.
SQL'de `SELECT DISTINCT` içinde çıplak `NULL` kullanma; tip belirt (`NULL::INTEGER`).

## Şema yönetimi (geliştirme sürecinin standart parçası)

Her modül geliştirmesinde şema, mevcut migration mimarisiyle yönetilir. Elle veya geçici SQL ile şema değiştirme; mimariyi (gömülü kayıt defteri + runner) değiştirme.

**Her modülde:**
1. Modülün gerektirdiği tablo, kolon, FK ve indeksleri mevcut şemayla (`sql/aurix_sema.sql` ve gerekirse salt okunur sorgu ile canlı DB) karşılaştır; yalnızca eksikleri ekle.
2. Domain entity ve ilgili yapılandırmayı güncelle. Merkez DB'de EF `AurixMerkezDbContext` (DbSet / `OnModelCreating`), firma DB'de Dapper repository ve SQL kullanılır; firma DB için DbContext yoktur.
3. `FirmaMigrasyonKayitDefteri.Gomulu` (firma) veya `MerkezMigrasyonKayitDefteri.Gomulu` (merkez) içine yeni numaralı migration ekle; `sql/aurix_sema.sql` BÖLÜM 2 (+ 3A/3B) aynı anda güncellenir. Mevcut migration'ların metnine dokunma.
4. Migration tekrarlanabilir olmalı: `CREATE TABLE/INDEX IF NOT EXISTS`, `ADD COLUMN IF NOT EXISTS`, FK/constraint için `pg_constraint` kontrollü `DO` bloğu; yeni kolon `NULL` veya `DEFAULT` ile eklenir.
5. Yeni firma oluşturma akışının aynı şemayı kurduğunu doğrula (geçici veritabanında şema → baseline → tüm migration'lar; sonra yalnızca kendi açtığın geçici veritabanını sil) ve `dotnet test` ile ilgili testleri çalıştır.

**Onaysız otomatik yapılabilir (geriye uyumlu):** yeni tablo, yeni nullable/DEFAULT'lu kolon, yeni FK ve indeks. Uygulamadan önce etkilenecek tabloları ve işlemleri kontrol et, uygulamadan sonra migration versiyonunu (`SistemVersiyon` / `SistemVersiyonlari`) ve şemayı doğrula. Uygulama yolu: merkez migration'ı API açılışında, firma migration'ı mevcut runner (`FirmaDbMigrasyonServisi.EksikleriUygulaAsync`) ile; canlı DB'ye elle `ALTER` çalıştırma.

**Önce kullanıcıdan onay al:** tablo veya kolon silme, veri silme, kolon tipi değiştirme, mevcut veriyi dönüştürme (UPDATE/backfill dahil), veri kaybı riski olan veya geriye uyumsuz her değişiklik. Önerilen SQL'i ve etkilenecek veriyi göster, yanıtı bekle.

Merkez veritabanının otomatik yedekleme sistemine kullanıcı isteyene kadar dokunma.

## Tanımlamalı alanlar

Seçmeli alanlar (grup, maden, ayar, birim, marka, taş, cari grubu…) serbest metin veya sabit liste olmaz.
Ayarlar > Tanımlamalar → Firma DB tanım tablosu (`FirmaId`, `Kod`, `Ad`, `AktifMi`) → formlarda `XXXId` ile Select.
Tanımlar yalnızca Firma DB'de tutulur; kullanılmış tanım silinmez, pasife alınır. Yeni yetki sistemi uydurma.

## Admin UI standardı

- Liste: `ax-page` + `Table` + `Badge`; satır işlemleri `Dropdown` (⋯).
- Filtre: tablo üstünde `ax-filtre-panel`, başlık "Arama kriterleri", sağda Temizle + Sorgula.
- Form: `ax-form-card` + `FormField`; detay modalı `Dialog`.
- Mevcut navy–gold tema dışına çıkma; roadmap dışı modül ekleme.

## Yerel ortam

- API `http://localhost:5159`, Admin 5173, Client 5174. PostgreSQL 18 `localhost:5432`.
- Secret'lar User Secrets'ta (`aurix-api-v0-local-secrets`) veya `AURIX_*` ortam değişkenlerinde.
- API her açılışta merkez migration kontrolü yapar.
- Windows: API çalışırken `dotnet build` DLL kilidi verir; önce API sürecini durdur.

## Komutlar

```powershell
dotnet build Aurix.sln --no-restore
dotnet test Aurix.Api.Tests
dotnet run --project Aurix.Api --launch-profile http
```

Frontend (`Aurix.Admin` veya `Aurix.Client` içinde): `npm ci`, `npm run dev`, `npm run build`.
