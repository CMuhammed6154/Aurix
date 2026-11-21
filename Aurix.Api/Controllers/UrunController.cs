using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Ürün Yönetimi API — firma kartı, barkod, taş, tanımlar. SubeId filtresi yok.</summary>
[ApiController]
[Route("api/urun")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class UrunController : ControllerBase
{
    private readonly IUrunYonetimServisi _servis;
    private readonly IUrunFiyatlandirmaServisi _fiyatServisi;

    public UrunController(IUrunYonetimServisi servis, IUrunFiyatlandirmaServisi fiyatServisi)
    {
        _servis = servis;
        _fiyatServisi = fiyatServisi;
    }

    // —— Ürün kart ——

    /// <summary>Firma ürün listesi (arama, filtre, sayfalama).</summary>
    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(SayfalamaYanit<UrunListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<SayfalamaYanit<UrunListeDto>>> Listele(
        [FromQuery] string? arama = null,
        [FromQuery] string? urunNo = null,
        [FromQuery] string? urunAdi = null,
        [FromQuery] string? urunTipi = null,
        [FromQuery] int? urunGrubuId = null,
        [FromQuery] int? madenId = null,
        [FromQuery] int? ayarId = null,
        [FromQuery] bool? aktifMi = true,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var filtre = new UrunFiltreDto
        {
            Arama = arama,
            UrunNo = urunNo,
            UrunAdi = urunAdi,
            UrunTipi = urunTipi,
            UrunGrubuId = urunGrubuId,
            MadenId = madenId,
            AyarId = ayarId,
            AktifMi = aktifMi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        };
        var veri = await _servis.ListeleAsync(filtre, iptalToken);
        return Ok(veri);
    }

    /// <summary>Ürün detay (kart + barkodlar + taşlar).</summary>
    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(UrunDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunDetayDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Yeni ürün kartı oluşturur. UrunNo sistem tarafından üretilir.</summary>
    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Ekle)]
    [ProducesResponseType(typeof(UrunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<UrunDto>> Olustur(
        [FromBody] UrunOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.OlusturAsync(dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Ürün kartını günceller. UrunNo değiştirilemez.</summary>
    [HttpPut("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunDto>> Guncelle(
        int id,
        [FromBody] UrunGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GuncelleAsync(id, dto, iptalToken);
        return Ok(kayit);
    }

    /// <summary>
    /// Ürün maliyeti + satış fiyatı + kârlılık önizlemesi (C3) — merkezi hesaplama motorunu
    /// kullanır, hiçbir kalıcı yazma yapmaz.
    /// </summary>
    [HttpGet("{id:int}/fiyat-hesapla")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(UrunMaliyetFiyatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunMaliyetFiyatDto>> FiyatHesapla(
        int id, CancellationToken iptalToken = default) =>
        Ok(await _fiyatServisi.HesaplaAsync(id, iptalToken));

    /// <summary>Satış fiyatı tipini/değerini kullanıcı onayıyla günceller ve geçmişe yazar.</summary>
    [HttpPut("{id:int}/fiyat")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunDto>> FiyatGuncelle(
        int id, [FromBody] UrunFiyatGuncelleDto dto, CancellationToken iptalToken = default) =>
        Ok(await _fiyatServisi.FiyatGuncelleAsync(id, dto, iptalToken));

    /// <summary>Bir ürünün fiyat/maliyet değişiklik geçmişi (en yeniden eskiye).</summary>
    [HttpGet("{id:int}/fiyat-gecmisi")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunFiyatGecmisiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunFiyatGecmisiDto>>> FiyatGecmisi(
        int id, CancellationToken iptalToken = default) =>
        Ok(await _fiyatServisi.GecmisGetirAsync(id, iptalToken));

    /// <summary>
    /// Otomatik/MaliyetYuzdeKar/MaliyetSabitKar tipli aktif ürünleri güncel kur ve maliyetle
    /// yeniden hesaplar. Sabit (manuel) tipli ürünlere dokunmaz.
    /// </summary>
    [HttpPost("fiyat/toplu-guncelle")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunTopluFiyatGuncelleSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunTopluFiyatGuncelleSonucDto>> TopluFiyatGuncelle(
        CancellationToken iptalToken = default) =>
        Ok(await _fiyatServisi.TopluGuncelleAsync(iptalToken));

    /// <summary>Ürünü pasife alır (fiziksel silme yok).</summary>
    [HttpPatch("{id:int}/pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.PasifYap, YetkiKodlari.Urun.Guncelle, YetkiKodlari.Urun.Sil)]
    [ProducesResponseType(typeof(UrunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunDto>> PasifYap(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.PasifYapAsync(id, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Ürün aktif/pasif durumunu ayarlar.</summary>
    [HttpPatch("{id:int}/aktif-pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.PasifYap, YetkiKodlari.Urun.Guncelle, YetkiKodlari.Urun.Sil)]
    [ProducesResponseType(typeof(UrunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunDto>> AktifPasif(
        int id,
        [FromBody] UrunAktifPasifDto dto,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.AktifPasifAyarlaAsync(id, dto.AktifMi, iptalToken);
        return Ok(kayit);
    }

    /// <summary>Ürünü siler. Stok veya ticari/tamir kullanımı varsa engellenir.</summary>
    [HttpDelete("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Sil)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult> Sil(int id, CancellationToken iptalToken = default)
    {
        await _servis.SilAsync(id, iptalToken);
        return Ok();
    }

    // —— Barkod ——

    /// <summary>Ürün barkodlarını listeler.</summary>
    [HttpGet("{id:int}/barkodlar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunBarkodDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunBarkodDto>>> BarkodListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.BarkodListeleAsync(id, iptalToken));
    }

    /// <summary>Ürün barkod listesini değiştirir (toplu).</summary>
    [HttpPut("{id:int}/barkodlar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunBarkodDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<IReadOnlyList<UrunBarkodDto>>> BarkodlariKaydet(
        int id,
        [FromBody] IReadOnlyList<UrunBarkodOlusturDto> barkodlar,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.BarkodlariKaydetAsync(id, barkodlar, iptalToken));
    }

    // —— Taş ——

    /// <summary>Ürün taş satırlarını listeler.</summary>
    [HttpGet("{id:int}/taslar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunTasDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunTasDto>>> TasListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.TasListeleAsync(id, iptalToken));
    }

    /// <summary>Ürün taş satırlarını değiştirir (toplu).</summary>
    [HttpPut("{id:int}/taslar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunTasDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunTasDto>>> TaslariKaydet(
        int id,
        [FromBody] IReadOnlyList<UrunTasOlusturDto> taslar,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.TaslariKaydetAsync(id, taslar, iptalToken));
    }

    // —— Bileşen (taş dışı: altın dışı metal / diğer malzeme) ——

    /// <summary>Ürünün taş dışı bileşenlerini listeler.</summary>
    [HttpGet("{id:int}/bilesenler")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunBilesenDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunBilesenDto>>> BilesenListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.BilesenListeleAsync(id, iptalToken));
    }

    /// <summary>Ürünün taş dışı bileşenlerini değiştirir (toplu).</summary>
    [HttpPut("{id:int}/bilesenler")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunBilesenDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunBilesenDto>>> BilesenleriKaydet(
        int id,
        [FromBody] IReadOnlyList<UrunBilesenOlusturDto> bilesenler,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.BilesenleriKaydetAsync(id, bilesenler, iptalToken));
    }

    // —— Varyant ——

    /// <summary>Bir ana ürüne bağlı varyantları listeler.</summary>
    [HttpGet("{id:int}/varyantlar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunListeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunListeDto>>> VaryantListele(
        int id,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.VaryantListeleAsync(id, iptalToken));
    }

    // —— Sertifika ——

    /// <summary>Ürün sertifikalarını listeler.</summary>
    [HttpGet("{id:int}/sertifikalar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunSertifikaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunSertifikaDto>>> SertifikaListele(
        int id,
        [FromQuery] bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.SertifikaListeleAsync(id, aktifMi, iptalToken));
    }

    /// <summary>Tek sertifika detayı.</summary>
    [HttpGet("{id:int}/sertifikalar/{sertifikaId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(UrunSertifikaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrunSertifikaDto>> SertifikaGetir(
        int id,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        var kayit = await _servis.SertifikaGetirAsync(id, sertifikaId, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    /// <summary>Ürüne sertifika ekler.</summary>
    [HttpPost("{id:int}/sertifikalar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Ekle, YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunSertifikaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunSertifikaDto>> SertifikaEkle(
        int id,
        [FromBody] UrunSertifikaOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.SertifikaEkleAsync(id, dto, iptalToken));
    }

    /// <summary>Sertifika günceller.</summary>
    [HttpPut("{id:int}/sertifikalar/{sertifikaId:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunSertifikaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunSertifikaDto>> SertifikaGuncelle(
        int id,
        int sertifikaId,
        [FromBody] UrunSertifikaGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.SertifikaGuncelleAsync(id, sertifikaId, dto, iptalToken));
    }

    /// <summary>Sertifikayı pasife alır.</summary>
    [HttpPost("{id:int}/sertifikalar/{sertifikaId:int}/pasif")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.PasifYap, YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(UrunSertifikaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunSertifikaDto>> SertifikaPasifYap(
        int id,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.SertifikaPasifYapAsync(id, sertifikaId, iptalToken));
    }

    /// <summary>Ürün sertifikalarını toplu değiştirir.</summary>
    [HttpPut("{id:int}/sertifikalar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Guncelle)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunSertifikaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunSertifikaDto>>> SertifikalariKaydet(
        int id,
        [FromBody] IReadOnlyList<UrunSertifikaOlusturDto> sertifikalar,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.SertifikalariKaydetAsync(id, sertifikalar, iptalToken));
    }

    // —— Tanımlar (okuma) ——

    /// <summary>Firma ürün gruplarını listeler.</summary>
    [HttpGet("tanimlar/gruplar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<UrunGrubuDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UrunGrubuDto>>> GruplariListele(
        [FromQuery] bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.GruplariListeleAsync(aktifMi, iptalToken));
    }

    [HttpPost("tanimlar/gruplar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(UrunGrubuDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunGrubuDto>> GrupOlustur(
        [FromBody] UrunGrubuOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.GrupOlusturAsync(dto, iptalToken));
    }

    [HttpPut("tanimlar/gruplar/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(UrunGrubuDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UrunGrubuDto>> GrupGuncelle(
        int id,
        [FromBody] UrunGrubuGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.GrupGuncelleAsync(id, dto, iptalToken));
    }

    /// <summary>Firma maden tanımlarını listeler.</summary>
    [HttpGet("tanimlar/madenler")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<MadenDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MadenDto>>> MadenleriListele(
        [FromQuery] bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.MadenleriListeleAsync(aktifMi, iptalToken));
    }

    /// <summary>Firma ayar tanımlarını listeler (opsiyonel maden filtresi).</summary>
    [HttpGet("tanimlar/ayarlar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<AyarDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AyarDto>>> AyarlariListele(
        [FromQuery] int? madenId = null,
        [FromQuery] bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AyarlariListeleAsync(madenId, aktifMi, iptalToken));
    }

    [HttpPost("tanimlar/ayarlar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(AyarDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AyarDto>> AyarOlustur(
        [FromBody] AyarOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AyarOlusturAsync(dto, iptalToken));
    }

    [HttpPut("tanimlar/ayarlar/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(AyarDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AyarDto>> AyarGuncelle(
        int id,
        [FromBody] AyarGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.AyarGuncelleAsync(id, dto, iptalToken));
    }

    /// <summary>Firma birim tanımlarını listeler.</summary>
    [HttpGet("tanimlar/birimler")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<BirimDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BirimDto>>> BirimleriListele(
        [FromQuery] bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.BirimleriListeleAsync(aktifMi, iptalToken));
    }

    /// <summary>Firma marka tanımlarını listeler.</summary>
    [HttpGet("tanimlar/markalar")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<MarkaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MarkaDto>>> MarkalariListele(
        [FromQuery] bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.MarkalariListeleAsync(aktifMi, iptalToken));
    }

    [HttpPost("tanimlar/markalar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(MarkaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MarkaDto>> MarkaOlustur(
        [FromBody] MarkaOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.MarkaOlusturAsync(dto, iptalToken));
    }

    [HttpPut("tanimlar/markalar/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(MarkaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MarkaDto>> MarkaGuncelle(
        int id,
        [FromBody] MarkaGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.MarkaGuncelleAsync(id, dto, iptalToken));
    }

    /// <summary>Firma taş türü tanımlarını listeler.</summary>
    [HttpGet("tanimlar/tas-turleri")]
    [FirmaYetkiGerekli(YetkiKodlari.Urun.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<TasTanimDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TasTanimDto>>> TasTurleriniListele(
        [FromQuery] bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        return Ok(await _servis.TasTurleriniListeleAsync(aktifMi, iptalToken));
    }
}
