using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Çek / Senet takibi (vade, tahsil/ödeme). Yetki: Kasa.</summary>
[ApiController]
[Route("api/cek-senet")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class CekSenetController : ControllerBase
{
    private readonly ICekSenetYonetimServisi _servis;

    public CekSenetController(ICekSenetYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<CekSenetDto>>> Listele(
        [FromQuery] string? durum = null,
        [FromQuery] string? yon = null,
        [FromQuery] string? arama = null,
        [FromQuery] DateTime? vadeBitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(durum, yon, arama, vadeBitis, sayfa, sayfaBoyutu, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<CekSenetDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<CekSenetDto>> Olustur([FromBody] CekSenetOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    /// <summary>Toplam tutarı aylık vadelere bölerek taksit planı (çoklu çek/senet) oluşturur.</summary>
    [HttpPost("taksit-plani")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<IReadOnlyList<CekSenetDto>>> TaksitPlani(
        [FromBody] CekSenetTaksitPlaniDto dto, CancellationToken ct = default) =>
        Ok(await _servis.TaksitPlaniOlusturAsync(dto, ct));

    [HttpPost("{id:int}/durum")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<CekSenetDto>> Durum(int id, [FromBody] CekSenetDurumDto dto, CancellationToken ct = default) =>
        Ok(await _servis.DurumDegistirAsync(id, dto, ct));
}

/// <summary>Gider pusulası (mükellef olmayandan mal/hizmet alımı). Yetki: Kasa.</summary>
[ApiController]
[Route("api/gider-pusulasi")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class GiderPusulasiController : ControllerBase
{
    private readonly IGiderPusulasiYonetimServisi _servis;

    public GiderPusulasiController(IGiderPusulasiYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<GiderPusulasiDto>>> Listele(
        [FromQuery] string? durum = null,
        [FromQuery] string? arama = null,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(durum, arama, baslangic, bitis, sayfa, sayfaBoyutu, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<GiderPusulasiDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<GiderPusulasiDto>> Olustur([FromBody] GiderPusulasiOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/iptal")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<GiderPusulasiDto>> Iptal(int id, CancellationToken ct = default) =>
        Ok(await _servis.IptalEtAsync(id, ct));
}

/// <summary>Sipariş (kapora) ve emanet takibi. Yetki: Kasa.</summary>
[ApiController]
[Route("api/siparis-emanet")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class SiparisEmanetController : ControllerBase
{
    private readonly ISiparisEmanetYonetimServisi _servis;

    public SiparisEmanetController(ISiparisEmanetYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<SiparisEmanetDto>>> Listele(
        [FromQuery] string? tur = null,
        [FromQuery] string? durum = null,
        [FromQuery] string? arama = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(tur, durum, arama, sayfa, sayfaBoyutu, ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Goruntule)]
    public async Task<ActionResult<SiparisEmanetDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<SiparisEmanetDto>> Olustur([FromBody] SiparisEmanetOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPost("{id:int}/durum")]
    [FirmaYetkiGerekli(YetkiKodlari.Kasa.Hareket, YetkiKodlari.Kasa.Ekle)]
    public async Task<ActionResult<SiparisEmanetDto>> Durum(int id, [FromBody] SiparisEmanetDurumDto dto, CancellationToken ct = default) =>
        Ok(await _servis.DurumDegistirAsync(id, dto, ct));
}

/// <summary>Fiziksel stok sayımı ve fark raporu. Yetki: Stok.</summary>
[ApiController]
[Route("api/stok-sayim")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class StokSayimController : ControllerBase
{
    private readonly IStokSayimYonetimServisi _servis;

    public StokSayimController(IStokSayimYonetimServisi servis) => _servis = servis;

    public sealed class DurumIstek
    {
        public string Durum { get; set; } = string.Empty;
    }

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<StokSayimListeDto>>> Listele(CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(ct));

    [HttpGet("{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Goruntule)]
    public async Task<ActionResult<StokSayimDetayDto>> Getir(int id, CancellationToken ct = default)
    {
        var k = await _servis.GetirAsync(id, ct);
        return k is null ? NotFound() : Ok(k);
    }

    [HttpPost]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<StokSayimDetayDto>> Olustur([FromBody] StokSayimOlusturDto dto, CancellationToken ct = default) =>
        Ok(await _servis.OlusturAsync(dto, ct));

    [HttpPut("{id:int}/kalemler")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<StokSayimDetayDto>> KalemleriKaydet(
        int id, [FromBody] StokSayimKalemGuncelleDto dto, CancellationToken ct = default) =>
        Ok(await _servis.KalemleriKaydetAsync(id, dto, ct));

    [HttpPost("{id:int}/durum")]
    [FirmaYetkiGerekli(YetkiKodlari.Stok.Hareket, YetkiKodlari.Stok.Ekle)]
    public async Task<ActionResult<StokSayimDetayDto>> Durum(int id, [FromBody] DurumIstek istek, CancellationToken ct = default) =>
        Ok(await _servis.DurumDegistirAsync(id, istek.Durum, ct));
}
