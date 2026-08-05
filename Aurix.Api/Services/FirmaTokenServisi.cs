using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Aurix.Api.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace Aurix.Api.Services;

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
        IEnumerable<FirmaSubeOzetDto> subeler);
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
        IEnumerable<FirmaSubeOzetDto> subeler)
    {
        var sureDakika = int.Parse(
            _configuration["Jwt:AccessTokenSuresiDakika"]
            ?? _configuration["Jwt:TokenSuresiDakika"]
            ?? "30");
        var sonKullanma = DateTime.UtcNow.AddMinutes(sureDakika);

        var anahtar = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("Jwt:SecretKey bulunamadı.")));

        var claims = new List<Claim>
        {
            new("KullaniciId", kullaniciId.ToString()),
            new("FirmaId", firmaId.ToString()),
            new("FirmaAdi", firmaAdi),
            new("AdSoyad", adSoyad),
            new("KullaniciAdi", adSoyad),
            new(ClaimTypes.Name, adSoyad),
            new(ClaimTypes.Email, email),
            new("Email", email),
            new(JwtRegisteredClaimNames.Sub, kullaniciId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var rol in roller)
        {
            claims.Add(new Claim(ClaimTypes.Role, rol));
            claims.Add(new Claim("Rol", rol));
            claims.Add(new Claim("Roller", rol));
        }

        foreach (var yetki in yetkiler)
        {
            claims.Add(new Claim("Yetki", yetki));
            claims.Add(new Claim("Yetkiler", yetki));
        }

        foreach (var sube in subeler)
        {
            claims.Add(new Claim("SubeId", sube.SubeId.ToString()));
            claims.Add(new Claim("Sube", $"{sube.SubeId}:{sube.SubeAdi}"));
            claims.Add(new Claim("Subeler", $"{sube.SubeId}:{sube.SubeAdi}"));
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
