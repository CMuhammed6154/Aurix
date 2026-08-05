using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/bildirimler")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme + ",FirmaBearer")]
public class BildirimController : ControllerBase
{
    private readonly IBildirimService _bildirimService;
    private readonly ISistemLogServisi _logServisi;

    public BildirimController(IBildirimService bildirimService, ISistemLogServisi logServisi)
    {
        _bildirimService = bildirimService;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult<BildirimListeDto>> Listele()
    {
        var (firmaId, kullaniciId) = KimlikCozumle();
        var liste = await _bildirimService.ListeleAsync(firmaId, kullaniciId);
        return Ok(liste);
    }

    /// <summary>Admin: gönderilen tüm duyuruları listeler.</summary>
    [HttpGet("yonetim")]
    [Authorize(Policy = "SistemYoneticisi")]
    public async Task<ActionResult<BildirimListeDto>> YonetimListele()
    {
        var liste = await _bildirimService.YonetimListeleAsync();
        return Ok(liste);
    }

    [HttpPut("{id:guid}/okundu")]
    public async Task<ActionResult<BildirimDto>> OkunduYap(Guid id)
    {
        var (firmaId, kullaniciId) = KimlikCozumle();
        var (bildirim, hata) = await _bildirimService.OkunduYapAsync(id, firmaId, kullaniciId);
        if (hata is not null)
        {
            return NotFound(new { mesaj = hata });
        }

        return Ok(bildirim);
    }

    [HttpPut("tumu-okundu")]
    public async Task<ActionResult<object>> TumuOkundu()
    {
        var (firmaId, kullaniciId) = KimlikCozumle();
        var adet = await _bildirimService.TumuOkunduYapAsync(firmaId, kullaniciId);
        if (adet > 0)
        {
            await _logServisi.EkleAsync(
                kullaniciId,
                "BildirimOkuma",
                $"{adet} bildirim okundu yapıldı.",
                firmaId);
        }

        return Ok(new { adet });
    }

    [HttpPost]
    public async Task<ActionResult<BildirimOlusturSonucDto>> Olustur([FromBody] BildirimOlusturDto dto)
    {
        var (firmaId, kullaniciId) = KimlikCozumle();
        var adminKaynakliMi = false;

        // Firma: yalnızca kendi tenant'ı + Ayarlar.Guncelle / yönetici
        if (firmaId.HasValue)
        {
            var yoneticiMi = YetkiSeviyeleri.FirmaYoneticisiMi(User);
            var ayarYetkisi = KimlikYardimcisi.YetkiVarMi(User, YetkiKodlari.Ayarlar.Guncelle);

            if (!yoneticiMi && !ayarYetkisi)
            {
                YetkiYanitYardimcisi.YetkiReddiLogla(
                    HttpContext,
                    "Kullanıcı yetkisiz bildirim oluşturma denemesi yaptı.");
                return YetkiYanitYardimcisi.ForbidSonucu(httpContext: HttpContext);
            }

            dto.FirmaId = firmaId;
            dto.KullaniciId = null;
            dto.TumFirmalaraMi = false;
            adminKaynakliMi = false;
        }
        else if (!KimlikYardimcisi.SistemYoneticisiIdAl(User).HasValue)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                HttpContext,
                "Geçersiz kimlik ile bildirim oluşturma denemesi.");
            return YetkiYanitYardimcisi.ForbidSonucu(httpContext: HttpContext);
        }
        else
        {
            adminKaynakliMi = true;
            if (dto.TumFirmalaraMi)
            {
                dto.FirmaId = null;
                dto.KullaniciId = null;
            }
            else if (!dto.FirmaId.HasValue)
            {
                // Sistem yöneticilerine duyuru
                dto.KullaniciId = null;
            }
        }

        var (sonuc, hata) = await _bildirimService.OlusturAsync(dto, adminKaynakliMi, duyuruMu: true);
        if (hata is not null)
        {
            return BadRequest(new { mesaj = hata });
        }

        var logMesaj = sonuc!.Adet > 1
            ? $"Kullanıcıya bildirim gönderildi: {sonuc.Bildirim.Baslik} ({sonuc.Adet} firma)"
            : firmaId.HasValue
                ? $"Firma içi duyuru paylaşıldı: {sonuc.Bildirim.Baslik}"
                : $"Kullanıcıya bildirim gönderildi: {sonuc.Bildirim.Baslik}";

        await _logServisi.EkleAsync(
            kullaniciId,
            "BildirimOlusturma",
            logMesaj,
            dto.TumFirmalaraMi ? null : (dto.FirmaId ?? firmaId));

        return Ok(sonuc);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> PasifYap(Guid id)
    {
        var (firmaId, kullaniciId) = KimlikCozumle();
        var (basarili, hata) = await _bildirimService.PasifYapAsync(id, firmaId, kullaniciId);
        if (!basarili)
        {
            return NotFound(new { mesaj = hata ?? "Bildirim bulunamadı." });
        }

        await _logServisi.EkleAsync(
            kullaniciId,
            "BildirimSilme",
            "Bildirim pasif yapıldı.",
            firmaId);

        return NoContent();
    }

    private (int? FirmaId, int? KullaniciId) KimlikCozumle()
    {
        var firmaId = KimlikYardimcisi.FirmaIdAl(User);
        if (firmaId.HasValue)
        {
            return (firmaId, KimlikYardimcisi.KullaniciIdAl(User));
        }

        return (null, KimlikYardimcisi.SistemYoneticisiIdAl(User));
    }
}
