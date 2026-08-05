namespace Aurix.Application.Options;

/// <summary>Brute-force koruması: başarısız giriş limiti ve geçici kilit süresi.</summary>
public sealed class GirisGuvenlikAyarlari
{
    public const string BolumAdi = "GirisGuvenlik";

    /// <summary>Bu kadar başarısız denemeden sonra kilit (varsayılan 5).</summary>
    public int MaxBasarisizGiris { get; set; } = 5;

    /// <summary>Kilit süresi dakika (varsayılan 15).</summary>
    public int KilitDakika { get; set; } = 15;
}
