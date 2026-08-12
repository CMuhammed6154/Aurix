using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Şube bazlı kasa kartları ve kasa hareketleri API.</summary>
[ApiController]
[Route("api/kasa")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class KasaController : ControllerBase
{
    private readonly IKasaYonetimServisi _servis;

    public KasaController(IKasaYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<KasaListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<KasaListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? paraBirimi = null,
        [FromQuery] bool? aktifMi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new KasaFiltreDto
        {
            Arama = arama,
            SubeId = subeId,
            ParaBirimi = paraBirimi,
            AktifMi = aktifMi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.ListeleAsync(filtre, iptalToken));
    }

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    [ProducesResponseType(typeof(KasaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<KasaDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Ekle)]
    [ProducesResponseType(typeof(KasaDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<KasaDto>> Olustur(
        [FromBody] KasaOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Guncelle)]
    [ProducesResponseType(typeof(KasaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<KasaDto>> Guncelle(
        int id,
        [FromBody] KasaGuncelleDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelleAsync(id, dto, iptalToken));

    [HttpGet("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule, YetkiKodlari.Kasa.HareketGoruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<KasaHareketListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<KasaHareketListeDto>>> HareketListele(
        [FromQuery] int? kasaId = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? hareketTipi = null,
        [FromQuery] int? cariId = null,
        [FromQuery] string? paraBirimi = null,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new KasaHareketFiltreDto
        {
            KasaId = kasaId,
            SubeId = subeId,
            HareketTipi = hareketTipi,
            CariId = cariId,
            ParaBirimi = paraBirimi,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.HareketListeleAsync(filtre, iptalToken));
    }

    [HttpGet("hareketler/{hareketId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule, YetkiKodlari.Kasa.HareketGoruntule)]
    [ProducesResponseType(typeof(KasaHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<KasaHareketDto>> HareketGetir(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.HareketGetirAsync(hareketId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    [ProducesResponseType(typeof(KasaHareketDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<KasaHareketDto>> HareketOlustur(
        [FromBody] KasaHareketOlusturDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.HareketOlusturAsync(dto, iptalToken));

    [HttpPost("transfer")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Transfer, YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    [ProducesResponseType(typeof(KasaTransferSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<KasaTransferSonucDto>> Transfer(
        [FromBody] KasaTransferDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.TransferAsync(dto, iptalToken));
}
