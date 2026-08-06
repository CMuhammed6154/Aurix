namespace Aurix.Application.Options;

/// <summary>Anonim kimlik endpoint'leri için IP bazlı rate limit.</summary>
public sealed class RateLimitingAyarlari
{
    public const string BolumAdi = "RateLimiting";

    /// <summary>Policy adı — EnableRateLimiting attribute ile eşleşir.</summary>
    public const string KimlikGirisPolicy = "KimlikGiris";

    /// <summary>Pencere başına izin verilen istek (varsayılan 10).</summary>
    public int PermitLimit { get; set; } = 10;

    /// <summary>Pencere süresi saniye (varsayılan 60).</summary>
    public int WindowSaniye { get; set; } = 60;
}
