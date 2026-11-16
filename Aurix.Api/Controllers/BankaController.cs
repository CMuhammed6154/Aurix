using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Şube bazlı banka hesapları ve banka hareketleri API.</summary>
[ApiController]
[Route("api/banka")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class BankaController : ControllerBase
{
    private readonly IBankaYonetimServisi _servis;

    public BankaController(IBankaYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<BankaHesapListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<BankaHesapListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? paraBirimi = null,
        [FromQuery] bool? aktifMi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new BankaHesapFiltreDto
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
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Goruntule)]
    [ProducesResponseType(typeof(BankaHesapDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BankaHesapDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Ekle)]
    [ProducesResponseType(typeof(BankaHesapDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<BankaHesapDto>> Olustur(
        [FromBody] BankaHesapOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Guncelle)]
    [ProducesResponseType(typeof(BankaHesapDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BankaHesapDto>> Guncelle(
        int id,
        [FromBody] BankaHesapGuncelleDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelleAsync(id, dto, iptalToken));

    [HttpGet("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Goruntule, YetkiKodlari.Banka.HareketGoruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<BankaHareketListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<BankaHareketListeDto>>> HareketListele(
        [FromQuery] int? bankaHesapId = null,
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
        var filtre = new BankaHareketFiltreDto
        {
            BankaHesapId = bankaHesapId,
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
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Goruntule, YetkiKodlari.Banka.HareketGoruntule)]
    [ProducesResponseType(typeof(BankaHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BankaHareketDto>> HareketGetir(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.HareketGetirAsync(hareketId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Hareket, YetkiKodlari.Banka.Ekle)]
    [ProducesResponseType(typeof(BankaHareketDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BankaHareketDto>> HareketOlustur(
        [FromBody] BankaHareketOlusturDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.HareketOlusturAsync(dto, iptalToken));

    [HttpPost("transfer")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Transfer, YetkiKodlari.Banka.Hareket, YetkiKodlari.Banka.Ekle)]
    [ProducesResponseType(typeof(BankaTransferSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BankaTransferSonucDto>> Transfer(
        [FromBody] BankaTransferDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.TransferAsync(dto, iptalToken));
}
