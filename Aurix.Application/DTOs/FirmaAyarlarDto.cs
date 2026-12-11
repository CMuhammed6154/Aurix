namespace Aurix.Application.DTOs;

public class FirmaKullaniciDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public List<string> Roller { get; set; } = new();
    public List<int> RolIdleri { get; set; } = new();
    public List<FirmaKullaniciSubeDto> Subeler { get; set; } = new();
}

public class FirmaKullaniciSubeDto
{
    public int SubeId { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
}

public class FirmaKullaniciOlusturDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public List<int> RolIdleri { get; set; } = new();
    public List<int> SubeIdleri { get; set; } = new();
    public bool AktifMi { get; set; } = true;
}

public class FirmaKullaniciGuncelleDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<int> RolIdleri { get; set; } = new();
    public List<int> SubeIdleri { get; set; } = new();
    public bool AktifMi { get; set; } = true;
}

public class FirmaKullaniciSifreDto
{
    public string YeniSifre { get; set; } = string.Empty;
}

public class FirmaRolDto
{
    public int Id { get; set; }
    public string RolAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int KullaniciSayisi { get; set; }
}

public class FirmaRolOlusturDto
{
    public string RolAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}

public class FirmaRolGuncelleDto
{
    public string RolAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}

public class FirmaRolSayfaYetkiDto
{
    public int SayfaId { get; set; }
    public string SayfaKodu { get; set; } = string.Empty;
    public string SayfaAdi { get; set; } = string.Empty;
    public int SiraNo { get; set; }
    /// <summary>Alt sayfa ise bağlı olduğu ana sayfa kodu; ana sayfada null.</summary>
    public string? UstSayfaKodu { get; set; }
    public bool GorebilirMi { get; set; }
    public bool DegistirebilirMi { get; set; }
    public bool EkleyebilirMi { get; set; }
    public bool GuncelleyebilirMi { get; set; }
    public bool SilebilirMi { get; set; }
}

public class FirmaRolSayfaYetkiKalemDto
{
    public int SayfaId { get; set; }
    public bool GorebilirMi { get; set; }
    /// <summary>Eski istemciler için: Ekle/Güncelle/Sil verilmediyse bu değer üçüne de uygulanır.</summary>
    public bool DegistirebilirMi { get; set; }
    public bool? EkleyebilirMi { get; set; }
    public bool? GuncelleyebilirMi { get; set; }
    public bool? SilebilirMi { get; set; }
}

public class FirmaRolYetkiGuncelleDto
{
    public List<FirmaRolSayfaYetkiKalemDto> SayfaYetkileri { get; set; } = new();
}

public class FirmaOturumSubeDto
{
    public int SubeId { get; set; }
    public Guid SubeGuid { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
    public string SubeKodu { get; set; } = string.Empty;
    public string YetkiliKisi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}
