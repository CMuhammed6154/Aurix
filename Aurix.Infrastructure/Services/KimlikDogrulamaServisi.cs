using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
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

    public KimlikDogrulamaServisi(
        AurixMerkezDbContext db,
        IConfiguration configuration,
        IOptions<GirisGuvenlikAyarlari> guvenlik)
    {
        _db = db;
        _configuration = configuration;
        _guvenlik = guvenlik.Value;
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

        var sureDakika = int.Parse(_configuration["Jwt:TokenSuresiDakika"] ?? "480");
        var sonKullanma = DateTime.UtcNow.AddMinutes(sureDakika);
        var token = TokenUret(yonetici.Id, yonetici.Email, yonetici.AdSoyad, sonKullanma);

        return AdminGirisSonucDto.Ok(new GirisYanitDto
        {
            Token = token,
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
