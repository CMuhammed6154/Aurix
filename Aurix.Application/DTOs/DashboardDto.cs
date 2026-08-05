namespace Aurix.Application.DTOs;

public class DashboardDto
{
    public int ToplamFirma { get; set; }
    public int AktifFirma { get; set; }
    public int PasifFirma { get; set; }
    public int ToplamSistemYoneticisi { get; set; }
    public int AktifLisans { get; set; }
    public List<DashboardYaklasanLisansDto> YaklasanLisanslar { get; set; } = new();
    public List<DashboardSonFirmaDto> SonFirmalar { get; set; } = new();
    public List<SistemLogDto> SonSistemIslemleri { get; set; } = new();
}

public class DashboardYaklasanLisansDto
{
    public int FirmaId { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string PaketAdi { get; set; } = string.Empty;
    public DateOnly BitisTarihi { get; set; }
    public bool AktifMi { get; set; }
}

public class DashboardSonFirmaDto
{
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
