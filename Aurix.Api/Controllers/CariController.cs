using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Cari Yönetimi API — firma kartı, adres, yetkili, hareket.</summary>
[ApiController]
[Route("api/cari")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class CariController : ControllerBase
{
    private readonly ICariYonetimServisi _servis;
    private readonly ICariGrubuYonetimServisi _cariGrubuServis;

    public CariController(ICariYonetimServisi servis, ICariGrubuYonetimServisi cariGrubuServis)
    {
        _servis = servis;
        _cariGrubuServis = cariGrubuServis;
    }

    // —— Cari grubu tanımları ——

    [HttpGet("tanimlar/gruplar")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule, YetkiKodlari.Ayarlar.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<CariGrubuDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CariGrubuDto>>> GruplariListele(
        [FromQuery] bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        return Ok(await _cariGrubuServis.ListeleAsync(aktifMi, iptalToken));
    }

    [HttpPost("tanimlar/gruplar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(CariGrubuDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariGrubuDto>> GrupOlustur(
        [FromBody] CariGrubuOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _cariGrubuServis.OlusturAsync(dto, iptalToken));
    }

    [HttpPut("tanimlar/gruplar/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(CariGrubuDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariGrubuDto>> GrupGuncelle(
        int id,
        [FromBody] CariGrubuGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _cariGrubuServis.GuncelleAsync(id, dto, iptalToken));
    }

    [HttpPost("tanimlar/gruplar/{id:int}/pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle, YetkiKodlari.Ayarlar.Sil)]
    [ProducesResponseType(typeof(CariGrubuDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariGrubuDto>> GrupPasifeAl(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _cariGrubuServis.PasifeAlAsync(id, iptalToken));
    }

    // —— Cari kart ——

    /// <summary>Firma cari listesi (arama, tip, aktif, sayfalama).</summary>
    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<CariListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<CariListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] string? cariTipi = null,
        [FromQuery] bool? aktifMi = true,
        [FromQuery] bool? musteriMi = null,
        [FromQuery] bool? tedarikciMi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var veri = await _servis.ListeleAsync(
            arama, cariTipi, aktifMi, musteriMi, tedarikciMi, sayfa, sayfaBoyutu, iptalToken);
        return Ok(veri);
    }

    /// <summary>Cari detay (kart + adresler + yetkililer).</summary>
    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    [ProducesResponseType(typeof(CariDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CariDetayDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Yeni cari kartı oluşturur.</summary>
    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Ekle)]
    [ProducesResponseType(typeof(CariDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CariDto>> Olustur(
        [FromBody] CariOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Cari kartını günceller.</summary>
    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CariDto>> Guncelle(
        int id,
        [FromBody] CariGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GuncelleAsync(id, dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Cariyi pasife alır (fiziksel silme yok).</summary>
    [HttpPatch("{id:int}/pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.PasifYap, YetkiKodlari.Cari.Guncelle, YetkiKodlari.Cari.Sil)]
    [ProducesResponseType(typeof(CariDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CariDto>> PasifYap(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.PasifYapAsync(id, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Cari aktif/pasif durumunu ayarlar.</summary>
    [HttpPatch("{id:int}/aktif-pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.PasifYap, YetkiKodlari.Cari.Guncelle, YetkiKodlari.Cari.Sil)]
    [ProducesResponseType(typeof(CariDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CariDto>> AktifPasif(
        int id,
        [FromBody] CariAktifPasifDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.AktifPasifAyarlaAsync(id, dto.AktifMi, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Cariyi siler. Cari hareket, satış, alış, kasa veya tamir kullanımı varsa engellenir.</summary>
    [HttpDelete("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Sil)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult> Sil(int id, CancellationToken iptalToken = default)
    {
        await _servis.SilAsync(id, iptalToken);
        return Ok();
    }

    // —— Adres ——

    /// <summary>Cari adreslerini listeler.</summary>
    [HttpGet("{id:int}/adresler")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<CariAdresDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CariAdresDto>>> AdresListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AdresListeleAsync(id, iptalToken));
    }

    /// <summary>Cariye adres ekler.</summary>
    [HttpPost("{id:int}/adresler")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariAdresDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariAdresDto>> AdresEkle(
        int id,
        [FromBody] CariAdresOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AdresEkleAsync(id, dto, iptalToken));
    }

    /// <summary>Cari adresini günceller.</summary>
    [HttpPut("{id:int}/adresler/{adresId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariAdresDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariAdresDto>> AdresGuncelle(
        int id,
        int adresId,
        [FromBody] CariAdresGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AdresGuncelleAsync(id, adresId, dto, iptalToken));
    }

    /// <summary>Cari adresini siler.</summary>
    [HttpDelete("{id:int}/adresler/{adresId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> AdresSil(
        int id,
        int adresId,
        CancellationToken iptalToken = default)
    {
        await _servis.AdresSilAsync(id, adresId, iptalToken);
        return Ok();
    }

    // —— Yetkili ——

    /// <summary>Cari yetkililerini listeler.</summary>
    [HttpGet("{id:int}/yetkililer")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<CariYetkiliDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CariYetkiliDto>>> YetkiliListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.YetkiliListeleAsync(id, iptalToken));
    }

    /// <summary>Cariye yetkili ekler.</summary>
    [HttpPost("{id:int}/yetkililer")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariYetkiliDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariYetkiliDto>> YetkiliEkle(
        int id,
        [FromBody] CariYetkiliOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.YetkiliEkleAsync(id, dto, iptalToken));
    }

    /// <summary>Cari yetkilisini günceller.</summary>
    [HttpPut("{id:int}/yetkililer/{yetkiliId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariYetkiliDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariYetkiliDto>> YetkiliGuncelle(
        int id,
        int yetkiliId,
        [FromBody] CariYetkiliGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.YetkiliGuncelleAsync(id, yetkiliId, dto, iptalToken));
    }

    /// <summary>Cari yetkilisini siler.</summary>
    [HttpDelete("{id:int}/yetkililer/{yetkiliId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> YetkiliSil(
        int id,
        int yetkiliId,
        CancellationToken iptalToken = default)
    {
        await _servis.YetkiliSilAsync(id, yetkiliId, iptalToken);
        return Ok();
    }

    // —— Hareket ——

    /// <summary>
    /// Cari hareketleri (aktif şube) + aktif filtreye göre gerçek bakiye özeti.
    /// Tarih aralığı ve hareket tipi ile filtrelenebilir.
    /// </summary>
    [HttpGet("{id:int}/hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.HareketGoruntule, YetkiKodlari.Cari.Goruntule)]
    [ProducesResponseType(typeof(CariHareketSayfaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CariHareketSayfaDto>> HareketListele(
        int id,
        [FromQuery] DateTime? baslangicTarihi = null,
        [FromQuery] DateTime? bitisTarihi = null,
        [FromQuery] string? hareketTipi = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var veri = await _servis.HareketleriListeleAsync(
            cariId: id,
            subeId: null,
            baslangicTarihi,
            bitisTarihi,
            hareketTipi,
            sayfa,
            sayfaBoyutu,
            iptalToken);
        return Ok(veri);
    }

    /// <summary>
    /// Manuel cari hareket ekler (açılış bakiyesi, ödeme, tahsilat vb.).
    /// Satış/Alış/Kasa modülleri devreye girene kadar bakiye girişi için kullanılır.
    /// </summary>
    [HttpPost("{id:int}/hareketler")]
    [FirmaYetkiGerekli(YetkiKodlari.Cari.HareketEkle, YetkiKodlari.Cari.Guncelle)]
    [ProducesResponseType(typeof(CariHareketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CariHareketDto>> HareketEkle(
        int id,
        [FromBody] CariHareketOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.HareketEkleAsync(id, dto, iptalToken);
        return Ok(kayit);
    }
}
