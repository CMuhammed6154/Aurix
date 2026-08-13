namespace Aurix.Application.Options;

/// <summary>CORS whitelist (Development localhost / Production Aurix originleri).</summary>
public sealed class CorsAyarlari
{
    public const string Section = "Cors";

    /// <summary>Tam origin listesi (örn. http://localhost:5174).</summary>
    public string[] IzinliOriginler { get; set; } = [];

    /// <summary>
    /// Dinamik firma subdomainleri için host son eki (örn. .aurix.com).
    /// localhost / 127.0.0.1 asla bu yolla izin almaz.
    /// </summary>
    public string[] IzinliHostSonEki { get; set; } = [];

    /// <summary>Production'da yalnızca https origin.</summary>
    public bool HttpsZorunluMu { get; set; }
}
