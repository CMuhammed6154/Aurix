using System.Security.Claims;
using Aurix.Application.Authorization;

namespace Aurix.Application.Helpers;

public static class KimlikYardimcisi
{
    public static int? SistemYoneticisiIdAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return null;
        }

        var deger = kullanici.FindFirstValue("SistemYoneticisiId");
        return int.TryParse(deger, out var id) ? id : null;
    }

    public static string? AdSoyadAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return null;
        }

        return kullanici.FindFirstValue("AdSoyad")
            ?? kullanici.FindFirstValue(ClaimTypes.Name);
    }

    /// <summary>
    /// JWT içindeki FirmaId claim (kimlik / policy / çapraz tenant uyum).
    /// Tenant çözümleme kaynağı değildir — ITenantContextAccessor kullanın.
    /// </summary>
    public static int? FirmaIdAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return null;
        }

        var deger = kullanici.FindFirstValue("FirmaId");
        return int.TryParse(deger, out var id) ? id : null;
    }

    public static int? KullaniciIdAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return null;
        }

        var deger = kullanici.FindFirstValue("KullaniciId");
        return int.TryParse(deger, out var id) ? id : null;
    }

    /// <summary>JWT YetkiSurumu claim (yoksa null — eski token).</summary>
    public static int? YetkiSurumuAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return null;
        }

        var deger = kullanici.FindFirstValue(FirmaJwtGuvenlikKurallari.YetkiSurumuClaim);
        return int.TryParse(deger, out var surum) ? surum : null;
    }

    /// <summary>JWT içindeki tüm yetkili şube Id'leri (aktif şube değil).</summary>
    public static IReadOnlyList<int> SubeIdleriAl(ClaimsPrincipal? kullanici)
    {
        if (kullanici is null)
        {
            return Array.Empty<int>();
        }

        return kullanici.FindAll("SubeId")
            .Select(c => int.TryParse(c.Value, out var id) ? id : (int?)null)
            .Where(id => id.HasValue && id.Value > 0)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
    }

    public static bool SubeYetkisiVarMi(ClaimsPrincipal? kullanici, int subeId)
    {
        return subeId > 0 && SubeIdleriAl(kullanici).Contains(subeId);
    }

    public static bool YetkiVarMi(ClaimsPrincipal? kullanici, string yetkiKodu)
    {
        if (kullanici is null || string.IsNullOrWhiteSpace(yetkiKodu))
        {
            return false;
        }

        var mevcut = kullanici.FindAll("Yetki").Select(c => c.Value)
            .Concat(kullanici.FindAll("Yetkiler").Select(c => c.Value))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return YetkiKodlari.Esdegerler(yetkiKodu).Any(mevcut.Contains);
    }

    public static bool RolVarMi(ClaimsPrincipal? kullanici, params string[] roller)
    {
        if (kullanici is null || roller.Length == 0)
        {
            return false;
        }

        var mevcut = kullanici.FindAll("Rol").Select(c => c.Value)
            .Concat(kullanici.FindAll("Roller").Select(c => c.Value))
            .Concat(kullanici.FindAll(ClaimTypes.Role).Select(c => c.Value))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return roller.Any(r => mevcut.Contains(r));
    }
}
