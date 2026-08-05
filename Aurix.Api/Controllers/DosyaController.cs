using Aurix.Api.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/dosyalar")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYonetimGerekli]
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
            ? "Logo yüklendi."
            : $"Dosya yüklendi: {sonuc.OrjinalDosyaAdi}";

        await _logServisi.EkleAsync(
            kullaniciId,
            "DosyaYukleme",
            aciklama,
            firmaId);

        return Ok(sonuc);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DosyaBilgisiDto>> Getir(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (dosya, hata) = await _dosyaService.GetirAsync(id, firmaId);
        if (hata is not null)
        {
            return NotFound(new { mesaj = hata });
        }

        return Ok(dosya);
    }

    [HttpGet("{id:guid}/indir")]
    public async Task<IActionResult> Indir(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (kayit, tamYol, hata) = await _dosyaService.IndirmeHazirlaAsync(id, firmaId);
        if (hata is not null || kayit is null)
        {
            return NotFound(new { mesaj = hata ?? "Dosya bulunamadı." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "DosyaIndirme",
            $"Dosya indirildi: {kayit.OrjinalDosyaAdi}",
            firmaId);

        var mime = string.IsNullOrWhiteSpace(kayit.MimeType)
            ? "application/octet-stream"
            : kayit.MimeType;

        return PhysicalFile(tamYol, mime, kayit.OrjinalDosyaAdi);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Sil(Guid id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (basarili, hata) = await _dosyaService.SilAsync(id, firmaId);
        if (!basarili)
        {
            return NotFound(new { mesaj = hata ?? "Dosya bulunamadı." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "DosyaSilme",
            "Dosya silindi.",
            firmaId);

        return NoContent();
    }
}
