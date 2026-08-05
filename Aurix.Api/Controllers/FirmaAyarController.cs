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

    public FirmaAyarController(
        IFirmaAyarYonetimServisi servis,
        ISistemLogServisi logServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _servis = servis;
        _logServisi = logServisi;
        _oturumBaglanti = oturumBaglanti;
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
