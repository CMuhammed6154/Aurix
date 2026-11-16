using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Aurix.Application.Options;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/kimlik")]
public class KimlikController : ControllerBase
{
    private readonly IKimlikDogrulamaServisi _kimlikDogrulamaServisi;
    private readonly ISistemLogServisi _logServisi;

    public KimlikController(IKimlikDogrulamaServisi kimlikDogrulamaServisi, ISistemLogServisi logServisi)
    {
        _kimlikDogrulamaServisi = kimlikDogrulamaServisi;
        _logServisi = logServisi;
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("giris")]
    public async Task<ActionResult<GirisYanitDto>> Giris([FromBody] GirisIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Email) || string.IsNullOrWhiteSpace(istek.Sifre))
        {
            return BadRequest("Email ve Sifre zorunludur.");
        }

        var sonuc = await _kimlikDogrulamaServisi.GirisYapAsync(istek);
        if (!sonuc.Basarili || sonuc.Yanit is null)
        {
            await _logServisi.EkleAsync(new SistemLogEkleDto
            {
                Islem = "AdminGiris",
                Modul = "Kimlik",
                Aciklama = sonuc.HesapKilitliMi
                    ? $"Kilitli hesap giriş denemesi. Email: {istek.Email.Trim()}"
                    : $"Başarısız giriş denemesi. Email: {istek.Email.Trim()}",
                BasariliMi = false,
                KullaniciAdi = istek.Email.Trim()
            });

            if (sonuc.HesapKilitliMi)
            {
                return StatusCode(StatusCodes.Status423Locked, new
                {
                    Mesaj = sonuc.HataMesaji ?? "Hesap geçici olarak kilitlendi.",
                    KilitBitisTarihi = sonuc.KilitBitisTarihi
                });
            }

            return Unauthorized(new { Mesaj = sonuc.HataMesaji ?? "E-posta veya şifre hatalı." });
        }

        var yanit = sonuc.Yanit;
        await _logServisi.EkleAsync(new SistemLogEkleDto
        {
            KullaniciId = yanit.SistemYoneticisiId,
            KullaniciAdi = yanit.AdSoyad,
            Islem = "AdminGiris",
            Modul = "Kimlik",
            Aciklama = $"Email: {yanit.Email}",
            BasariliMi = true
        });

        return Ok(yanit);
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("yenile")]
    public async Task<ActionResult<GirisYanitDto>> Yenile([FromBody] AdminRefreshIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken))
        {
            return BadRequest("RefreshToken zorunludur.");
        }

        var sonuc = await _kimlikDogrulamaServisi.TokenYenileAsync(istek);
        if (!sonuc.Basarili || sonuc.Yanit is null)
        {
            return Unauthorized(new { Mesaj = sonuc.HataMesaji ?? "Oturum yenilenemedi." });
        }

        return Ok(sonuc.Yanit);
    }

    [HttpPost("cikis")]
    [Authorize(Policy = "SistemYoneticisi")]
    public async Task<ActionResult> Cikis()
    {
        var kullaniciId = KimlikYardimcisi.SistemYoneticisiIdAl(User);
        var adSoyad = KimlikYardimcisi.AdSoyadAl(User) ?? string.Empty;

        if (kullaniciId is > 0)
        {
            await _kimlikDogrulamaServisi.CikisYapAsync(kullaniciId.Value);
        }

        await _logServisi.EkleAsync(new SistemLogEkleDto
        {
            KullaniciId = kullaniciId,
            KullaniciAdi = adSoyad,
            Islem = "AdminCikis",
            Modul = "Kimlik",
            Aciklama = "Sistem yöneticisi çıkış yaptı.",
            BasariliMi = true
        });

        return Ok(new { Mesaj = "Çıkış kaydedildi." });
    }
}
