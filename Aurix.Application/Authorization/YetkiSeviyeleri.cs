using System.Security.Claims;
using Aurix.Application.Helpers;

namespace Aurix.Application.Authorization;

/// <summary>Aurix yetki seviyeleri — Authentication → Firma → Rol → İzin → İşlem.</summary>
public static class YetkiSeviyeleri
{
    public const string SistemYoneticisi = "SistemYoneticisi";
    public const string FirmaYoneticisi = "FirmaYoneticisi";
    public const string NormalKullanici = "NormalKullanici";
    public const string SaltOkuma = "SaltOkuma";

    public static readonly string[] FirmaYoneticiRolleri = ErpVarsayilanRoller.YoneticiRolleri;

    public static string Belirle(ClaimsPrincipal? kullanici)
    {
        if (kullanici?.Identity?.IsAuthenticated != true)
        {
            return string.Empty;
        }

        if (KimlikYardimcisi.SistemYoneticisiIdAl(kullanici).HasValue)
        {
            return SistemYoneticisi;
        }

        if (!KimlikYardimcisi.FirmaIdAl(kullanici).HasValue)
        {
            return string.Empty;
        }

        if (KimlikYardimcisi.RolVarMi(kullanici, FirmaYoneticiRolleri))
        {
            return FirmaYoneticisi;
        }

        var yetkiler = kullanici.FindAll("Yetki").Select(c => c.Value)
            .Concat(kullanici.FindAll("Yetkiler").Select(c => c.Value))
            .ToList();

        if (yetkiler.Count == 0)
        {
            return NormalKullanici;
        }

        var yazmaVar = yetkiler.Any(y =>
            y.EndsWith("_DUZENLE", StringComparison.OrdinalIgnoreCase) ||
            y.EndsWith(".Ekle", StringComparison.OrdinalIgnoreCase) ||
            y.EndsWith(".Guncelle", StringComparison.OrdinalIgnoreCase) ||
            y.EndsWith(".Sil", StringComparison.OrdinalIgnoreCase));

        return yazmaVar ? NormalKullanici : SaltOkuma;
    }

    public static bool FirmaYoneticisiMi(ClaimsPrincipal? kullanici) =>
        KimlikYardimcisi.RolVarMi(kullanici, FirmaYoneticiRolleri);
}
