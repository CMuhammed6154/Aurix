namespace Aurix.Application.DTOs;

public class FirmaOlusturDto
{
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public Guid LisansPaketiId { get; set; }
    public string IlkSubeAdi { get; set; } = string.Empty;
    public string YoneticiAdSoyad { get; set; } = string.Empty;
    public string YoneticiEmail { get; set; } = string.Empty;
    public string YoneticiSifre { get; set; } = string.Empty;
}
