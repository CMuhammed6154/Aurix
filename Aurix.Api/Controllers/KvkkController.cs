using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>KVKK onay kayıtları (cari bazlı). Yetki: Cari.</summary>
[ApiController]
[Route("api/kvkk")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class KvkkController : ControllerBase
{
    private readonly IKvkkYonetimServisi _servis;

    public KvkkController(IKvkkYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<KvkkOnayDto>>> Listele(
        [FromQuery] int? cariId = null, [FromQuery] string? tur = null, [FromQuery] string? durum = null,
        [FromQuery] int sayfa = 1, [FromQuery] int sayfaBoyutu = 20, CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(cariId, tur, durum, sayfa, sayfaBoyutu, ct));

    [HttpGet("cari-ozet")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<KvkkCariOzetDto>>> CariOzet(
        [FromQuery] string? arama = null, [FromQuery] int limit = 200, CancellationToken ct = default) =>
        Ok(await _servis.CariOzetAsync(arama, limit, ct));

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    public async Task<ActionResult<KvkkOnayDto>> Olustur([FromBody] KvkkOnayOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/geri-al")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    public async Task<ActionResult<KvkkOnayDto>> GeriAl(int id, CancellationToken ct = default) =>
        Ok(await _servis.GeriAlAsync(id, ct));
}
