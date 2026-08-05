using Aurix.Api.Data;
using Aurix.Api.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Aurix.Api.SubeContext;

public interface ISubeContextDogrulayici
{
    /// <summary>
    /// Header yoksa null döner (opsiyonel bağlam).
    /// Header varsa doğrular; hata durumunda Basarili=false.
    /// </summary>
    Task<SubeContextDogrulamaSonucu?> DogrulaHeaderAsync(
        ClaimsPrincipal kullanici,
        string? headerDegeri,
        CancellationToken iptal = default);
}

public sealed class SubeContextDogrulayici : ISubeContextDogrulayici
{
    private readonly AurixMerkezDbContext _db;

    public SubeContextDogrulayici(AurixMerkezDbContext db)
    {
        _db = db;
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
                DTOs.HataKodlari.SubeRequired,
                "X-Sube-Id geçerli bir Guid olmalıdır.",
                StatusCodes.Status400BadRequest);
        }

        var firmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici);
        if (firmaId is null or <= 0 || kullaniciId is null or <= 0)
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.Unauthorized,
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
            firmaId.Value,
            kullaniciId.Value,
            yetkili,
            subeGuid,
            kayit);
    }
}
