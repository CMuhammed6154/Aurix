namespace Aurix.Application.DTOs;

public static class MasrafSabitleri
{
    public const string Aktif = "Aktif";
    public const string Iptal = "Iptal";
}

public sealed class MasrafKategorisiDto
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

public sealed class MasrafKategorisiKaydetDto
{
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}

public sealed class MasrafDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string MasrafNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public int MasrafKategorisiId { get; set; }
    public string? KategoriAdi { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public int? KasaId { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public string Durum { get; set; } = MasrafSabitleri.Aktif;
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class MasrafOlusturDto
{
    public DateTime? Tarih { get; set; }
    public int MasrafKategorisiId { get; set; }
    public decimal Tutar { get; set; }
    public string? ParaBirimi { get; set; }
    /// <summary>Seçilirse tutar bu kasadan ödeme (KasaCikisi) olarak yazılır.</summary>
    public int? KasaId { get; set; }
    public int? CariId { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class MasrafOzetDto
{
    public int MasrafKategorisiId { get; set; }
    public string KategoriAdi { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = "TRY";
    public int Adet { get; set; }
    public decimal Toplam { get; set; }
}
