namespace Aurix.Application.DTOs;

public static class DovizCevrimSabitleri
{
    /// <summary>Firma döviz alır: döviz kasasına giriş, TL kasasından çıkış.</summary>
    public const string Alis = "Alis";

    /// <summary>Firma döviz satar: döviz kasasından çıkış, TL kasasına giriş.</summary>
    public const string Satis = "Satis";

    public const string Aktif = "Aktif";
    public const string Iptal = "Iptal";
}

public sealed class DovizCevrimDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string CevrimNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string Yon { get; set; } = string.Empty;
    public string DovizParaBirimi { get; set; } = string.Empty;
    public decimal DovizTutar { get; set; }
    public decimal Kur { get; set; }
    public decimal TlTutar { get; set; }
    public int DovizKasaId { get; set; }
    public int TlKasaId { get; set; }
    public string Durum { get; set; } = DovizCevrimSabitleri.Aktif;
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class DovizCevrimOlusturDto
{
    public DateTime? Tarih { get; set; }
    public string Yon { get; set; } = string.Empty;
    public decimal DovizTutar { get; set; }
    public decimal Kur { get; set; }
    public int DovizKasaId { get; set; }
    public int TlKasaId { get; set; }
    public string? Aciklama { get; set; }
}
