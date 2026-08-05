using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/guncelleme")]
[Authorize(Policy = "SistemYoneticisi")]
public class GuncellemeController : ControllerBase
{
    private readonly IGuncellemeYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;

    public GuncellemeController(IGuncellemeYonetimServisi servis, ISistemLogServisi logServisi)
    {
        _servis = servis;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(sayfa, sayfaBoyutu));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GuncellemeDto>> Getir(int id)
    {
        var kayit = await _servis.GetirAsync(id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    public async Task<ActionResult<GuncellemeDto>> Olustur([FromBody] GuncellemeOlusturDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Versiyon))
        {
            return BadRequest("Versiyon zorunludur.");
        }

        var kayit = await _servis.OlusturAsync(dto);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "GuncellemeOlusturma",
            $"Versiyon: {kayit.Versiyon}");

        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GuncellemeDto>> Guncelle(int id, [FromBody] GuncellemeGuncelleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Versiyon))
        {
            return BadRequest("Versiyon zorunludur.");
        }

        var kayit = await _servis.GuncelleAsync(id, dto);
        if (kayit is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "GuncellemeGuncelleme",
            $"Id: {id}, Versiyon: {kayit.Versiyon}");

        return Ok(kayit);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<GuncellemeDto>> PasifYap(int id)
    {
        var kayit = await _servis.PasifYapAsync(id);
        if (kayit is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "GuncellemePasif",
            $"Id: {id}, Versiyon: {kayit.Versiyon}");

        return Ok(kayit);
    }
}
