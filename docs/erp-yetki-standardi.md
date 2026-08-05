# ERP Yetki Kodları Standardı (V1 Sprint 0)

ERP ekranı / iş modülü geliştirilmedi. Yalnızca yetki altyapısı.

## 1. Yetki modeli

**Format:** `Modul.Islem`  
Örnek: `Cari.Goruntule`, `Stok.Hareket`, `Satis.Olustur`

**Kaynak:** Firma DB `Sayfa` + `RolSayfaYetki` (Gorebilir / Degistir)  
**JWT:** Login’de `YetkiKodlari.SayfadanUret` → V1 + legacy (`CARI_GORUNTULE` / `CARI_DUZENLE`)

**Backend kontrol:** `[FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]` + `Esdegerler`  
Yönetici bypass: `Admin`, `FirmaYonetici`, `Yönetici`, `Firma Sahibi`

**Frontend:** `yetkiVarMi` / `sayfaGorebilirMi` eşdeğerleri kullanır; menü yetkisiz öğeyi gizler; `YetkiKorumaliRoute` → `/firma/yetkisiz`

## 2. Eklenen yetkiler (katalog)

| Modül | İşlemler |
|-------|----------|
| Cari | Goruntule, Ekle, Guncelle, Sil |
| Stok | Goruntule, Ekle, Guncelle, Sil, **Hareket** |
| Alis | Goruntule, Ekle, Guncelle, Sil, Olustur |
| Satis | Goruntule, Ekle, Guncelle, Sil, **Olustur** |
| Kasa | Goruntule, Ekle, Guncelle, Sil |
| Rapor | Goruntule |

Sayfa seed: `DASHBOARD`, `CARI`, `URUN`, `STOK`, `ALIS`, `SATIS`, `KASA`, `RAPOR`, `AYARLAR`

## 3. Roller

| Rol | Özet |
|-----|------|
| Admin | İlk yönetici; tüm sayfalar |
| FirmaYonetici | Tüm ERP + ayarlar |
| SatisPersoneli | Dashboard, Cari (görüntüle), Satış/Kasa (tam), Rapor (görüntüle) |
| DepoPersoneli | Dashboard, Stok/Ürün/Alış (tam) |
| Muhasebe | Cari/Kasa/Rapor (tam), Alış/Satış (görüntüle) |

Mevcut tenant: `sql/aurix_sema.sql` BÖLÜM 2 (CREATE IF NOT EXISTS) + yeni firma seed (`FirmaSemaOlusturucu`).

## 4. Lisans (değerlendirme)

`LisansPaketi.ModulListesi` artık kanonik adlarla (`Cari`, `Stok`, `Alis`, …) ve `ModulAktifMi` / `YetkiIcinModulAktifMi` yardımcılarıyla hazır.

**Sprint 0:** menü/API’ye zorunlu lisans kesimi **bağlanmadı** (yalnızca altyapı). V1 modül geliştirirken `FirmaYetkiGerekli` + lisans kontrolü birlikte kullanılacak.

## 5. Backend kullanım

```csharp
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYetkiGerekli(YetkiKodlari.Satis.Olustur)]
public async Task<IActionResult> SatisOlustur(...) { }
```

## 6. Değiştirilen dosyalar

- `Authorization/YetkiKodlari.cs`, `ErpVarsayilanRoller.cs`, `YetkiSeviyeleri.cs`
- `FirmaDatabase/FirmaSemaOlusturucu.cs`
- `Helpers/LisansModulYardimcisi.cs`
- `Filters/FirmaYetkiGerekliAttribute.cs`
- Client: `yetkiYardimcisi.ts`, `FirmaMenu`, `FirmaLayout`, `YetkiKorumaliRoute`, `clientRotalari`
- `sql/aurix_sema.sql` (tek şema; seed C# / API)
- `Aurix.Api.Tests/YetkiKodlariTests.cs`
- Bu doküman + `docs/yetki-kontrol-standardi.md` güncellemesi

## 7. Test

`dotnet test` → **43/43 başarılı**.
