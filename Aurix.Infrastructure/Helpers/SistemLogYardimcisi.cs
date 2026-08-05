using Microsoft.AspNetCore.Http;

namespace Aurix.Infrastructure.Helpers;

public static class SistemLogYardimcisi
{
    public static string ModulAl(string islem)
    {
        var kod = islem.Trim();
        if (kod.Contains("Giris", StringComparison.OrdinalIgnoreCase) ||
            kod.Contains("Cikis", StringComparison.OrdinalIgnoreCase) ||
            kod.Contains("Kimlik", StringComparison.OrdinalIgnoreCase))
        {
            return "Kimlik";
        }

        if (kod.Contains("FirmaSube", StringComparison.OrdinalIgnoreCase) ||
            kod.Contains("Sube", StringComparison.OrdinalIgnoreCase))
        {
            return "Sube";
        }

        if (kod.Contains("LisansPaketi", StringComparison.OrdinalIgnoreCase))
        {
            return "LisansPaketi";
        }

        if (kod.Contains("Lisans", StringComparison.OrdinalIgnoreCase))
        {
            return "Lisans";
        }

        if (kod.Contains("Firma", StringComparison.OrdinalIgnoreCase))
        {
            return "Firma";
        }

        if (kod.Contains("SistemYoneticisi", StringComparison.OrdinalIgnoreCase))
        {
            return "SistemYoneticisi";
        }

        if (kod.Contains("Guncelleme", StringComparison.OrdinalIgnoreCase))
        {
            return "Guncelleme";
        }

        if (kod.Contains("Ayar", StringComparison.OrdinalIgnoreCase))
        {
            return "Ayar";
        }

        if (kod.Contains("Dosya", StringComparison.OrdinalIgnoreCase))
        {
            return "Dosya";
        }

        if (kod.Contains("Bildirim", StringComparison.OrdinalIgnoreCase))
        {
            return "Bildirim";
        }

        if (kod.Contains("Hata", StringComparison.OrdinalIgnoreCase) ||
            kod.Contains("SistemHatasi", StringComparison.OrdinalIgnoreCase))
        {
            return "Hata";
        }

        if (kod.Contains("Yedek", StringComparison.OrdinalIgnoreCase))
        {
            return "Yedekleme";
        }

        return "Sistem";
    }

    public static string IpAdresiAl(HttpContext? context)
    {
        if (context is null)
        {
            return string.Empty;
        }

        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
        {
            return forwarded.Split(',')[0].Trim();
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
    }

    public static string TarayiciBilgisiAl(HttpContext? context)
    {
        if (context is null)
        {
            return string.Empty;
        }

        return context.Request.Headers.UserAgent.ToString();
    }
}
