namespace Aurix.Application.DTOs;

/// <summary>Firma API yanıtı — bağlantı ciphertext veya connection string içermez.</summary>
public class FirmaDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public string VeritabaniAdi { get; set; } = string.Empty;
    /// <summary>Şifreli bağlantı kaydı var mı (içerik asla dönülmez).</summary>
    public bool BaglantiVarMi { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public string? LisansPaketAdi { get; set; }
    public DateOnly? LisansBitisTarihi { get; set; }
    public bool? LisansAktifMi { get; set; }
}
