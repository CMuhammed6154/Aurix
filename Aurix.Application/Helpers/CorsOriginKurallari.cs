using Aurix.Application.Options;

namespace Aurix.Application.Helpers;

/// <summary>CORS origin izin kuralları (test edilebilir, yapılandırma tabanlı).</summary>
public static class CorsOriginKurallari
{
    private static readonly HashSet<string> LokalHostlar = new(StringComparer.OrdinalIgnoreCase)
    {
        "localhost",
        "127.0.0.1"
    };

    public static bool OriginIzinliMi(string? origin, CorsAyarlari? ayar)
    {
        if (string.IsNullOrWhiteSpace(origin) || ayar is null)
        {
            return false;
        }

        if (!Uri.TryCreate(origin.Trim(), UriKind.Absolute, out var uri))
        {
            return false;
        }

        if (uri.Scheme is not ("http" or "https"))
        {
            return false;
        }

        if (ayar.HttpsZorunluMu && !string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var normalize = origin.Trim().TrimEnd('/');
        foreach (var izinli in ayar.IzinliOriginler ?? [])
        {
            if (string.IsNullOrWhiteSpace(izinli))
            {
                continue;
            }

            if (string.Equals(normalize, izinli.Trim().TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        var host = uri.Host;
        if (LokalHostlar.Contains(host) || host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase))
        {
            // localhost yalnızca IzinliOriginler tam eşleşmesi ile (Development)
            return false;
        }

        foreach (var sonEk in ayar.IzinliHostSonEki ?? [])
        {
            if (string.IsNullOrWhiteSpace(sonEk))
            {
                continue;
            }

            var ek = sonEk.Trim().ToLowerInvariant();
            if (!ek.StartsWith('.'))
            {
                ek = "." + ek;
            }

            if (host.EndsWith(ek, StringComparison.OrdinalIgnoreCase)
                || string.Equals(host, ek.TrimStart('.'), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
