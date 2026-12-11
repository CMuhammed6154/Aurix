using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/firma-ayarlari")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class FirmaAyarController : ControllerBase
{
    private readonly IFirmaAyarYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IDosyaService _dosyaService;

    private static readonly System.Text.RegularExpressions.Regex LogoYolu =
        new(@"/api/dosyalar/([0-9a-fA-F\-]{36})/indir", System.Text.RegularExpressions.RegexOptions.Compiled);

    public FirmaAyarController(
        IFirmaAyarYonetimServisi servis,
        ISistemLogServisi logServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IDosyaService dosyaService)
    {
        _servis = servis;
        _logServisi = logServisi;
        _oturumBaglanti = oturumBaglanti;
        _dosyaService = dosyaService;
    }

    /// <summary>Üst çubuk ve TV ekranı için firma adı + logo bilgisi; her firma kullanıcısı okuyabilir.</summary>
    [HttpGet("marka")]
    public async Task<ActionResult<object>> Marka()
    {
        var (ayar, hata) = await _servis.GetirAsync(User);
        if (hata is not null || ayar is null)
        {
            return BadRequest(hata);
        }

        var logoVarMi = LogoYolu.IsMatch(ayar.LogoUrl ?? string.Empty);
        return Ok(new { firmaAdi = ayar.FirmaAdi, logoVarMi });
    }

    /// <summary>Firma logosunun dosyası; yalnızca ayarlarda tanımlı logo döner.</summary>
    [HttpGet("marka/logo")]
    public async Task<IActionResult> MarkaLogo()
    {
        var (ayar, hata) = await _servis.GetirAsync(User);
        if (hata is not null || ayar is null)
        {
            return BadRequest(hata);
        }

        var eslesme = LogoYolu.Match(ayar.LogoUrl ?? string.Empty);
        if (!eslesme.Success || !Guid.TryParse(eslesme.Groups[1].Value, out var dosyaId))
        {
            return NotFound();
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        var (kayit, tamYol, dosyaHata, yasak) = await _dosyaService.IndirmeHazirlaAsync(dosyaId, firmaId);
        if (yasak || dosyaHata is not null || kayit is null)
        {
            return NotFound();
        }

        var mime = string.IsNullOrWhiteSpace(kayit.MimeType) ? "application/octet-stream" : kayit.MimeType;
        Response.Headers.CacheControl = "private, max-age=300";
        return PhysicalFile(tamYol, mime);
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule)]
    public async Task<ActionResult<FirmaAyarDto>> Getir()
    {
        var (ayar, hata) = await _servis.GetirAsync(User);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return Ok(ayar);
    }

    [HttpPut]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    public async Task<ActionResult<FirmaAyarDto>> Guncelle([FromBody] FirmaAyarGuncelleDto dto)
    {
        var (ayar, hata) = await _servis.GuncelleAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "FirmaAyarGuncelleme",
            "Firma ayarları güncellendi.",
            firmaId);

        return Ok(ayar);
    }
}
