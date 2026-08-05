namespace Aurix.Application.DTOs;

public class LisansPaketiDto
{
    public Guid Id { get; set; }
    public string PaketAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int MaksimumKullaniciSayisi { get; set; }
    public int MaksimumSubeSayisi { get; set; }
    public List<string> ModulListesi { get; set; } = new();
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public class LisansPaketiOlusturDto
{
    public string PaketAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int MaksimumKullaniciSayisi { get; set; } = 1;
    public int MaksimumSubeSayisi { get; set; } = 1;
    public List<string> ModulListesi { get; set; } = new();
    public bool AktifMi { get; set; } = true;
}

public class LisansPaketiGuncelleDto
{
    public string PaketAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int MaksimumKullaniciSayisi { get; set; } = 1;
    public int MaksimumSubeSayisi { get; set; } = 1;
    public List<string> ModulListesi { get; set; } = new();
    public bool AktifMi { get; set; } = true;
}
