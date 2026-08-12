using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/alis")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class AlisController : ControllerBase
{
    private readonly IAlisYonetimServisi _servis;

    public AlisController(IAlisYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<AlisListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<AlisListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] string? alisNo = null,
        [FromQuery] int? cariId = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? durum = null,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new AlisFiltreDto
        {
            Arama = arama,
            AlisNo = alisNo,
            CariId = cariId,
            SubeId = subeId,
            Durum = durum,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.ListeleAsync(filtre, iptalToken));
    }

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Goruntule)]
    [ProducesResponseType(typeof(AlisDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlisDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Olustur, YetkiKodlari.Alis.Ekle)]
    [ProducesResponseType(typeof(AlisDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AlisDto>> Olustur(
        [FromBody] AlisOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Guncelle)]
    [ProducesResponseType(typeof(AlisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AlisDto>> Guncelle(
        int id,
        [FromBody] AlisGuncelleDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelleAsync(id, dto, iptalToken));

    [HttpPost("{id:int}/tamamla")]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Olustur, YetkiKodlari.Alis.Ekle, YetkiKodlari.Alis.Guncelle)]
    [ProducesResponseType(typeof(AlisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AlisDto>> Tamamla(int id, CancellationToken iptalToken = default) =>
        Ok(await _servis.TamamlaAsync(id, iptalToken));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Alis.Iptal, YetkiKodlari.Alis.Guncelle)]
    [ProducesResponseType(typeof(AlisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AlisDto>> Iptal(int id, CancellationToken iptalToken = default) =>
        Ok(await _servis.IptalEtAsync(id, iptalToken));
}
