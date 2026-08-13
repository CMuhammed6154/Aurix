namespace Aurix.Application.Helpers;

/// <summary>
/// Vite VITE_API_URL / VITE_CLIENT_URL çözümleme kuralları (Client/Admin apiAyarlari ile uyumlu).
/// </summary>
public static class FrontendApiUrlKurallari
{
    public const string GelistirmeApiVarsayilan = "http://localhost:5159";
    public const string GelistirmeClientVarsayilan = "http://localhost:5174";

    /// <summary>
    /// Production'da env boşsa localhost'a düşülmez (boş string).
    /// Development'ta env yoksa local varsayılan kullanılır.
    /// </summary>
    public static string Coz(string? ortamDegeri, bool productionMu, string gelistirmeVarsayilan)
    {
        var deger = (ortamDegeri ?? string.Empty).Trim().TrimEnd('/');
        if (deger.Length > 0)
        {
            return deger;
        }

        return productionMu ? string.Empty : gelistirmeVarsayilan;
    }

    public static bool ProductionIcinGecerliMi(string? apiUrl)
    {
        if (string.IsNullOrWhiteSpace(apiUrl))
        {
            return false;
        }

        if (!Uri.TryCreate(apiUrl.Trim(), UriKind.Absolute, out var uri))
        {
            return false;
        }

        if (!string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var host = uri.Host;
        if (string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)
            || string.Equals(host, "127.0.0.1", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }
}
