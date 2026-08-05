namespace Aurix.Application.DTOs;

/// <summary>Firma güncelleme — bağlantı bilgisi istemciden kabul edilmez.</summary>
public class FirmaGuncelleDto
{
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public string VeritabaniAdi { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}
