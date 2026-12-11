using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Konsinye (verilen / alınan) takibi. Yetki: Stok.</summary>
[ApiController]
[Route("api/konsinye")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class KonsinyeController : ControllerBase
{
    private readonly IKonsinyeYonetimServisi _servis;

    public KonsinyeController(IKonsinyeYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<KonsinyeListeDto>>> Listele(
        [FromQuery] string? yon = null,
        [FromQuery] string? durum = null,
        [FromQuery] string? arama = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(yon, durum, arama, sayfa, sayfaBoyutu, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    public async Task<ActionResult<KonsinyeDetayDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<KonsinyeDetayDto>> Olustur(
        [FromBody] KonsinyeOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/satis")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<KonsinyeDetayDto>> Satis(
        int id, [FromBody] KonsinyeIslemDto dto, CancellationToken ct = default) =>
        Ok(await _servis.SatisBildirAsync(id, dto, ct));

    [HttpPost("{id:int}/iade")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<KonsinyeDetayDto>> Iade(
        int id, [FromBody] KonsinyeIslemDto dto, CancellationToken ct = default) =>
        Ok(await _servis.IadeAlAsync(id, dto, ct));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<KonsinyeDetayDto>> Iptal(int id, CancellationToken ct = default) =>
        Ok(await _servis.IptalEtAsync(id, ct));
}
