using Aurix.Api.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/firma-ayarlari")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYonetimGerekli]
public class FirmaAyarController : ControllerBase
{
    private readonly IFirmaAyarYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IBildirimService _bildirimService;

    public FirmaAyarController(
        IFirmaAyarYonetimServisi servis,
        ISistemLogServisi logServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IBildirimService bildirimService)
    {
        _servis = servis;
        _logServisi = logServisi;
        _oturumBaglanti = oturumBaglanti;
        _bildirimService = bildirimService;
    }

    [HttpGet]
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
    public async Task<ActionResult<FirmaAyarDto>> Guncelle([FromBody] FirmaAyarGuncelleDto dto)
    {
        var (ayar, hata) = await _servis.GuncelleAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (ayar is null)
        {
            return NotFound();
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "FirmaAyarGuncelleme",
            "Firma bilgileri güncellendi.",
            firmaId);

        await _bildirimService.OlusturAsync(new BildirimOlusturDto
        {
            FirmaId = firmaId,
            KullaniciId = null,
            Baslik = "Firma ayarı güncellendi",
            Mesaj = "Firma bilgileri güncellendi.",
            BildirimTuru = BildirimTurleri.Bilgi
        });

        return Ok(ayar);
    }
}
