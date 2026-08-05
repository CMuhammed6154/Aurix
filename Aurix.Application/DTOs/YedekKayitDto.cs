namespace Aurix.Application.DTOs;

public class YedekKayitDto
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public string? FirmaAdi { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    public string YedekTuru { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }
    public string? HataMesaji { get; set; }
}

public class YedekAlDto
{
    /// <summary>Null = merkez veritabanı yedeği</summary>
    public int? FirmaId { get; set; }
    /// <summary>Manuel (varsayılan) | Otomatik — zamanlayıcı altyapısı için</summary>
    public string? YedekTuru { get; set; }
}

public class YedekFiltreDto
{
    public int? FirmaId { get; set; }
    /// <summary>true ise yalnızca merkez (FirmaId null) yedekleri</summary>
    public bool MerkezYedekleriMi { get; set; }
    public string? Durum { get; set; }
    public int Adet { get; set; } = 20;
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public class YedekGeriYuklemeHazirlikDto
{
    public Guid Id { get; set; }
    public bool HazirMi { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public string DosyaAdi { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
}
