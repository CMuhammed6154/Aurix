using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Şube bazlı stok bakiyesi ve stok hareketleri API.</summary>
[ApiController]
[Route("api/stok")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class StokController : ControllerBase
{
    private readonly IStokYonetimServisi _servis;

    public StokController(IStokYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<StokListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<StokListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] int? subeId = null,
        [FromQuery] int? urunId = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new StokFiltreDto
        {
            Arama = arama,
            SubeId = subeId,
            UrunId = urunId,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.ListeleAsync(filtre, iptalToken));
    }

    [HttpGet("bakiye")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule, YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Cikis, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Transfer)]
    [ProducesResponseType(typeof(StokDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokDto>> BakiyeGetir(
        [FromQuery] int subeId,
        [FromQuery] int urunId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.BakiyeGetirAsync(subeId, urunId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Ürünün yetkili şubelerdeki bakiyeleri ve toplamı.</summary>
    [HttpGet("urun/{urunId:int}/ozet")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    [ProducesResponseType(typeof(StokUrunOzetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokUrunOzetDto>> UrunOzet(
        int urunId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.UrunOzetGetirAsync(urunId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Ürünün kritik stok eşiğini ayarlar; boş değer eşiği kaldırır.</summary>
    [HttpPut("urun/{urunId:int}/kritik-esik")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> KritikEsikAyarla(
        int urunId,
        [FromBody] KritikEsikGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        await _servis.KritikEsikAyarlaAsync(urunId, dto.KritikStokMiktari, iptalToken);
        return NoContent();
    }

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    [ProducesResponseType(typeof(StokDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpGet("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Cikis, YetkiKodlari.Stok.Transfer)]
    [ProducesResponseType(typeof(SayfalamaYanit<StokHareketListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<StokHareketListeDto>>> HareketListele(
        [FromQuery] int? urunId = null,
        [FromQuery] int? subeId = null,
        [FromQuery] string? hareketTipi = null,
        [FromQuery] string? kaynakTipi = null,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new StokHareketFiltreDto
        {
            UrunId = urunId,
            SubeId = subeId,
            HareketTipi = hareketTipi,
            KaynakTipi = kaynakTipi,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.HareketListeleAsync(filtre, iptalToken));
    }

    [HttpGet("hareketler/{hareketId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Cikis, YetkiKodlari.Stok.Transfer)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokHareketDto>> HareketGetir(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.HareketGetirAsync(hareketId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost("giris")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StokHareketDto>> ManuelGiris(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.ManuelGirisAsync(dto, iptalToken));

    [HttpPost("hareketler/giris")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Giris, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    public Task<ActionResult<StokHareketDto>> ManuelGirisHareket(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        ManuelGiris(dto, iptalToken);

    [HttpPost("cikis")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Cikis, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StokHareketDto>> ManuelCikis(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.ManuelCikisAsync(dto, iptalToken));

    [HttpPost("hareketler/cikis")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Cikis, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    public Task<ActionResult<StokHareketDto>> ManuelCikisHareket(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        ManuelCikis(dto, iptalToken);

    /// <summary>Şubeler arası stok transferi (çıkış + giriş, tek transaction).</summary>
    [HttpPost("transfer")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Transfer, YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokTransferSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StokTransferSonucDto>> Transfer(
        [FromBody] StokTransferDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.TransferAsync(dto, iptalToken));
}
