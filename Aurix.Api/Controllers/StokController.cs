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

    /// <summary>Yetkili şubelerdeki stok bakiyeleri.</summary>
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

    /// <summary>Stok bakiye detayı (şube yetkisi zorunlu).</summary>
    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    [ProducesResponseType(typeof(StokDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Yetkili şubelerdeki stok hareketleri.</summary>
    [HttpGet("hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule, YetkiKodlari.Stok.Hareket)]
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

    /// <summary>Stok hareket detayı.</summary>
    [HttpGet("hareketler/{hareketId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule, YetkiKodlari.Stok.Hareket)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StokHareketDto>> HareketGetir(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.HareketGetirAsync(hareketId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Manuel stok girişi (KaynakTipi = Manuel).</summary>
    [HttpPost("hareketler/giris")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<StokHareketDto>> ManuelGiris(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.ManuelGirisAsync(dto, iptalToken));
    }

    /// <summary>Manuel stok çıkışı (KaynakTipi = Manuel).</summary>
    [HttpPost("hareketler/cikis")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    [ProducesResponseType(typeof(StokHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<StokHareketDto>> ManuelCikis(
        [FromBody] StokHareketManuelDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.ManuelCikisAsync(dto, iptalToken));
    }
}
