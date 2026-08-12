using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/rapor")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class RaporController : ControllerBase
{
    private readonly IRaporYonetimServisi _servis;

    public RaporController(IRaporYonetimServisi servis) => _servis = servis;

    [HttpGet("ozet")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule)]
    [ProducesResponseType(typeof(RaporOzetDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RaporOzetDto>> Ozet(CancellationToken iptalToken = default) =>
        Ok(await _servis.OzetGetirAsync(iptalToken));

    [HttpGet("satis")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Satis)]
    public async Task<ActionResult<RaporBelgeSonucDto>> Satis(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.SatisRaporuAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("alis")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Alis)]
    public async Task<ActionResult<RaporBelgeSonucDto>> Alis(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.AlisRaporuAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("kasa")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Kasa)]
    public async Task<ActionResult<RaporKasaSonucDto>> Kasa(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.KasaRaporuAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("stok/durum")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Stok)]
    public async Task<ActionResult<SayfalamaYanit<RaporStokDurumSatirDto>>> StokDurum(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.StokDurumAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("stok/hareket")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Stok)]
    public async Task<ActionResult<SayfalamaYanit<RaporStokHareketSatirDto>>> StokHareket(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.StokHareketAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("cari")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Cari)]
    public async Task<ActionResult<SayfalamaYanit<RaporCariOzetSatirDto>>> Cari(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.CariOzetAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("cari/hareket")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Cari)]
    public async Task<ActionResult<SayfalamaYanit<RaporCariHareketSatirDto>>> CariHareket(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.CariHareketAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("urun")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Urun)]
    public async Task<ActionResult<SayfalamaYanit<RaporUrunSatirDto>>> Urun(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.UrunRaporuAsync(filtre ?? new RaporFiltreDto(), iptalToken));

    [HttpGet("tamir")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Tamir)]
    public async Task<ActionResult<object>> Tamir(
        [FromQuery] RaporFiltreDto filtre,
        CancellationToken iptalToken = default)
    {
        var (ozet, liste) = await _servis.TamirRaporuAsync(filtre ?? new RaporFiltreDto(), iptalToken);
        return Ok(new { ozet, liste });
    }
}
