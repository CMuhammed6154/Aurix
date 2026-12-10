namespace Aurix.Application.Options;

/// <summary>
/// SMTP ayarları. Değerler User Secrets / AURIX_* ortam değişkenleri ile verilir (Eposta:Sunucu, Eposta:Sifre ...);
/// kaynak koda ve appsettings'e yazılmaz. Sunucu boşsa e-posta gönderilmez.
/// </summary>
public sealed class EpostaAyarlari
{
    public const string BolumAdi = "Eposta";

    public string Sunucu { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool SslKullan { get; set; } = true;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public string GonderenAdres { get; set; } = string.Empty;
    public string GonderenAdi { get; set; } = "Aurix";

    /// <summary>Şifre sıfırlama bağlantısının temel adresi (örn. Client uygulamasının kök URL'si).</summary>
    public string UygulamaUrl { get; set; } = string.Empty;

    public bool Yapilandirildi =>
        !string.IsNullOrWhiteSpace(Sunucu) && !string.IsNullOrWhiteSpace(GonderenAdres);
}
