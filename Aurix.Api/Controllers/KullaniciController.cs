using Aurix.Api.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/kullanici")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaYoneticisi")]
public class KullaniciController : ControllerBase
{
    private readonly IFirmaKullaniciYonetimServisi _servis;
    private readonly IBildirimService _bildirimService;
    private readonly ISistemLogServisi _logServisi;

    public KullaniciController(
        IFirmaKullaniciYonetimServisi servis,
        IBildirimService bildirimService,
        ISistemLogServisi logServisi)
    {
        _servis = servis;
        _bildirimService = bildirimService;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _servis.ListeleAsync(User, sayfa, sayfaBoyutu));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> Getir(int id)
    {
        var kayit = await _servis.GetirAsync(User, id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost]
    public async Task<ActionResult<FirmaKullaniciDto>> Olustur([FromBody] FirmaKullaniciOlusturDto dto)
    {
        var (kayit, hata) = await _servis.OlusturAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        var firmaId = KimlikYardimcisi.FirmaIdAl(User);
        await _bildirimService.OlusturAsync(new BildirimOlusturDto
        {
            FirmaId = firmaId,
            KullaniciId = null,
            Baslik = "Yeni kullanıcı oluşturuldu",
            Mesaj = $"{kayit!.AdSoyad} ({kayit.Email}) kullanıcısı oluşturuldu.",
            BildirimTuru = BildirimTurleri.Basari
        });
        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "BildirimOlusturma",
            $"Kullanıcıya bildirim gönderildi: Yeni kullanıcı oluşturuldu ({kayit.Email})",
            firmaId);

        return Ok(kayit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> Guncelle(int id, [FromBody] FirmaKullaniciGuncelleDto dto)
    {
        var (kayit, hata) = await _servis.GuncelleAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        if (kayit is not null)
        {
            var firmaId = KimlikYardimcisi.FirmaIdAl(User);
            await _bildirimService.OlusturAsync(new BildirimOlusturDto
            {
                FirmaId = firmaId,
                KullaniciId = null,
                Baslik = "Yetki değiştirildi",
                Mesaj = $"{kayit.AdSoyad} kullanıcısının rol/şube yetkileri güncellendi.",
                BildirimTuru = BildirimTurleri.Uyari
            });
            await _logServisi.EkleAsync(
                KimlikYardimcisi.KullaniciIdAl(User),
                "BildirimOlusturma",
                $"Kullanıcıya bildirim gönderildi: Yetki değiştirildi ({kayit.Email})",
                firmaId);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPut("{id:int}/sifre")]
    public async Task<ActionResult<FirmaKullaniciDto>> SifreDegistir(int id, [FromBody] FirmaKullaniciSifreDto dto)
    {
        var (kayit, hata) = await _servis.SifreDegistirAsync(User, id, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<FirmaKullaniciDto>> PasifYap(int id)
    {
        var (kayit, hata) = await _servis.PasifYapAsync(User, id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        return kayit is null ? NotFound() : Ok(kayit);
    }
}
