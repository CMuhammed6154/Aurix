using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Aurix.Infrastructure.Tenant;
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
    private readonly ITenantContextAccessor _tenantAccessor;

    public RaporController(IRaporYonetimServisi servis, ITenantContextAccessor tenantAccessor)
    {
        _servis = servis;
        _tenantAccessor = tenantAccessor;
    }

    private string FirmaAdiAl() => _tenantAccessor.Current?.FirmaAdi ?? string.Empty;

    [HttpGet("ozet")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule)]
    [ProducesResponseType(typeof(RaporOzetDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RaporOzetDto>> Ozet(CancellationToken iptalToken = default) =>
        Ok(await _servis.OzetGetirAsync(iptalToken));

    /// <summary>Eşik tutarı aşan alış/satış işlemleri (MASAK incelemesi için).</summary>
    [HttpGet("masak")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule)]
    public async Task<ActionResult<MasakRaporSonucDto>> Masak(
        [FromServices] IMasakRaporServisi masak,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null,
        [FromQuery] decimal esik = 0,
        CancellationToken iptalToken = default) =>
        Ok(await masak.GetirAsync(baslangic, bitis, esik, iptalToken));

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

    // ---- Dışa aktarma (C-17): CSV/XLSX/PDF — mevcut filtreleri ve yetki kontrollerini kullanır ----

    [HttpGet("satis/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Satis)]
    public async Task<IActionResult> SatisExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("satis", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("alis/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Alis)]
    public async Task<IActionResult> AlisExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("alis", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("kasa/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Kasa)]
    public async Task<IActionResult> KasaExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("kasa", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("stok/durum/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Stok)]
    public async Task<IActionResult> StokDurumExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("stok-durum", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("stok/hareket/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Stok)]
    public async Task<IActionResult> StokHareketExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("stok-hareket", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("cari/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Cari)]
    public async Task<IActionResult> CariExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("cari", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("cari/hareket/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Cari)]
    public async Task<IActionResult> CariHareketExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("cari-hareket", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("urun/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Urun)]
    public async Task<IActionResult> UrunExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("urun", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }

    [HttpGet("tamir/export")]
    [FirmaYetkiGerekli(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.Rapor.Tamir)]
    public async Task<IActionResult> TamirExport(
        [FromQuery] RaporFiltreDto filtre, [FromQuery] string format = "csv", CancellationToken iptalToken = default)
    {
        var sonuc = await _servis.DisaAktarAsync("tamir", filtre ?? new RaporFiltreDto(), format, FirmaAdiAl(), iptalToken);
        return File(sonuc.Veri, sonuc.IcerikTipi, sonuc.DosyaAdi);
    }
}
