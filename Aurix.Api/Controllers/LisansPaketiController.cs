using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/lisans-paketleri")]
[Authorize(Policy = "SistemYoneticisi")]
public class LisansPaketiController : ControllerBase
{
    private readonly ILisansPaketiYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;

    public LisansPaketiController(ILisansPaketiYonetimServisi servis, ISistemLogServisi logServisi)
    {
        _servis = servis;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] bool sadeceAktif = false,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(sadeceAktif, sayfa, sayfaBoyutu));
    }

    [HttpGet("moduller")]
    public ActionResult<List<string>> Moduller()
    {
        return Ok(_servis.ModulSecenekleriniGetir());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LisansPaketiDto>> Getir(Guid id)
    {
        var paket = await _servis.GetirAsync(id);
        return paket is null ? NotFound() : Ok(paket);
    }

    [HttpPost]
    public async Task<ActionResult<LisansPaketiDto>> Olustur([FromBody] LisansPaketiOlusturDto dto)
    {
        var (kayit, hata) = await _servis.OlusturAsync(dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansPaketiOlusturma",
            $"Paket: {kayit!.PaketAdi}");

        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<LisansPaketiDto>> Guncelle(Guid id, [FromBody] LisansPaketiGuncelleDto dto)
    {
        var (kayit, hata) = await _servis.GuncelleAsync(id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (kayit is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansPaketiGuncelleme",
            $"Id: {id}, Paket: {kayit.PaketAdi}");

        return Ok(kayit);
    }

    [HttpPut("{id:guid}/pasif")]
    public async Task<ActionResult<LisansPaketiDto>> PasifYap(Guid id)
    {
        var (kayit, hata) = await _servis.PasifYapAsync(id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (kayit is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansPaketiPasif",
            $"Id: {id}, Paket: {kayit.PaketAdi}");

        return Ok(kayit);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Sil(Guid id)
    {
        var paket = await _servis.GetirAsync(id);
        var (basarili, hata) = await _servis.SilAsync(id);
        if (!basarili)
        {
            return hata == "Paket bulunamadı." ? NotFound(hata) : BadRequest(hata);
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansPaketiSilme",
            $"Id: {id}, Paket: {paket?.PaketAdi}");

        return NoContent();
    }
}
