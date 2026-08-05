namespace Aurix.Application.DTOs;

public class FirmaAyarDto
{
    public int Id { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string KisaAd { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WebSitesi { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public int? VarsayilanSubeId { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public string TarihFormati { get; set; } = "dd.MM.yyyy";
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public class FirmaAyarGuncelleDto
{
    public string FirmaAdi { get; set; } = string.Empty;
    public string KisaAd { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WebSitesi { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public int? VarsayilanSubeId { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public string TarihFormati { get; set; } = "dd.MM.yyyy";
}
