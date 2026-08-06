using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.SubeContext;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Aurix.Infrastructure.SubeContext;

/// <summary>
/// X-Sube-Id doğrulama. FirmaId TenantContext'ten alınır (JWT tenant değildir).
/// JWT yalnızca KullaniciId + yetkili SubeId claim'leri için kullanılır.
/// </summary>
public sealed class SubeContextDogrulayici : ISubeContextDogrulayici
{
    private readonly AurixMerkezDbContext _db;
    private readonly ITenantContextAccessor _tenantAccessor;

    public SubeContextDogrulayici(
        AurixMerkezDbContext db,
        ITenantContextAccessor tenantAccessor)
    {
        _db = db;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<SubeContextDogrulamaSonucu?> DogrulaHeaderAsync(
        ClaimsPrincipal kullanici,
        string? headerDegeri,
        CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(headerDegeri))
        {
            return null;
        }

        if (!SubeContextKurucu.HeaderGuidParseEt(headerDegeri, out var subeGuid))
        {
            return SubeContextDogrulamaSonucu.Hata(
                HataKodlari.SubeRequired,
                "X-Sube-Id geçerli bir Guid olmalıdır.",
                StatusCodes.Status400BadRequest);
        }

        var tenant = _tenantAccessor.Current;
        if (tenant is null)
        {
            return SubeContextDogrulamaSonucu.Hata(
                HataKodlari.TenantNotFound,
                "Tenant bağlamı yok. İstek subdomain veya X-AltAlanAdi ile firmaya çözümlenemedi.",
                StatusCodes.Status401Unauthorized);
        }

        var jwtFirmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        if (jwtFirmaId.HasValue && jwtFirmaId.Value != tenant.FirmaId)
        {
            return SubeContextDogrulamaSonucu.Hata(
                HataKodlari.TenantUyusmazlik,
                "Oturum firması ile istek tenant'ı uyuşmuyor.",
                StatusCodes.Status401Unauthorized);
        }

        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici);
        if (kullaniciId is null or <= 0)
        {
            return SubeContextDogrulamaSonucu.Hata(
                HataKodlari.Unauthorized,
                "Firma oturumu gerekli.",
                StatusCodes.Status401Unauthorized);
        }

        var yetkili = KimlikYardimcisi.SubeIdleriAl(kullanici);
        var kayit = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.Guid == subeGuid)
            .Select(s => new SubeKayitOzeti
            {
                Id = s.Id,
                Guid = s.Guid,
                FirmaId = s.FirmaId,
                AktifMi = s.AktifMi
            })
            .FirstOrDefaultAsync(iptal);

        return SubeContextKurucu.Kur(
            tenant.FirmaId,
            kullaniciId.Value,
            yetkili,
            subeGuid,
            kayit);
    }
}
