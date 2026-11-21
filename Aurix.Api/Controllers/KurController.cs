using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Firma geneli altın / döviz kurları API.</summary>
[ApiController]
[Route("api/kur")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class KurController : ControllerBase
{
    private readonly IKurYonetimServisi _servis;
    private readonly IKurCanliServisi _canli;

    public KurController(IKurYonetimServisi servis, IKurCanliServisi canli)
    {
        _servis = servis;
        _canli = canli;
    }

    /// <summary>
    /// TCMB canlı kur paneli (DB'ye yazılmaz). Dış servise erişilemezse (bağlantı hatası,
    /// timeout, geçersiz veri) <see cref="Aurix.Application.Exceptions.AurixDisServisException"/>
    /// fırlatılır ve merkezi GlobalExceptionHandler tarafından standart hata formatında (502)
    /// yanıtlanır — burada ayrıca yakalanmaz, böylece beklenmeyen hatalar da aynı merkezi
    /// loglama/yanıt yoluna düşer.
    /// </summary>
    [HttpGet("canli")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(KurCanliSonucDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<KurCanliSonucDto>> CanliGetir(CancellationToken iptalToken = default) =>
        Ok(await _canli.CanliGetirAsync(iptalToken));

    [HttpGet("guncel")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<KurListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<KurListeDto>>> GuncelListele(
        [FromQuery] string? kurTuru = null,
        [FromQuery] DateTime? tarih = null,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelListeleAsync(kurTuru, tarih, iptalToken));

    [HttpGet("guncel/{kod}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(KurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<KurDto>> GuncelGetir(
        string kod,
        [FromQuery] string? kurTuru = null,
        [FromQuery] DateTime? tarih = null,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GuncelGetirAsync(kod, kurTuru, tarih, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpGet("altin")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<KurListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<KurListeDto>>> AltinGuncel(
        [FromQuery] DateTime? tarih = null,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelListeleAsync("Altin", tarih, iptalToken));

    [HttpGet("doviz")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<KurListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<KurListeDto>>> DovizGuncel(
        [FromQuery] DateTime? tarih = null,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.GuncelListeleAsync("Doviz", tarih, iptalToken));

    [HttpGet("gecmis")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule, YetkiKodlari.Kur.GecmisGoruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<KurListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<KurListeDto>>> Gecmis(
        [FromQuery] string? kurTuru = null,
        [FromQuery] string? kod = null,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] string? kaynak = null,
        [FromQuery] bool? aktifMi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new KurFiltreDto
        {
            KurTuru = kurTuru,
            Kod = kod,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            Kaynak = kaynak,
            AktifMi = aktifMi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        return Ok(await _servis.GecmisListeleAsync(filtre, iptalToken));
    }

    [HttpPost("hesapla/has")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(KurHasHesapSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<KurHasHesapSonucDto>> HasHesapla(
        [FromBody] KurHasHesapIstekDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.HasHesaplaAsync(dto, iptalToken));

    /// <summary>Ayar bazlı kuyumculuk fiyatlandırması (C2) — merkezi hesaplama motorunu kullanır.</summary>
    [HttpPost("hesapla/fiyat")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(KurAyarFiyatHesapSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<KurAyarFiyatHesapSonucDto>> AyarFiyatHesapla(
        [FromBody] KurAyarFiyatHesapIstekDto dto,
        CancellationToken iptalToken = default) =>
        Ok(await _servis.AyarFiyatHesaplaAsync(dto, iptalToken));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Goruntule)]
    [ProducesResponseType(typeof(KurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<KurDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Ekle)]
    [ProducesResponseType(typeof(KurDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<KurDto>> Olustur(
        [FromBody] KurOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    /// <summary>Geçmişi bozmadan yeni revizyon satırı ekler.</summary>
    [HttpPost("{id:int}/revizyon")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Guncelle, YetkiKodlari.Kur.Ekle)]
    [ProducesResponseType(typeof(KurDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<KurDto>> Revizyon(
        int id,
        [FromBody] KurRevizyonDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.RevizyonEkleAsync(id, dto, iptalToken);
        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, kayit);
    }

    [HttpPost("{id:int}/pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Kur.Guncelle)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> PasifeAl(int id, CancellationToken iptalToken = default)
    {
        await _servis.PasifeAlAsync(id, iptalToken);
        return NoContent();
    }
}
