using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Karma tahsilat/ödeme (çok kasalı tek belge). Yetki: Kasa.</summary>
[ApiController]
[Route("api/karma-islem")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class KarmaIslemController : ControllerBase
{
    private readonly IKarmaIslemYonetimServisi _servis;

    public KarmaIslemController(IKarmaIslemYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<KarmaIslemDto>>> Listele(
        [FromQuery] string? yon = null,
        [FromQuery] string? durum = null,
        [FromQuery] int? cariId = null,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(yon, durum, cariId, baslangic, bitis, sayfa, sayfaBoyutu, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<KarmaIslemDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<KarmaIslemDto>> Olustur([FromBody] KarmaIslemOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<KarmaIslemDto>> Iptal(int id, CancellationToken ct = default) =>
        Ok(await _servis.IptalEtAsync(id, ct));
}
