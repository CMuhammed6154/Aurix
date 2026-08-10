using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/dosyalar")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class DosyaController : ControllerBase
{
    private readonly IDosyaService _dosyaService;
    private readonly ISistemLogServisi _logServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;

    public DosyaController(
        IDosyaService dosyaService,
        ISistemLogServisi logServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _dosyaService = dosyaService;
        _logServisi = logServisi;
        _oturumBaglanti = oturumBaglanti;
    }

    /// <summary>POST /api/dosyalar/yukle — multipart: dosya + dosyaTuru</summary>
    [HttpPost("yukle")]
    [FirmaYetkiGerekli(
        YetkiKodlari.Ayarlar.Ekle,
        YetkiKodlari.Ayarlar.Guncelle,
        YetkiKodlari.Urun.Ekle,
        YetkiKodlari.Urun.Guncelle)]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<ActionResult<DosyaBilgisiDto>> Yukle(
        [FromForm] IFormFile? dosya,
        [FromForm] string dosyaTuru = DosyaTurleri.Dokuman)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(User);

        if (dosya is null)
        {
            return BadRequest(new { mesaj = "Yüklenecek dosya seçilmedi." });
        }

        var (sonuc, hata) = await _dosyaService.YukleAsync(
            firmaId,
            kullaniciId,
            dosya,
            dosyaTuru);

        if (hata is not null)
        {
            return BadRequest(new { mesaj = hata });
        }

        var aciklama = sonuc!.DosyaTuru.Equals(DosyaTurleri.Logo, StringComparison.OrdinalIgnoreCase)
            ? $"Logo yüklendi: {sonuc.OrjinalDosyaAdi} ({sonuc.DosyaAdi})"
            : $"Dosya yüklendi: {sonuc.OrjinalDosyaAdi} ({sonuc.DosyaAdi})";

        await _logServisi.EkleAsync(
            kullaniciId,
            "DosyaYukleme",
            aciklama,
            firmaId);

        return Ok(sonuc);
    }

    [HttpGet("{id:guid}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule, YetkiKodlari.Urun.Goruntule)]
    public async Task<ActionResult<DosyaBilgisiDto>> Getir(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (dosya, hata, yasak) = await _dosyaService.GetirAsync(id, firmaId);
        if (yasak)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(HttpContext, "Dosya okuma: tenant dışı erişim denemesi.");
            return YetkiYanitYardimcisi.ForbidSonucu(hata, HttpContext);
        }

        if (hata is not null)
        {
            return NotFound(new { mesaj = hata });
        }

        return Ok(dosya);
    }

    [HttpGet("{id:guid}/indir")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule, YetkiKodlari.Urun.Goruntule)]
    public async Task<IActionResult> Indir(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (kayit, tamYol, hata, yasak) = await _dosyaService.IndirmeHazirlaAsync(id, firmaId);
        if (yasak)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(HttpContext, "Dosya indirme: tenant dışı erişim denemesi.");
            return YetkiYanitYardimcisi.ForbidSonucu(hata, HttpContext);
        }

        if (hata is not null || kayit is null)
        {
            return NotFound(new { mesaj = hata ?? "Dosya bulunamadı." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "DosyaIndirme",
            $"Dosya indirildi: {kayit.OrjinalDosyaAdi} ({kayit.DosyaAdi})",
            firmaId);

        var mime = string.IsNullOrWhiteSpace(kayit.MimeType)
            ? "application/octet-stream"
            : kayit.MimeType;

        return PhysicalFile(tamYol, mime, kayit.OrjinalDosyaAdi);
    }

    [HttpDelete("{id:guid}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Sil)]
    public async Task<IActionResult> Sil(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (basarili, hata, yasak, orjinalAd) = await _dosyaService.SilAsync(id, firmaId);
        if (yasak)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(HttpContext, "Dosya silme: tenant dışı erişim denemesi.");
            return YetkiYanitYardimcisi.ForbidSonucu(hata, HttpContext);
        }

        if (!basarili)
        {
            return NotFound(new { mesaj = hata ?? "Dosya bulunamadı." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "DosyaSilme",
            $"Dosya silindi: {orjinalAd ?? id.ToString()}",
            firmaId);

        return NoContent();
    }
}
