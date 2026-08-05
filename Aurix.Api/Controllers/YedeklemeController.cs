using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Admin — merkezi / firma yedekleme</summary>
[ApiController]
[Route("api/yedekleme")]
[Authorize(Policy = "SistemYoneticisi")]
public class YedeklemeController : ControllerBase
{
    private readonly IYedeklemeService _yedeklemeService;
    private readonly IYedeklemeAyarService _ayarService;
    private readonly ISistemLogServisi _logServisi;

    public YedeklemeController(
        IYedeklemeService yedeklemeService,
        IYedeklemeAyarService ayarService,
        ISistemLogServisi logServisi)
    {
        _yedeklemeService = yedeklemeService;
        _ayarService = ayarService;
        _logServisi = logServisi;
    }

    [HttpPost("yedek-al")]
    public async Task<ActionResult<YedekKayitDto>> YedekAl([FromBody] YedekAlDto dto)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var (kayit, hata) = await _yedeklemeService.YedekAlAsync(
            dto ?? new YedekAlDto(),
            KimlikYardimcisi.SistemYoneticisiIdAl(User));

        if (kayit is null)
        {
            return BadRequest(new { mesaj = hata ?? "Yedek alınamadı." });
        }

        var hedef = kayit.FirmaId.HasValue
            ? $"Firma yedeği oluşturuldu. FirmaId={kayit.FirmaId}"
            : "Merkez veritabanı yedeği oluşturuldu.";

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeAl",
            $"{hedef} YedekId={kayit.Id}, Durum={kayit.Durum}",
            kayit.FirmaId,
            basariliMi: kayit.Durum == "Tamamlandi");

        if (hata is not null)
        {
            return BadRequest(new { mesaj = hata, kayit });
        }

        return Ok(kayit);
    }

    [HttpGet("liste")]
    public async Task<ActionResult> Listele(
        [FromQuery] int? firmaId,
        [FromQuery] string? durum,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        return Ok(await _yedeklemeService.ListeleSayfaliAsync(new YedekFiltreDto
        {
            FirmaId = firmaId,
            Durum = durum,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        }));
    }

    [HttpGet("{id:guid}/indir")]
    public async Task<IActionResult> Indir(Guid id)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var (stream, dosyaAdi, contentType, hata) = await _yedeklemeService.IndirAsync(id);
        if (stream is null)
        {
            return NotFound(new { mesaj = hata ?? "Yedek bulunamadı." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeIndir",
            $"Yedek indirildi. YedekId={id}");

        return File(stream, contentType ?? "application/octet-stream", dosyaAdi);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Sil(Guid id)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var (basarili, hata) = await _yedeklemeService.SilAsync(id);
        if (!basarili)
        {
            return NotFound(new { mesaj = hata ?? "Yedek silinemedi." });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeSil",
            $"Yedek silindi. YedekId={id}");

        return NoContent();
    }

    /// <summary>pg_restore hazırlık kontrolü (yıkıcı geri yükleme çalıştırmaz)</summary>
    [HttpGet("{id:guid}/geri-yukleme-hazirlik")]
    public async Task<ActionResult<YedekGeriYuklemeHazirlikDto>> GeriYuklemeHazirlik(Guid id)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var sonuc = await _yedeklemeService.GeriYuklemeHazirlaAsync(id);
        return sonuc is null
            ? NotFound(new { mesaj = "Yedek kaydı bulunamadı." })
            : Ok(sonuc);
    }

    [HttpGet("ayarlar")]
    public async Task<ActionResult<List<YedeklemeAyarDto>>> AyarListele()
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue) return Forbid();
        return Ok(await _ayarService.ListeleAsync());
    }

    [HttpPost("ayarlar")]
    public async Task<ActionResult<YedeklemeAyarDto>> AyarKaydet([FromBody] YedeklemeAyarKaydetDto dto)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue) return Forbid();

        var (kayit, hata) = await _ayarService.KaydetAsync(dto ?? new YedeklemeAyarKaydetDto());
        if (hata is not null) return BadRequest(new { mesaj = hata });

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeAyarKaydet",
            $"Otomatik yedek ayarı oluşturuldu. Id={kayit!.Id}, FirmaId={kayit.FirmaId}");

        return Ok(kayit);
    }

    [HttpPut("ayarlar/{id:guid}")]
    public async Task<ActionResult<YedeklemeAyarDto>> AyarGuncelle(
        Guid id,
        [FromBody] YedeklemeAyarKaydetDto dto)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue) return Forbid();

        var (kayit, hata) = await _ayarService.GuncelleAsync(id, dto ?? new YedeklemeAyarKaydetDto());
        if (hata is not null)
        {
            return kayit is null
                ? NotFound(new { mesaj = hata })
                : BadRequest(new { mesaj = hata });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeAyarGuncelle",
            $"Otomatik yedek ayarı güncellendi. Id={id}");

        return Ok(kayit);
    }

    [HttpDelete("ayarlar/{id:guid}")]
    public async Task<IActionResult> AyarSil(Guid id)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue) return Forbid();

        var (basarili, hata) = await _ayarService.SilAsync(id);
        if (!basarili) return NotFound(new { mesaj = hata ?? "Ayar silinemedi." });

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "YedeklemeAyarSil",
            $"Otomatik yedek ayarı silindi. Id={id}");

        return NoContent();
    }
}
