using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>
/// Şube oluşturma / aktif-pasif yalnızca Aurix Admin (SistemYoneticisi) yetkisindedir.
/// Firma kullanıcıları oluşturamaz; düzenleme için /api/firma-oturum/subeler kullanılır.
/// </summary>
[ApiController]
[Route("api/subeler")]
[Authorize(Policy = "SistemYoneticisi")]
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
    public async Task<ActionResult> Listele(
        [FromQuery] int? firmaId = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(firmaId, sayfa, sayfaBoyutu));
    }

    [HttpGet("lisans-limit")]
    public async Task<ActionResult<FirmaSubeLisansLimitDto>> LisansLimit([FromQuery] int firmaId)
    {
        if (firmaId <= 0)
        {
            return BadRequest("firmaId zorunludur.");
        }

        return Ok(await _servis.LisansLimitGetirAsync(firmaId));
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
            return BadRequest(new { mesaj = hata });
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
            return BadRequest(new { mesaj = hata });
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
            return BadRequest(new { mesaj = hata });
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
            return BadRequest(new { mesaj = hata });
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

    [HttpGet("/api/firma/{firmaId:int}/sube")]
    public async Task<ActionResult> FirmaSubeleriniListele(
        int firmaId,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(firmaId, sayfa, sayfaBoyutu));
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
