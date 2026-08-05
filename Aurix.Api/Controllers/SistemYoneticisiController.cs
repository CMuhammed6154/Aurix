using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/sistemyoneticisi")]
[Authorize(Policy = "SistemYoneticisi")]
public class SistemYoneticisiController : ControllerBase
{
    private readonly ISistemYoneticisiYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;

    public SistemYoneticisiController(ISistemYoneticisiYonetimServisi servis, ISistemLogServisi logServisi)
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
    public async Task<ActionResult<SistemYoneticisiDto>> Getir(int id)
    {
        var kayit = await _servis.GetirAsync(id);
        if (kayit is null)
        {
            return NotFound();
        }

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<ActionResult<SistemYoneticisiDto>> Olustur([FromBody] SistemYoneticisiOlusturDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AdSoyad) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Sifre))
        {
            return BadRequest("AdSoyad, Email ve Sifre zorunludur.");
        }

        var (kayit, hata) = await _servis.OlusturAsync(dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SistemYoneticisiOlusturma",
            $"Email: {kayit!.Email}");

        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SistemYoneticisiDto>> Guncelle(int id, [FromBody] SistemYoneticisiGuncelleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AdSoyad) || string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest("AdSoyad ve Email zorunludur.");
        }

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
            "SistemYoneticisiGuncelleme",
            $"Id: {id}, Email: {kayit.Email}");

        return Ok(kayit);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<SistemYoneticisiDto>> PasifYap(int id)
    {
        var kayit = await _servis.PasifYapAsync(id);
        if (kayit is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SistemYoneticisiPasif",
            $"Id: {id}, Email: {kayit.Email}");

        return Ok(kayit);
    }
}
