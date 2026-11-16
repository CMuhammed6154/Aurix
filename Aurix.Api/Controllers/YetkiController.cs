using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/yetki")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class YetkiController : ControllerBase
{
    private readonly IFirmaYetkiYonetimServisi _servis;

    public YetkiController(IFirmaYetkiYonetimServisi servis)
    {
        _servis = servis;
    }

    /// <summary>
    /// Oturum açmış kullanıcının anlık (DB'den hesaplanan) gerçek yetki kodları.
    /// Frontend bunu çağırarak yeniden giriş yapmadan güncel yetki durumuna geçebilir.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<string>>> Listele()
    {
        return Ok(await _servis.ListeleAsync(User));
    }
}

[ApiController]
[Route("api/firma-oturum")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class FirmaOturumController : ControllerBase
{
    private readonly IFirmaOturumSubeServisi _subeServisi;
    private readonly ISistemLogServisi _logServisi;
    private readonly ISubeContextAccessor _subeContext;

    public FirmaOturumController(
        IFirmaOturumSubeServisi subeServisi,
        ISistemLogServisi logServisi,
        ISubeContextAccessor subeContext)
    {
        _subeServisi = subeServisi;
        _logServisi = logServisi;
        _subeContext = subeContext;
    }

    /// <summary>
    /// Aktif şube bağlamını döner (Sprint 0 altyapı doğrulama).
    /// X-Sube-Id zorunlu. ERP ekranı değildir.
    /// </summary>
    [HttpGet("sube-baglam")]
    [SubeContextGerekli]
    public ActionResult<object> SubeBaglam()
    {
        var ctx = _subeContext.Gerekli();
        return Ok(new
        {
            firmaId = ctx.FirmaId,
            kullaniciId = ctx.KullaniciId,
            subeId = ctx.SubeId,
            subeGuid = ctx.SubeGuid
        });
    }

    /// <summary>Aktif şubeler (kullanıcı atama / seçim listeleri).</summary>
    [HttpGet("subeler")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule)]
    public async Task<ActionResult<List<FirmaOturumSubeDto>>> SubeleriListele()
    {
        return Ok(await _subeServisi.AktifSubeleriListeleAsync(User));
    }

    /// <summary>Tüm şubeler (görüntüleme / düzenleme). Yeni şube oluşturulamaz.</summary>
    [HttpGet("subeler/tum")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule)]
    public async Task<ActionResult<List<FirmaOturumSubeDto>>> TumSubeleriListele()
    {
        return Ok(await _subeServisi.TumSubeleriListeleAsync(User));
    }

    /// <summary>Firma yöneticisi iletişim alanlarını günceller; oluşturma / pasif-aktif yok.</summary>
    [HttpPut("subeler/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    public async Task<ActionResult<FirmaSubeDto>> SubeGuncelle(int id, [FromBody] FirmaSubeFirmaGuncelleDto dto)
    {
        var (sube, hata) = await _subeServisi.GuncelleAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(new { mesaj = hata });
        }

        if (sube is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "FirmaSubeGuncelleme",
            $"SubeId: {id}, Sube: {sube.SubeAdi}",
            sube.FirmaId);

        return Ok(sube);
    }
}
