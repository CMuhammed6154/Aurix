namespace Aurix.Application.DTOs;

public static class KarmaIslemSabitleri
{
    public const string Tahsilat = "Tahsilat";
    public const string Odeme = "Odeme";
    public const string Aktif = "Aktif";
    public const string Iptal = "Iptal";
}

public sealed class KarmaIslemSatirDto
{
    public int Id { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public decimal Tutar { get; set; }
}

public sealed class KarmaIslemDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string IslemNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string Yon { get; set; } = string.Empty;
    public string Durum { get; set; } = KarmaIslemSabitleri.Aktif;
    public string Aciklama { get; set; } = string.Empty;
    public List<KarmaIslemSatirDto> Satirlar { get; set; } = new();
}

public sealed class KarmaIslemSatirGirisDto
{
    public int KasaId { get; set; }
    public decimal Tutar { get; set; }
}

public sealed class KarmaIslemOlusturDto
{
    public DateTime? Tarih { get; set; }
    public int CariId { get; set; }
    public string Yon { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public List<KarmaIslemSatirGirisDto> Satirlar { get; set; } = new();
}

/// <summary>Repository'ye giden doğrulanmış satır (para birimi kasadan alınır).</summary>
public sealed record KarmaIslemSatirKayit(int KasaId, string ParaBirimi, decimal Tutar);
