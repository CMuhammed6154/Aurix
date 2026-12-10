using Aurix.Application.DTOs;
using Aurix.Application.Options;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IFirmaKimlikDogrulamaServisi _kimlikServisi;
    private readonly IFirmaKullaniciYonetimServisi _kullaniciServisi;

    public AuthController(
        IFirmaKimlikDogrulamaServisi kimlikServisi,
        IFirmaKullaniciYonetimServisi kullaniciServisi)
    {
        _kimlikServisi = kimlikServisi;
        _kullaniciServisi = kullaniciServisi;
    }

    public sealed class KendiSifreDegistirIstek
    {
        public string MevcutSifre { get; set; } = string.Empty;
        public string YeniSifre { get; set; } = string.Empty;
    }

    /// <summary>Oturum açmış kullanıcının kendi parolasını değiştirmesi.</summary>
    [Authorize(AuthenticationSchemes = "FirmaBearer")]
    [HttpPut("sifre")]
    public async Task<ActionResult> KendiSifreniDegistir([FromBody] KendiSifreDegistirIstek istek)
    {
        var hata = await _kullaniciServisi.KendiSifresiniDegistirAsync(User, istek.MevcutSifre, istek.YeniSifre);
        return hata is null ? Ok(new { Mesaj = "Parola değiştirildi." }) : BadRequest(new { Mesaj = hata });
    }

    public sealed class SifremiUnuttumIstek
    {
        public string AltAlanAdi { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public sealed class SifreSifirlaIstek
    {
        public string AltAlanAdi { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string YeniSifre { get; set; } = string.Empty;
    }

    /// <summary>Şifre sıfırlama bağlantısı e-posta ile gönderilir; kullanıcı var mı bilgisi sızdırılmaz.</summary>
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("sifremi-unuttum")]
    public async Task<ActionResult> SifremiUnuttum(
        [FromBody] SifremiUnuttumIstek istek,
        [FromServices] IFirmaSifreSifirlamaServisi sifirlama,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(istek.Email) || string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return BadRequest("E-posta ve alt alan adı zorunludur.");
        }

        await sifirlama.TalepEtAsync(istek.AltAlanAdi, istek.Email, ct);
        return Ok(new { Mesaj = "Bu e-posta ile kayıtlı bir hesap varsa şifre sıfırlama bağlantısı gönderildi." });
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("sifre-sifirla")]
    public async Task<ActionResult> SifreSifirla(
        [FromBody] SifreSifirlaIstek istek,
        [FromServices] IFirmaSifreSifirlamaServisi sifirlama,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(istek.AltAlanAdi) || string.IsNullOrWhiteSpace(istek.Token))
        {
            return BadRequest(new { Mesaj = "Sıfırlama bağlantısı geçersiz." });
        }

        var hata = await sifirlama.SifirlaAsync(istek.AltAlanAdi, istek.Token, istek.YeniSifre, ct);
        return hata is null ? Ok(new { Mesaj = "Şifreniz güncellendi." }) : BadRequest(new { Mesaj = hata });
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("login")]
    public async Task<ActionResult<AuthYanitDto>> Login([FromBody] AuthLoginIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Email) ||
            string.IsNullOrWhiteSpace(istek.Sifre) ||
            string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return BadRequest("Email, Sifre ve AltAlanAdi zorunludur.");
        }

        var sonuc = await _kimlikServisi.GirisYapAsync(new FirmaGirisIstekDto
        {
            Email = istek.Email,
            Sifre = istek.Sifre,
            AltAlanAdi = istek.AltAlanAdi
        });

        return GirisSonucunuDon(sonuc);
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthYanitDto>> Refresh([FromBody] AuthRefreshIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken) ||
            string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return BadRequest("RefreshToken ve AltAlanAdi zorunludur.");
        }

        var sonuc = await _kimlikServisi.TokenYenileAsync(istek);
        return GirisSonucunuDon(sonuc);
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<ActionResult> Logout([FromBody] AuthLogoutIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken) ||
            string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return BadRequest("RefreshToken ve AltAlanAdi zorunludur.");
        }

        var (basarili, hata) = await _kimlikServisi.CikisYapAsync(istek);
        if (!basarili)
        {
            return BadRequest(hata);
        }

        return Ok(new { Mesaj = "Oturum sonlandırıldı." });
    }

    private ActionResult<AuthYanitDto> GirisSonucunuDon(FirmaGirisSonucDto sonuc)
    {
        if (!sonuc.Basarili || sonuc.Yanit is null)
        {
            var mesaj = sonuc.HataMesaji ?? "İşlem başarısız.";
            if (sonuc.HataKodu == FirmaGirisHataKodlari.FirmaPasif ||
                sonuc.HataKodu == FirmaGirisHataKodlari.LisansGecersiz)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { Mesaj = mesaj });
            }

            if (sonuc.HataKodu == FirmaGirisHataKodlari.HesapKilitli)
            {
                return StatusCode(StatusCodes.Status423Locked, new { Mesaj = mesaj });
            }

            return Unauthorized(new { Mesaj = mesaj });
        }

        var y = sonuc.Yanit;
        return Ok(new AuthYanitDto
        {
            AccessToken = y.AccessToken,
            RefreshToken = y.RefreshToken,
            Token = y.Token,
            SonKullanma = y.SonKullanma,
            KullaniciId = y.KullaniciId,
            FirmaId = y.FirmaId,
            FirmaAdi = y.FirmaAdi,
            KullaniciAdi = y.KullaniciAdi,
            AdSoyad = y.AdSoyad,
            Email = y.Email,
            Roller = y.Roller,
            Yetkiler = y.Yetkiler,
            Subeler = y.Subeler
        });
    }
}
