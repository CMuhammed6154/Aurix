using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Döviz alış-satış (kasalar arası kurlu çevrim). Yetki: Kasa.</summary>
[ApiController]
[Route("api/doviz-cevrim")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class DovizCevrimController : ControllerBase
{
    private readonly IDovizCevrimYonetimServisi _servis;

    public DovizCevrimController(IDovizCevrimYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<DovizCevrimDto>>> Listele(
        [FromQuery] string? yon = null,
        [FromQuery] string? durum = null,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(yon, durum, baslangic, bitis, sayfa, sayfaBoyutu, ct));

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Transfer)]
    public async Task<ActionResult<DovizCevrimDto>> Olustur([FromBody] DovizCevrimOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Transfer)]
    public async Task<ActionResult<DovizCevrimDto>> Iptal(int id, CancellationToken ct = default) =>
        Ok(await _servis.IptalEtAsync(id, ct));
}
