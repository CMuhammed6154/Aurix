using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Gün sonu (kasa kapanışı ve sayım farkı). Yetki: Kasa.</summary>
[ApiController]
[Route("api/gun-sonu")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class GunSonuController : ControllerBase
{
    private readonly IGunSonuYonetimServisi _servis;

    public GunSonuController(IGunSonuYonetimServisi servis) => _servis = servis;

    [HttpGet("onizleme")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<GunSonuKasaDto>>> Onizleme([FromQuery] DateTime tarih, CancellationToken ct = default) =>
        Ok(await _servis.OnizlemeAsync(tarih, ct));

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<GunSonuDto>>> Listele(
        [FromQuery] DateTime? baslangic = null, [FromQuery] DateTime? bitis = null, [FromQuery] int limit = 60,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(baslangic, bitis, limit, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<GunSonuDto>> Getir(int id, CancellationToken ct = default)
    {
        var g = await _servis.GetirAsync(id, ct);
        return g is null ? NotFound() : Ok(g);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<GunSonuDto>> Kapat([FromBody] GunSonuKaydetDto dto, CancellationToken ct = default) =>
        Ok(await _servis.KapatAsync(dto, ct));
}
