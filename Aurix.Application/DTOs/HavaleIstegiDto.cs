namespace Aurix.Application.DTOs;

public static class HavaleIstegiSabitleri
{
    /// <summary>Müşteri/cari bize havale yapacak veya yaptı.</summary>
    public const string Gelen = "Gelen";

    /// <summary>Biz havale yapacağız.</summary>
    public const string Giden = "Giden";

    public const string Bekliyor = "Bekliyor";
    public const string Onaylandi = "Onaylandi";
    public const string Reddedildi = "Reddedildi";
}

public sealed class HavaleIstegiDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string IstekNo { get; set; } = string.Empty;
    public string Yon { get; set; } = string.Empty;
    public int BankaHesapId { get; set; }
    public string? HesapAdi { get; set; }
    public string? ParaBirimi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal Tutar { get; set; }
    public string GonderenAlici { get; set; } = string.Empty;
    public string Durum { get; set; } = HavaleIstegiSabitleri.Bekliyor;
    public int? BankaHareketId { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? SonuclanmaTarihi { get; set; }
}

public sealed class HavaleIstegiOlusturDto
{
    public string Yon { get; set; } = string.Empty;
    public int BankaHesapId { get; set; }
    public int? CariId { get; set; }
    public decimal Tutar { get; set; }
    public string? GonderenAlici { get; set; }
    public string? Aciklama { get; set; }
}
