namespace Aurix.Domain.Entities;

public class SistemLog
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Islem { get; set; } = string.Empty;
    public string Modul { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string IpAdresi { get; set; } = string.Empty;
    public string TarayiciBilgisi { get; set; } = string.Empty;
    public bool BasariliMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public Firma? Firma { get; set; }
}
