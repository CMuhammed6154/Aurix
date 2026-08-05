namespace Aurix.Api.DTOs;

public class DosyaBilgisiDto
{
    public Guid Id { get; set; }
    public int FirmaId { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string OrjinalDosyaAdi { get; set; } = string.Empty;
    public string DosyaYolu { get; set; } = string.Empty;
    public string DosyaUzantisi { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    public string DosyaTuru { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public int? YukleyenKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public bool AktifMi { get; set; }
    /// <summary>Statik veya API üzerinden erişim URL'si</summary>
    public string ErisimUrl { get; set; } = string.Empty;
}

public static class DosyaTurleri
{
    public const string Logo = "logo";
    public const string Dokuman = "dokuman";
    public const string Resim = "resim";
    public const string Yedek = "yedek";

    public static readonly HashSet<string> Tum = new(StringComparer.OrdinalIgnoreCase)
    {
        Logo, Dokuman, Resim, Yedek
    };
}
