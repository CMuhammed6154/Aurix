using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Aurix.Api.Services;

public class KimlikDogrulamaServisi : IKimlikDogrulamaServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IConfiguration _configuration;

    public KimlikDogrulamaServisi(AurixMerkezDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<GirisYanitDto?> GirisYapAsync(GirisIstekDto istek)
    {
        var email = istek.Email.Trim();
        var yonetici = await _db.SistemYoneticisi
            .AsNoTracking()
            .FirstOrDefaultAsync(y => y.Email.ToLower() == email.ToLower());

        if (yonetici is null || !yonetici.AktifMi)
        {
            return null;
        }

        if (!SifreYardimcisi.Dogrula(istek.Sifre, yonetici.SifreHash, out var yenidenHashGerekli))
        {
            return null;
        }

        if (yenidenHashGerekli)
        {
            var yeniHash = SifreYardimcisi.Hashle(istek.Sifre);
            await _db.SistemYoneticisi
                .Where(y => y.Id == yonetici.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.SifreHash, yeniHash));
        }

        var sureDakika = int.Parse(_configuration["Jwt:TokenSuresiDakika"] ?? "480");
        var sonKullanma = DateTime.UtcNow.AddMinutes(sureDakika);
        var token = TokenUret(yonetici.Id, yonetici.Email, yonetici.AdSoyad, sonKullanma);

        return new GirisYanitDto
        {
            Token = token,
            SonKullanma = sonKullanma,
            SistemYoneticisiId = yonetici.Id,
            Email = yonetici.Email,
            AdSoyad = yonetici.AdSoyad
        };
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
