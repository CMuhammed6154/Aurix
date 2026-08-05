using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/subeler")]
public class FirmaSubeController : ControllerBase
{
    private readonly IFirmaSubeYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;

    public FirmaSubeController(IFirmaSubeYonetimServisi servis, ISistemLogServisi logServisi)
    {
        _servis = servis;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<FirmaSubeDto>>> Listele([FromQuery] int? firmaId = null)
    {
        return Ok(await _servis.ListeleAsync(firmaId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FirmaSubeDto>> Getir(int id)
    {
        var sube = await _servis.GetirAsync(id);
        return sube is null ? NotFound() : Ok(sube);
    }

    [HttpPost]
    public async Task<ActionResult<FirmaSubeDto>> Olustur([FromBody] FirmaSubeOlusturDto dto)
    {
        var (sube, hata) = await _servis.OlusturAsync(dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SubeOlusturma",
            $"FirmaId: {sube!.FirmaId}, Sube: {sube.SubeAdi}, Kod: {sube.SubeKodu}",
            sube.FirmaId);

        return CreatedAtAction(nameof(Getir), new { id = sube.Id }, sube);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FirmaSubeDto>> Guncelle(int id, [FromBody] FirmaSubeGuncelleDto dto)
    {
        var (sube, hata) = await _servis.GuncelleAsync(id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (sube is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SubeGuncelleme",
            $"Id: {id}, Sube: {sube.SubeAdi}, Kod: {sube.SubeKodu}",
            sube.FirmaId);

        return Ok(sube);
    }

    [HttpPatch("{id:int}/aktif")]
    public async Task<ActionResult<FirmaSubeDto>> AktifYap(int id)
    {
        var (sube, hata) = await _servis.AktifYapAsync(id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (sube is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SubeAktif",
            $"Id: {id}, Sube: {sube.SubeAdi}",
            sube.FirmaId);

        return Ok(sube);
    }

    [HttpPatch("{id:int}/pasif")]
    public async Task<ActionResult<FirmaSubeDto>> PasifYap(int id)
    {
        var (sube, hata) = await _servis.PasifYapAsync(id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (sube is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SubePasif",
            $"Id: {id}, Sube: {sube.SubeAdi}",
            sube.FirmaId);

        return Ok(sube);
    }

    // Geriye dönük uyumluluk
    [HttpGet("/api/firma/{firmaId:int}/sube")]
    public async Task<ActionResult<List<FirmaSubeDto>>> FirmaSubeleriniListele(int firmaId)
    {
        return Ok(await _servis.ListeleAsync(firmaId));
    }

    [HttpPost("/api/firma/{firmaId:int}/sube")]
    public async Task<ActionResult<FirmaSubeDto>> FirmaSubesiOlustur(int firmaId, [FromBody] FirmaSubeOlusturDto dto)
    {
        dto.FirmaId = firmaId;
        return await Olustur(dto);
    }

    [HttpPut("/api/firmasube/{id:int}")]
    public Task<ActionResult<FirmaSubeDto>> EskiGuncelle(int id, [FromBody] FirmaSubeGuncelleDto dto)
        => Guncelle(id, dto);

    [HttpDelete("/api/firmasube/{id:int}")]
    public Task<ActionResult<FirmaSubeDto>> EskiPasifYap(int id)
        => PasifYap(id);
}
