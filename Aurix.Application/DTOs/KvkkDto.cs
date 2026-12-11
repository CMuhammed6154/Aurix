namespace Aurix.Application.DTOs;

public static class KvkkSabitleri
{
    public const string AydinlatmaMetni = "AydinlatmaMetni";
    public const string AcikRiza = "AcikRiza";
    public const string TicariIleti = "TicariIleti";
    public static readonly string[] Turler = [AydinlatmaMetni, AcikRiza, TicariIleti];

    public const string Yazili = "Yazili";
    public const string Sozlu = "Sozlu";
    public const string Elektronik = "Elektronik";
    public static readonly string[] Kanallar = [Yazili, Sozlu, Elektronik];

    public const string Verildi = "Verildi";
    public const string GeriAlindi = "GeriAlindi";
}

public sealed class KvkkOnayDto
{
    public int Id { get; set; }
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string Tur { get; set; } = string.Empty;
    public string Durum { get; set; } = KvkkSabitleri.Verildi;
    public string Kanal { get; set; } = KvkkSabitleri.Yazili;
    public DateTime OnayTarihi { get; set; }
    public DateTime? GeriAlmaTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class KvkkOnayOlusturDto
{
    public int CariId { get; set; }
    public string Tur { get; set; } = string.Empty;
    public string Kanal { get; set; } = KvkkSabitleri.Yazili;
    public DateTime? OnayTarihi { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>Cari bazında KVKK özet: hangi türde geçerli onay var.</summary>
public sealed class KvkkCariOzetDto
{
    public int CariId { get; set; }
    public string CariAdi { get; set; } = string.Empty;
    public bool AydinlatmaMetniVar { get; set; }
    public bool AcikRizaVar { get; set; }
    public bool TicariIletiVar { get; set; }
}
