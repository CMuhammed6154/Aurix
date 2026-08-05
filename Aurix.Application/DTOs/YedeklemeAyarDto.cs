namespace Aurix.Application.DTOs;

public class YedeklemeAyarDto
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public string? FirmaAdi { get; set; }
    public bool AktifMi { get; set; }
    public string YedeklemePeriyodu { get; set; } = string.Empty;
    /// <summary>HH:mm</summary>
    public string CalismaSaati { get; set; } = "03:00";
    public DateTime? SonCalismaTarihi { get; set; }
    public DateTime? SonrakiCalismaTarihi { get; set; }
    public int SaklamaGunSayisi { get; set; }
}

public class YedeklemeAyarKaydetDto
{
    public int? FirmaId { get; set; }
    public bool AktifMi { get; set; } = true;
    public string YedeklemePeriyodu { get; set; } = "Gunluk";
    /// <summary>HH:mm</summary>
    public string CalismaSaati { get; set; } = "03:00";
    public int SaklamaGunSayisi { get; set; } = 30;
}
