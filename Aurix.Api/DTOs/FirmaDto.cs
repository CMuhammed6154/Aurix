namespace Aurix.Api.DTOs;

public class FirmaDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public string VeritabaniAdi { get; set; } = string.Empty;
    public string? SifreliBaglantiBilgisi { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
