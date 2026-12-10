namespace Aurix.Application.DTOs;

public static class GiderPusulasiSabitleri
{
    public const string Aktif = "Aktif";
    public const string Iptal = "Iptal";
}

public sealed class GiderPusulasiDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string BelgeNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string SahisAdi { get; set; } = string.Empty;
    public string TcKimlikNo { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string MalHizmet { get; set; } = string.Empty;
    public decimal BrutTutar { get; set; }
    public decimal StopajOrani { get; set; }
    public decimal StopajTutari { get; set; }
    public decimal NetTutar { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public int? KasaId { get; set; }
    public string Durum { get; set; } = GiderPusulasiSabitleri.Aktif;
    public string Aciklama { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class GiderPusulasiOlusturDto
{
    public DateTime? Tarih { get; set; }
    public string SahisAdi { get; set; } = string.Empty;
    public string TcKimlikNo { get; set; } = string.Empty;
    public string? Adres { get; set; }
    public string? Telefon { get; set; }
    public string MalHizmet { get; set; } = string.Empty;
    public decimal BrutTutar { get; set; }
    /// <summary>Stopaj yüzdesi (0–100); stopaj yoksa 0.</summary>
    public decimal StopajOrani { get; set; }
    public string? ParaBirimi { get; set; }
    /// <summary>Doluysa net tutar bu kasadan ödeme (KasaCikisi) olarak yazılır.</summary>
    public int? KasaId { get; set; }
    public string? Aciklama { get; set; }
}
