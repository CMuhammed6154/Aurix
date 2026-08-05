namespace Aurix.Domain.Entities;

/// <summary>Merkez DB — merkezi hata log kayıtları</summary>
public class HataLog
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string HataKodu { get; set; } = "ERR_500";
    public string HataMesaji { get; set; } = string.Empty;
    public string StackTrace { get; set; } = string.Empty;
    public string RequestUrl { get; set; } = string.Empty;
    public string HttpMethod { get; set; } = string.Empty;
    public string IpAdresi { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    /// <summary>Yeni | Incelendi | Cozuldu | GormezdenGelindi</summary>
    public string Durum { get; set; } = HataLogDurumlari.Yeni;

    public Firma? Firma { get; set; }
}

public static class HataLogDurumlari
{
    public const string Yeni = "Yeni";
    public const string Incelendi = "Incelendi";
    public const string Cozuldu = "Cozuldu";
    public const string GormezdenGelindi = "GormezdenGelindi";

    public static readonly HashSet<string> Tum = new(StringComparer.OrdinalIgnoreCase)
    {
        Yeni, Incelendi, Cozuldu, GormezdenGelindi
    };

    public static string Normalize(string? durum)
    {
        var d = (durum ?? Yeni).Trim();
        return Tum.FirstOrDefault(x => x.Equals(d, StringComparison.OrdinalIgnoreCase)) ?? Yeni;
    }
}
