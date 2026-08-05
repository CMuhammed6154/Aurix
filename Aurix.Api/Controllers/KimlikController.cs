using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    [HttpPost("giris")]
    public async Task<ActionResult<GirisYanitDto>> Giris([FromBody] GirisIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Email) || string.IsNullOrWhiteSpace(istek.Sifre))
        {
            return BadRequest("Email ve Sifre zorunludur.");
        }

        var yanit = await _kimlikDogrulamaServisi.GirisYapAsync(istek);
        if (yanit is null)
        {
            await _logServisi.EkleAsync(new SistemLogEkleDto
            {
                Islem = "AdminGiris",
                Modul = "Kimlik",
                Aciklama = $"Başarısız giriş denemesi. Email: {istek.Email.Trim()}",
                BasariliMi = false,
                KullaniciAdi = istek.Email.Trim()
            });
            return Unauthorized(new { Mesaj = "E-posta veya şifre hatalı." });
        }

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

    [HttpPost("cikis")]
    [Authorize(Policy = "SistemYoneticisi")]
    public async Task<ActionResult> Cikis()
    {
        var kullaniciId = KimlikYardimcisi.SistemYoneticisiIdAl(User);
        var adSoyad = KimlikYardimcisi.AdSoyadAl(User) ?? string.Empty;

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
