using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/lisans")]
[Authorize(Policy = "SistemYoneticisi")]
public class LisansController : ControllerBase
{
    private readonly ILisansYonetimServisi _lisansYonetimServisi;
    private readonly ISistemLogServisi _logServisi;

    public LisansController(ILisansYonetimServisi lisansYonetimServisi, ISistemLogServisi logServisi)
    {
        _lisansYonetimServisi = lisansYonetimServisi;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        [FromQuery] int? firmaId = null)
    {
        return Ok(await _lisansYonetimServisi.ListeleAsync(sayfa, sayfaBoyutu, firmaId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LisansDto>> Getir(int id)
    {
        var lisans = await _lisansYonetimServisi.GetirAsync(id);
        if (lisans is null)
        {
            return NotFound();
        }

        return Ok(lisans);
    }

    [HttpPost]
    public async Task<ActionResult<LisansDto>> Olustur([FromBody] LisansOlusturDto dto)
    {
        if (dto.FirmaId <= 0 ||
            dto.LisansPaketiId == Guid.Empty ||
            dto.BitisTarihi < dto.BaslangicTarihi)
        {
            return BadRequest("FirmaId, LisansPaketiId zorunludur; BitisTarihi BaslangicTarihi'nden önce olamaz.");
        }

        var lisans = await _lisansYonetimServisi.OlusturAsync(dto);
        if (lisans is null)
        {
            return BadRequest("Seçilen firma veya lisans paketi bulunamadı.");
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansOlusturma",
            $"FirmaId: {lisans.FirmaId}, Paket: {lisans.PaketAdi}",
            lisans.FirmaId);

        return CreatedAtAction(nameof(Getir), new { id = lisans.Id }, lisans);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LisansDto>> Guncelle(int id, [FromBody] LisansGuncelleDto dto)
    {
        if (dto.FirmaId <= 0 ||
            dto.LisansPaketiId == Guid.Empty ||
            dto.BitisTarihi < dto.BaslangicTarihi)
        {
            return BadRequest("FirmaId, LisansPaketiId zorunludur; BitisTarihi BaslangicTarihi'nden önce olamaz.");
        }

        var lisans = await _lisansYonetimServisi.GuncelleAsync(id, dto);
        if (lisans is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansGuncelleme",
            $"Id: {id}, Paket: {lisans.PaketAdi}",
            lisans.FirmaId);

        return Ok(lisans);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<LisansDto>> PasifYap(int id)
    {
        var lisans = await _lisansYonetimServisi.PasifYapAsync(id);
        if (lisans is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "LisansPasif",
            $"Id: {id}, Paket: {lisans.PaketAdi}",
            lisans.FirmaId);

        return Ok(lisans);
    }
}
