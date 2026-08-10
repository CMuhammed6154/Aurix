using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Tamir / Servis API — Firma + Şube operasyonel kayıt.</summary>
[ApiController]
[Route("api/tamir")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class TamirController : ControllerBase
{
    private readonly ITamirYonetimServisi _servis;

    public TamirController(ITamirYonetimServisi servis)
    {
        _servis = servis;
    }

    /// <summary>Yetkili şubelerdeki tamir listesi (arama, durum, şube, tarih, sayfalama).</summary>
    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<TamirListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<TamirListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] string? durum = null,
        [FromQuery] int? subeId = null,
        [FromQuery] int? cariId = null,
        [FromQuery] DateTime? kabulBaslangic = null,
        [FromQuery] DateTime? kabulBitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new TamirFiltreDto
        {
            Arama = arama,
            Durum = durum,
            SubeId = subeId,
            CariId = cariId,
            KabulBaslangic = kabulBaslangic,
            KabulBitis = kabulBitis,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        var veri = await _servis.ListeleAsync(filtre, iptalToken);
        return Ok(veri);
    }

    /// <summary>Tamir detay.</summary>
    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.Goruntule)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TamirDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Yeni tamir / servis kaydı. TamirNo sistem tarafından üretilir.</summary>
    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.Ekle)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TamirDto>> Olustur(
        [FromBody] TamirOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Tamir bilgilerini günceller (kapalı kayıtlar hariç).</summary>
    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.Guncelle)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TamirDto>> Guncelle(
        int id,
        [FromBody] TamirGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GuncelleAsync(id, dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Durum günceller (TeslimEdildi yalnızca teslim endpoint'i ile).</summary>
    [HttpPatch("{id:int}/durum")]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.DurumGuncelle, YetkiKodlari.Tamir.Guncelle)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TamirDto>> DurumGuncelle(
        int id,
        [FromBody] TamirDurumGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.DurumGuncelleAsync(id, dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Ürünü müşteriye teslim eder; Durum = TeslimEdildi.</summary>
    [HttpPost("{id:int}/teslim")]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.TeslimEt, YetkiKodlari.Tamir.Guncelle)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TamirDto>> TeslimEt(
        int id,
        [FromBody] TamirTeslimDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.TeslimEtAsync(id, dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Tamir kaydını iptal eder (fiziksel silme yok).</summary>
    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Tamir.DurumGuncelle, YetkiKodlari.Tamir.Guncelle)]
    [ProducesResponseType(typeof(TamirDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TamirDto>> IptalEt(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.IptalEtAsync(id, iptalToken);
        return Ok(kayit);
    }
}
