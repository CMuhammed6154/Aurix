using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Aurix.Infrastructure.Services;

public class KimlikDogrulamaServisi : IKimlikDogrulamaServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly GirisGuvenlikAyarlari _guvenlik;
    private readonly ISistemYoneticisiRefreshTokenServisi _refreshTokenServisi;

    public KimlikDogrulamaServisi(
        AurixMerkezDbContext db,
        IConfiguration configuration,
        IOptions<GirisGuvenlikAyarlari> guvenlik,
        ISistemYoneticisiRefreshTokenServisi refreshTokenServisi)
    {
        _db = db;
        _configuration = configuration;
        _guvenlik = guvenlik.Value;
        _refreshTokenServisi = refreshTokenServisi;
    }

    public async Task<AdminGirisSonucDto> GirisYapAsync(GirisIstekDto istek)
    {
        var email = istek.Email.Trim();
        var utcSimdi = DateTime.UtcNow;

        var yonetici = await _db.SistemYoneticisi
            .FirstOrDefaultAsync(y => y.Email.ToLower() == email.ToLower());

        if (yonetici is null || !yonetici.AktifMi)
        {
            return AdminGirisSonucDto.KimlikHatali();
        }

        if (GirisKilitYardimcisi.KilitliMi(yonetici.KilitBitisTarihi, utcSimdi))
        {
            var bitis = yonetici.KilitBitisTarihi!.Value;
            return AdminGirisSonucDto.Kilitli(bitis, GirisKilitYardimcisi.KilitMesaji(bitis, utcSimdi));
        }

        if (!SifreYardimcisi.Dogrula(istek.Sifre, yonetici.SifreHash, out var yenidenHashGerekli))
        {
            var (yeniSayac, kilitBitis) = GirisKilitYardimcisi.BasarisizKaydet(
                yonetici.BasarisizGirisSayisi,
                yonetici.KilitBitisTarihi,
                _guvenlik.MaxBasarisizGiris,
                _guvenlik.KilitDakika,
                utcSimdi);

            yonetici.BasarisizGirisSayisi = yeniSayac;
            yonetici.SonBasarisizGirisTarihi = utcSimdi;
            yonetici.KilitBitisTarihi = kilitBitis;
            await _db.SaveChangesAsync();

            if (kilitBitis.HasValue)
            {
                return AdminGirisSonucDto.Kilitli(
                    kilitBitis.Value,
                    GirisKilitYardimcisi.KilitMesaji(kilitBitis.Value, utcSimdi));
            }

            return AdminGirisSonucDto.KimlikHatali();
        }

        if (yenidenHashGerekli)
        {
            yonetici.SifreHash = SifreYardimcisi.Hashle(istek.Sifre);
        }

        yonetici.BasarisizGirisSayisi = 0;
        yonetici.SonBasarisizGirisTarihi = null;
        yonetici.KilitBitisTarihi = null;
        await _db.SaveChangesAsync();

        return await OturumYanitiOlusturAsync(yonetici);
    }

    public async Task<AdminGirisSonucDto> TokenYenileAsync(AdminRefreshIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken))
        {
            return AdminGirisSonucDto.Hata("Refresh token zorunludur.");
        }

        var dogrulama = await _refreshTokenServisi.DogrulaAsync(istek.RefreshToken);

        if (dogrulama.Durum == AdminRefreshTokenDurum.Kullanilmis)
        {
            // Çalınmış / tekrar kullanılan token — adminin tüm refresh oturumları güvenlik nedeniyle iptal edilir.
            if (dogrulama.SistemYoneticisiId > 0)
            {
                await _refreshTokenServisi.TumunuIptalEtAsync(dogrulama.SistemYoneticisiId);
            }

            return AdminGirisSonucDto.Hata(
                "Refresh token geçersiz. Güvenlik nedeniyle oturumlar sonlandırıldı; yeniden giriş yapın.");
        }

        if (dogrulama.Durum is not AdminRefreshTokenDurum.Gecerli)
        {
            return AdminGirisSonucDto.Hata("Refresh token geçersiz veya süresi dolmuş.");
        }

        var yonetici = await _db.SistemYoneticisi.FindAsync(dogrulama.SistemYoneticisiId);
        if (yonetici is null || !yonetici.AktifMi)
        {
            return AdminGirisSonucDto.Hata("Kullanıcı bulunamadı veya pasif.");
        }

        // Rotation: eski token kullanıldı olarak işaretlenir; yeni token çifti üretilir.
        await _refreshTokenServisi.KullanildiIsaretleAsync(dogrulama.Id);
        return await OturumYanitiOlusturAsync(yonetici);
    }

    public Task CikisYapAsync(int sistemYoneticisiId)
    {
        if (sistemYoneticisiId <= 0)
        {
            return Task.CompletedTask;
        }

        return _refreshTokenServisi.TumunuIptalEtAsync(sistemYoneticisiId);
    }

    private async Task<AdminGirisSonucDto> OturumYanitiOlusturAsync(SistemYoneticisi yonetici)
    {
        var sureDakika = int.Parse(_configuration["Jwt:TokenSuresiDakika"] ?? "480");
        var sonKullanma = DateTime.UtcNow.AddMinutes(sureDakika);
        var token = TokenUret(yonetici.Id, yonetici.Email, yonetici.AdSoyad, sonKullanma);
        var refreshToken = await _refreshTokenServisi.OlusturAsync(yonetici.Id);

        return AdminGirisSonucDto.Ok(new GirisYanitDto
        {
            Token = token,
            RefreshToken = refreshToken,
            SonKullanma = sonKullanma,
            SistemYoneticisiId = yonetici.Id,
            Email = yonetici.Email,
            AdSoyad = yonetici.AdSoyad
        });
    }

    private string TokenUret(int sistemYoneticisiId, string email, string adSoyad, DateTime sonKullanma)
    {
        var anahtar = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(GizliAyarOkuyucu.JwtAdminSecretAl(_configuration)));

        var kimlikBilgileri = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("SistemYoneticisiId", sistemYoneticisiId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim("Email", email),
            new Claim("AdSoyad", adSoyad),
            new Claim(JwtRegisteredClaimNames.Sub, sistemYoneticisiId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: sonKullanma,
            signingCredentials: kimlikBilgileri);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
