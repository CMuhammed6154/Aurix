using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/satis")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class SatisController : ControllerBase
{
    private readonly ISatisYonetimServisi _servis;

    public SatisController(ISatisYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<SatisListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<SatisListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] string? satisNo = null,
        [FromQuery] int? cariId = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? durum = null,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new SatisFiltreDto
        {
            Arama = arama,
            SatisNo = satisNo,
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
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(SatisDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SatisDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Olustur, YetkiKodlari.Satis.Ekle)]
    [ProducesResponseType(typeof(SatisDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SatisDto>> Olustur(
        [FromBody] SatisOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Guncelle)]
    [ProducesResponseType(typeof(SatisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SatisDto>> Guncelle(
        int id,
        [FromBody] SatisGuncelleDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelleAsync(id, dto, iptalToken));

    [HttpPost("{id:int}/tamamla")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Olustur, YetkiKodlari.Satis.Ekle, YetkiKodlari.Satis.Guncelle)]
    [ProducesResponseType(typeof(SatisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SatisDto>> Tamamla(int id, CancellationToken iptalToken = default) =>
        Ok(await _servis.TamamlaAsync(id, iptalToken));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Iptal, YetkiKodlari.Satis.Guncelle)]
    [ProducesResponseType(typeof(SatisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SatisDto>> Iptal(int id, CancellationToken iptalToken = default) =>
        Ok(await _servis.IptalEtAsync(id, iptalToken));
}
