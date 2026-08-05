namespace Aurix.Application.DTOs;

public static class BildirimTurleri
{
    public const string Bilgi = "Bilgi";
    public const string Basari = "Basari";
    public const string Uyari = "Uyari";
    public const string Hata = "Hata";
    public const string Sistem = "Sistem";

    public static readonly HashSet<string> Tum = new(StringComparer.OrdinalIgnoreCase)
    {
        Bilgi, Basari, Uyari, Hata, Sistem
    };

    public static string Normalize(string? tur)
    {
        var t = (tur ?? Bilgi).Trim();
        if (t.Equals("Başarı", StringComparison.OrdinalIgnoreCase) ||
            t.Equals("Basarili", StringComparison.OrdinalIgnoreCase))
        {
            return Basari;
        }

        if (t.Equals("Uyarı", StringComparison.OrdinalIgnoreCase))
        {
            return Uyari;
        }

        return Tum.FirstOrDefault(x => x.Equals(t, StringComparison.OrdinalIgnoreCase)) ?? Bilgi;
    }
}

public class BildirimDto
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    public string BildirimTuru { get; set; } = BildirimTurleri.Bilgi;
    public bool OkunduMu { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? OkunmaTarihi { get; set; }
    public bool AktifMi { get; set; }
    public bool AdminKaynakliMi { get; set; }
    public bool DuyuruMu { get; set; }
}

public class BildirimListeDto
{
    public List<BildirimDto> Ogeler { get; set; } = [];
    public int OkunmamisSayisi { get; set; }
}

public class BildirimOlusturDto
{
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    public string BildirimTuru { get; set; } = BildirimTurleri.Bilgi;
    /// <summary>Admin: aktif tüm firmalara aynı duyuruyu gönderir.</summary>
    public bool TumFirmalaraMi { get; set; }
}

public class BildirimOlusturSonucDto
{
    public BildirimDto Bildirim { get; set; } = null!;
    public int Adet { get; set; } = 1;
}
