namespace Aurix.Domain.Entities;

public class Firma
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public string VeritabaniAdi { get; set; } = string.Empty;
    public string? SifreliBaglantiBilgisi { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public ICollection<Lisans> Lisanslar { get; set; } = new List<Lisans>();
    public ICollection<FirmaSube> Subeler { get; set; } = new List<FirmaSube>();
}
