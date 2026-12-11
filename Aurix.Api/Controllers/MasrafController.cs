using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Masraf / gider kayıtları ve masraf kategorileri. Yetki: Kasa.</summary>
[ApiController]
[Route("api/masraf")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class MasrafController : ControllerBase
{
    private readonly IMasrafYonetimServisi _servis;

    public MasrafController(IMasrafYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<MasrafDto>>> Listele(
        [FromQuery] string? durum = null,
        [FromQuery] int? kategoriId = null,
        [FromQuery] string? arama = null,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(durum, kategoriId, arama, baslangic, bitis, sayfa, sayfaBoyutu, ct));

    [HttpGet("ozet")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<MasrafOzetDto>>> Ozet(
        [FromQuery] DateTime? baslangic = null, [FromQuery] DateTime? bitis = null, CancellationToken ct = default) =>
        Ok(await _servis.OzetAsync(baslangic, bitis, ct));

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<MasrafDto>> Olustur([FromBody] MasrafOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<MasrafDto>> Iptal(int id, CancellationToken ct = default) =>
        Ok(await _servis.IptalEtAsync(id, ct));

    [HttpGet("kategoriler")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<MasrafKategorisiDto>>> Kategoriler(
        [FromQuery] bool? aktifMi = null, CancellationToken ct = default) =>
        Ok(await _servis.KategorileriListeleAsync(aktifMi, ct));

    [HttpPost("kategoriler")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<MasrafKategorisiDto>> KategoriOlustur(
        [FromBody] MasrafKategorisiKaydetDto dto, CancellationToken ct = default) =>
        Ok(await _servis.KategoriOlusturAsync(dto, ct));

    [HttpPut("kategoriler/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Guncelle)]
    public async Task<ActionResult<MasrafKategorisiDto>> KategoriGuncelle(
        int id, [FromBody] MasrafKategorisiKaydetDto dto, CancellationToken ct = default) =>
        Ok(await _servis.KategoriGuncelleAsync(id, dto, ct));
}
