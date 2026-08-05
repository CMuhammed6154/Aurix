using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/rol")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaYoneticisi")]
public class RolController : ControllerBase
{
    private readonly IFirmaRolYonetimServisi _servis;

    public RolController(IFirmaRolYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(User, sayfa, sayfaBoyutu));
    }

    [HttpGet("varsayilan-adlar")]
    public ActionResult<List<string>> VarsayilanAdlar()
    {
        return Ok(_servis.VarsayilanRolAdlariniGetir());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FirmaRolDto>> Getir(int id)
    {
        var kayit = await _servis.GetirAsync(User, id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    public async Task<ActionResult<FirmaRolDto>> Olustur([FromBody] FirmaRolOlusturDto dto)
    {
        var (kayit, hata) = await _servis.OlusturAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return Ok(kayit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FirmaRolDto>> Guncelle(int id, [FromBody] FirmaRolGuncelleDto dto)
    {
        var (kayit, hata) = await _servis.GuncelleAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Sil(int id)
    {
        var (basarili, hata) = await _servis.SilAsync(User, id);
        if (!basarili)
        {
            return hata == "Rol bulunamadı." ? NotFound(hata) : BadRequest(hata);
        }

        return NoContent();
    }

    [HttpGet("{id:int}/yetkiler")]
    public async Task<ActionResult<List<FirmaRolSayfaYetkiDto>>> YetkileriGetir(int id)
    {
        var rol = await _servis.GetirAsync(User, id);
        if (rol is null)
        {
            return NotFound();
        }

        return Ok(await _servis.RolSayfaYetkileriniGetirAsync(User, id));
    }

    [HttpPut("{id:int}/yetkiler")]
    public async Task<ActionResult> YetkileriGuncelle(int id, [FromBody] FirmaRolYetkiGuncelleDto dto)
    {
        var (basarili, hata) = await _servis.RolSayfaYetkileriniGuncelleAsync(User, id, dto);
        if (!basarili)
        {
            return hata == "Rol bulunamadı." ? NotFound(hata) : BadRequest(hata);
        }

        return Ok(await _servis.RolSayfaYetkileriniGetirAsync(User, id));
    }
}
