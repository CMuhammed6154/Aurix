using System.Text.RegularExpressions;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Log ve hata metinlerinden şifre, token, connection string ve secret sızıntısını maskeler.
/// </summary>
public static class HassasVeriTemizleyici
{
    private static readonly Regex AnahtarDegerDeseni = new(
        @"[""']?\b(password|pwd|sifre|şifre|secret|secretkey|token|refreshtoken|accesstoken|authorization|bearer|apikey|api_key|connectionstring|baglantidizesi|pgpassword|adminsecret|firmasecret)\b[""']?\s*[=:]\s*[""']?([^\s;,""']+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ConnectionParcaDeseni = new(
        @"\b(Host|Username|User ID|Password|Pwd|Database|Port)\s*=\s*[^;\s]+",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex BearerDeseni = new(
        @"Bearer\s+[A-Za-z0-9\-._~+/]+=*",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex JwtDeseni = new(
        @"\beyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\b",
        RegexOptions.Compiled);

    private static readonly Regex WindowsYolDeseni = new(
        @"[A-Za-z]:\\(?:[^\\\r\n]+\\)*[^\\\r\n]*",
        RegexOptions.Compiled);

    private static readonly Regex UnixYolDeseni = new(
        @"/(?:home|var|etc|opt|usr|Users)/[^\s""']+",
        RegexOptions.Compiled);

    /// <summary>
    /// Query string'te değeri maskelenmesi gereken parametre adları (normalize edilmiş hal: küçük
    /// harf, "_" ve "-" olmadan). Örn. "Access_Token", "ACCESS-TOKEN" ve "accessToken" hepsi
    /// "accesstoken" anahtarına normalize olur.
    /// </summary>
    private static readonly HashSet<string> HassasSorguAnahtarlari = new(StringComparer.Ordinal)
    {
        "token", "accesstoken", "refreshtoken", "idtoken",
        "password", "pwd", "sifre", "şifre",
        "secret", "secretkey", "clientsecret",
        "apikey", "authorization", "bearer", "code",
    };

    private static string SorguAnahtariNormalize(string anahtar) =>
        anahtar.Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();

    /// <summary>
    /// URL yolu + query string'ini loglamaya hazırlar: hassas query parametrelerinin DEĞERİNİ
    /// "***" ile maskeler; anahtar adını ve hassas olmayan parametreleri olduğu gibi bırakır.
    /// Orijinal request nesnesini değiştirmez — yalnızca loglama için ayrı bir metin üretir.
    /// </summary>
    public static string UrlTemizle(string? yolVeSorgu)
    {
        if (string.IsNullOrEmpty(yolVeSorgu))
        {
            return string.Empty;
        }

        var soruIndex = yolVeSorgu.IndexOf('?');
        if (soruIndex < 0 || soruIndex == yolVeSorgu.Length - 1)
        {
            return yolVeSorgu;
        }

        var yol = yolVeSorgu[..soruIndex];
        var sorgu = yolVeSorgu[(soruIndex + 1)..];

        var parcalar = sorgu.Split('&');
        for (var i = 0; i < parcalar.Length; i++)
        {
            var parca = parcalar[i];
            var esIndex = parca.IndexOf('=');
            if (esIndex < 0)
            {
                continue;
            }

            var anahtar = parca[..esIndex];
            if (HassasSorguAnahtarlari.Contains(SorguAnahtariNormalize(anahtar)))
            {
                parcalar[i] = $"{anahtar}=***";
            }
        }

        return $"{yol}?{string.Join('&', parcalar)}";
    }

    public static string Temizle(string? metin)
    {
        if (string.IsNullOrEmpty(metin))
        {
            return string.Empty;
        }

        var sonuc = AnahtarDegerDeseni.Replace(metin, "$1=***");
        sonuc = ConnectionParcaDeseni.Replace(sonuc, "$1=***");
        sonuc = BearerDeseni.Replace(sonuc, "Bearer ***");
        sonuc = JwtDeseni.Replace(sonuc, "***JWT***");
        sonuc = WindowsYolDeseni.Replace(sonuc, "***");
        sonuc = UnixYolDeseni.Replace(sonuc, "***");
        return sonuc;
    }

    public static string Truncate(string? deger, int max)
    {
        var t = deger ?? string.Empty;
        return t.Length <= max ? t : t[..max];
    }
}
