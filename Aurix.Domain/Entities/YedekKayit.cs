namespace Aurix.Domain.Entities;

/// <summary>Merkez DB — yedek kayıtları</summary>
public class YedekKayit
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string DosyaYolu { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    /// <summary>Manuel | Otomatik</summary>
    public string YedekTuru { get; set; } = YedekTurleri.Manuel;
    /// <summary>Bekliyor | DevamEdiyor | Tamamlandi | Hata</summary>
    public string Durum { get; set; } = YedekDurumlari.Bekliyor;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? OlusturanKullaniciId { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }
    public string HataMesaji { get; set; } = string.Empty;

    public Firma? Firma { get; set; }
}

public static class YedekTurleri
{
    public const string Manuel = "Manuel";
    public const string Otomatik = "Otomatik";

    public static readonly HashSet<string> Tum = new(StringComparer.OrdinalIgnoreCase)
    {
        Manuel, Otomatik
    };
}

public static class YedekDurumlari
{
    public const string Bekliyor = "Bekliyor";
    public const string DevamEdiyor = "DevamEdiyor";
    public const string Tamamlandi = "Tamamlandi";
    public const string Hata = "Hata";
}
