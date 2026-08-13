using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Microsoft.IdentityModel.Tokens;

namespace Aurix.Infrastructure.Services;

public interface IFirmaTokenServisi
{
    (string Token, DateTime SonKullanma) TokenUret(
        int kullaniciId,
        int firmaId,
        string firmaAdi,
        string adSoyad,
        string email,
        IEnumerable<string> roller,
        IEnumerable<string> yetkiler,
        IEnumerable<FirmaSubeOzetDto> subeler,
        int yetkiSurumu = 1);
}

public class FirmaTokenServisi : IFirmaTokenServisi
{
    private readonly IConfiguration _configuration;

    public FirmaTokenServisi(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime SonKullanma) TokenUret(
        int kullaniciId,
        int firmaId,
        string firmaAdi,
        string adSoyad,
        string email,
        IEnumerable<string> roller,
        IEnumerable<string> yetkiler,
        IEnumerable<FirmaSubeOzetDto> subeler,
        int yetkiSurumu = 1)
    {
        var sureDakika = int.Parse(
            _configuration["Jwt:AccessTokenSuresiDakika"]
            ?? _configuration["Jwt:TokenSuresiDakika"]
            ?? "30");
        var sonKullanma = DateTime.UtcNow.AddMinutes(sureDakika);

        var anahtar = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(GizliAyarOkuyucu.JwtFirmaSecretAl(_configuration)));

        // Yalnızca yetkilendirme için gerekli claim'ler; FirmaAdi / şube adı yanıt gövdesinde.
#pragma warning disable IDE0060 // firmaAdi imza uyumluluğu için tutulur
        _ = firmaAdi;
#pragma warning restore IDE0060
        // FirmaId claim: policy + çapraz tenant uyum. Tenant çözümleme subdomain / X-AltAlanAdi ile.
        var claims = new List<Claim>
        {
            new("KullaniciId", kullaniciId.ToString()),
            new("FirmaId", firmaId.ToString()),
            new("AdSoyad", adSoyad),
            new(ClaimTypes.Name, adSoyad),
            new(ClaimTypes.Email, email),
            new(FirmaJwtGuvenlikKurallari.YetkiSurumuClaim, Math.Max(1, yetkiSurumu).ToString()),
            new(JwtRegisteredClaimNames.Sub, kullaniciId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var rol in roller.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim(ClaimTypes.Role, rol));
            claims.Add(new Claim("Rol", rol));
        }

        foreach (var yetki in yetkiler.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim("Yetki", yetki));
        }

        foreach (var sube in subeler)
        {
            claims.Add(new Claim("SubeId", sube.SubeId.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:ClientAudience"] ?? "Aurix.Client",
            claims: claims,
            expires: sonKullanma,
            signingCredentials: new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), sonKullanma);
    }
}
