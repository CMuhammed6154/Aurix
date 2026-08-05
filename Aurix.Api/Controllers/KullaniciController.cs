using Aurix.Api.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/kullanici")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYonetimGerekli]
public class KullaniciController : ControllerBase
{
    private readonly IFirmaKullaniciYonetimServisi _servis;

    public KullaniciController(IFirmaKullaniciYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    public async Task<ActionResult<List<FirmaKullaniciDto>>> Listele()
    {
        return Ok(await _servis.ListeleAsync(User));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> Getir(int id)
    {
        var kayit = await _servis.GetirAsync(User, id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    public async Task<ActionResult<FirmaKullaniciDto>> Olustur([FromBody] FirmaKullaniciOlusturDto dto)
    {
        var (kayit, hata) = await _servis.OlusturAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return Ok(kayit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> Guncelle(int id, [FromBody] FirmaKullaniciGuncelleDto dto)
    {
        var (kayit, hata) = await _servis.GuncelleAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPut("{id:int}/sifre")]
    public async Task<ActionResult<FirmaKullaniciDto>> SifreDegistir(int id, [FromBody] FirmaKullaniciSifreDto dto)
    {
        var (kayit, hata) = await _servis.SifreDegistirAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> PasifYap(int id)
    {
        var (kayit, hata) = await _servis.PasifYapAsync(User, id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }
}
