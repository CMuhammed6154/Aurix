namespace Aurix.Domain.Entities;

/// <summary>Merkez DB — zamanlanmış yedekleme ayarı</summary>
public class YedeklemeAyar
{
    public Guid Id { get; set; }
    /// <summary>Null = merkez veritabanı</summary>
    public int? FirmaId { get; set; }
    public bool AktifMi { get; set; } = true;
    /// <summary>Gunluk | Haftalik | Aylik</summary>
    public string YedeklemePeriyodu { get; set; } = YedeklemePeriyotlari.Gunluk;
    public TimeSpan CalismaSaati { get; set; } = new(3, 0, 0);
    public DateTime? SonCalismaTarihi { get; set; }
    public DateTime? SonrakiCalismaTarihi { get; set; }
    public int SaklamaGunSayisi { get; set; } = 30;

    public Firma? Firma { get; set; }
}

public static class YedeklemePeriyotlari
{
    public const string Gunluk = "Gunluk";
    public const string Haftalik = "Haftalik";
    public const string Aylik = "Aylik";

    public static readonly HashSet<string> Tum = new(StringComparer.OrdinalIgnoreCase)
    {
        Gunluk, Haftalik, Aylik
    };

    public static string Normalize(string? deger)
    {
        var d = (deger ?? Gunluk).Trim();
        return Tum.FirstOrDefault(x => x.Equals(d, StringComparison.OrdinalIgnoreCase)) ?? Gunluk;
    }
}
