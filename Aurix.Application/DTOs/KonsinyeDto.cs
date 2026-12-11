namespace Aurix.Application.DTOs;

public static class KonsinyeSabitleri
{
    /// <summary>Ürünler karşı tarafa (toptancı/kuyumcu) satılmak üzere verildi.</summary>
    public const string Verilen = "Verilen";

    /// <summary>Ürünler karşı taraftan satılmak üzere alındı.</summary>
    public const string Alinan = "Alinan";

    public const string Acik = "Acik";
    public const string KismiKapali = "KismiKapali";
    public const string Kapali = "Kapali";
    public const string Iptal = "Iptal";

    public static bool YonGecerliMi(string? yon) => yon is Verilen or Alinan;
}

public sealed class KonsinyeListeDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string KonsinyeNo { get; set; } = string.Empty;
    public string Yon { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime Tarih { get; set; }
    public DateTime? VadeTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int KalemSayisi { get; set; }
    public decimal ToplamMiktar { get; set; }
    public decimal SatilanMiktar { get; set; }
    public decimal IadeMiktar { get; set; }
    public decimal KalanMiktar { get; set; }
}

public sealed class KonsinyeKalemDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal SatilanMiktar { get; set; }
    public decimal IadeMiktar { get; set; }
    public decimal KalanMiktar { get; set; }
    public decimal? BirimGram { get; set; }
    public decimal? BirimHasGram { get; set; }
}

public sealed class KonsinyeDetayDto
{
    public KonsinyeListeDto Konsinye { get; set; } = new();
    public List<KonsinyeKalemDto> Kalemler { get; set; } = new();
}

public sealed class KonsinyeKalemGirisDto
{
    public int UrunId { get; set; }
    public decimal Miktar { get; set; }
}

public sealed class KonsinyeOlusturDto
{
    /// <summary><see cref="KonsinyeSabitleri.Verilen"/> veya <see cref="KonsinyeSabitleri.Alinan"/>.</summary>
    public string Yon { get; set; } = string.Empty;
    public int CariId { get; set; }
    public DateTime? Tarih { get; set; }
    public DateTime? VadeTarihi { get; set; }
    public string? Aciklama { get; set; }
    public List<KonsinyeKalemGirisDto> Kalemler { get; set; } = new();
}

/// <summary>Kalem bazlı satış veya iade bildirimi.</summary>
public sealed class KonsinyeIslemDto
{
    public int KalemId { get; set; }
    public decimal Miktar { get; set; }
}
