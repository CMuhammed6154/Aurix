using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Havale istekleri (onayla → banka hareketi). Yetki: Banka.</summary>
[ApiController]
[Route("api/havale-istegi")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class HavaleIstegiController : ControllerBase
{
    private readonly IHavaleIstegiYonetimServisi _servis;

    public HavaleIstegiController(IHavaleIstegiYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<HavaleIstegiDto>>> Listele(
        [FromQuery] string? yon = null,
        [FromQuery] string? durum = null,
        [FromQuery] string? arama = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(yon, durum, arama, sayfa, sayfaBoyutu, ct));

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Hareket, YetkiKodlari.Banka.Ekle)]
    public async Task<ActionResult<HavaleIstegiDto>> Olustur([FromBody] HavaleIstegiOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/onayla")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Hareket, YetkiKodlari.Banka.Ekle)]
    public async Task<ActionResult<HavaleIstegiDto>> Onayla(int id, CancellationToken ct = default) =>
        Ok(await _servis.OnaylaAsync(id, ct));

    [HttpPost("{id:int}/reddet")]
    [FirmaYetkiGerekli(YetkiKodlari.Banka.Hareket, YetkiKodlari.Banka.Ekle)]
    public async Task<ActionResult<HavaleIstegiDto>> Reddet(int id, CancellationToken ct = default) =>
        Ok(await _servis.ReddetAsync(id, ct));
}
