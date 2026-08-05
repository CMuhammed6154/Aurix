using System.Text.RegularExpressions;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Log ve hata metinlerinden şifre, token, connection string ve secret sızıntısını maskeler.
/// </summary>
public static class HassasVeriTemizleyici
{
    private static readonly Regex AnahtarDegerDeseni = new(
        @"\b(password|pwd|sifre|şifre|secret|secretkey|token|refreshtoken|accesstoken|authorization|bearer|apikey|api_key|connectionstring|baglantidizesi|pgpassword|adminsecret|firmasecret)\b\s*[=:]\s*([^\s;,""']+)",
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
