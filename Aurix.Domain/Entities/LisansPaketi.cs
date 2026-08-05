namespace Aurix.Domain.Entities;

public class LisansPaketi
{
    public Guid Id { get; set; }
    public string PaketAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int MaksimumKullaniciSayisi { get; set; } = 1;
    public int MaksimumSubeSayisi { get; set; } = 1;
    public string ModulListesi { get; set; } = "[]";
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    public ICollection<Lisans> Lisanslar { get; set; } = new List<Lisans>();
}
