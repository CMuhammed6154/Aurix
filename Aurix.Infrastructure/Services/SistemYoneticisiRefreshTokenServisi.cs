using System.Security.Cryptography;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public enum AdminRefreshTokenDurum
{
    Bulunamadi = 0,
    Gecerli = 1,
    SuresiDolmus = 2,
    Kullanilmis = 3,
    IptalEdilmis = 4
}

public sealed record AdminRefreshTokenDogrulamaSonucu(
    int Id,
    int SistemYoneticisiId,
    AdminRefreshTokenDurum Durum);

public interface ISistemYoneticisiRefreshTokenServisi
{
    /// <summary>Düz token üretir, DB'ye yalnızca hash yazar; düz token'ı döner.</summary>
    Task<string> OlusturAsync(int sistemYoneticisiId, CancellationToken ct = default);
    Task<AdminRefreshTokenDogrulamaSonucu> DogrulaAsync(string duzToken, CancellationToken ct = default);
    /// <summary>Rotation: token'ı kullanıldı+iptal olarak işaretler.</summary>
    Task KullanildiIsaretleAsync(int kayitId, CancellationToken ct = default);
    /// <summary>Logout veya reuse-detection — bir adminin TÜM refresh token'larını iptal eder.</summary>
    Task TumunuIptalEtAsync(int sistemYoneticisiId, CancellationToken ct = default);
}

/// <summary>
/// Admin (SistemYoneticisi) refresh token saklama — Firma'daki IFirmaRefreshTokenServisi ile aynı
/// güvenlik standardı: düz metin yok (SHA-256 TokenHash), rotation + reuse detection (C-19).
/// Merkez DB EF Core ile yönetildiği için burada Dapper/Npgsql değil AurixMerkezDbContext kullanılır.
/// </summary>
public sealed class SistemYoneticisiRefreshTokenServisi : ISistemYoneticisiRefreshTokenServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IConfiguration _configuration;

    public SistemYoneticisiRefreshTokenServisi(AurixMerkezDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<string> OlusturAsync(int sistemYoneticisiId, CancellationToken ct = default)
    {
        var gun = int.Parse(_configuration["Jwt:AdminRefreshTokenSuresiGun"] ?? "14");
        var duzToken = GuvenliTokenUret();

        _db.SistemYoneticisiRefreshToken.Add(new SistemYoneticisiRefreshToken
        {
            SistemYoneticisiId = sistemYoneticisiId,
            TokenHash = RefreshTokenHashYardimcisi.Hashle(duzToken),
            OlusturmaTarihi = DateTime.UtcNow,
            BitisTarihi = DateTime.UtcNow.AddDays(gun),
            KullanildiMi = false,
            IptalEdildiMi = false
        });
        await _db.SaveChangesAsync(ct);

        return duzToken;
    }

    public async Task<AdminRefreshTokenDogrulamaSonucu> DogrulaAsync(string duzToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(duzToken))
        {
            return new AdminRefreshTokenDogrulamaSonucu(0, 0, AdminRefreshTokenDurum.Bulunamadi);
        }

        var tokenHash = RefreshTokenHashYardimcisi.Hashle(duzToken);
        var kayit = await _db.SistemYoneticisiRefreshToken
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

        if (kayit is null)
        {
            return new AdminRefreshTokenDogrulamaSonucu(0, 0, AdminRefreshTokenDurum.Bulunamadi);
        }

        // Sıra önemli: rotation KullanildiMi+IptalEdildiMi'yi BİRLİKTE true yapar (aşağıda), bu yüzden
        // "tekrar kullanım" (reuse) önce kontrol edilir — yoksa her rotated token sessizce IptalEdilmis'e
        // düşer ve tüm-aile iptali (reuse detection) hiç tetiklenmez.
        if (kayit.KullanildiMi)
        {
            return new AdminRefreshTokenDogrulamaSonucu(kayit.Id, kayit.SistemYoneticisiId, AdminRefreshTokenDurum.Kullanilmis);
        }

        if (kayit.IptalEdildiMi)
        {
            return new AdminRefreshTokenDogrulamaSonucu(kayit.Id, kayit.SistemYoneticisiId, AdminRefreshTokenDurum.IptalEdilmis);
        }

        if (kayit.BitisTarihi <= DateTime.UtcNow)
        {
            return new AdminRefreshTokenDogrulamaSonucu(kayit.Id, kayit.SistemYoneticisiId, AdminRefreshTokenDurum.SuresiDolmus);
        }

        return new AdminRefreshTokenDogrulamaSonucu(kayit.Id, kayit.SistemYoneticisiId, AdminRefreshTokenDurum.Gecerli);
    }

    public async Task KullanildiIsaretleAsync(int kayitId, CancellationToken ct = default)
    {
        var kayit = await _db.SistemYoneticisiRefreshToken.FirstOrDefaultAsync(t => t.Id == kayitId, ct);
        if (kayit is null)
        {
            return;
        }

        kayit.KullanildiMi = true;
        kayit.IptalEdildiMi = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task TumunuIptalEtAsync(int sistemYoneticisiId, CancellationToken ct = default)
    {
        var kayitlar = await _db.SistemYoneticisiRefreshToken
            .Where(t => t.SistemYoneticisiId == sistemYoneticisiId && !t.IptalEdildiMi)
            .ToListAsync(ct);

        if (kayitlar.Count == 0)
        {
            return;
        }

        foreach (var kayit in kayitlar)
        {
            kayit.IptalEdildiMi = true;
        }

        await _db.SaveChangesAsync(ct);
    }

    private static string GuvenliTokenUret()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
