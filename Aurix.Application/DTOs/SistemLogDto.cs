namespace Aurix.Application.DTOs;

public class SistemLogDto
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public string? FirmaAdi { get; set; }
    public int? KullaniciId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Islem { get; set; } = string.Empty;
    public string Modul { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string IpAdresi { get; set; } = string.Empty;
    public string TarayiciBilgisi { get; set; } = string.Empty;
    public bool BasariliMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public class SistemLogFiltreDto
{
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int? FirmaId { get; set; }
    public string? Modul { get; set; }
    public int? KullaniciId { get; set; }
    public string? KullaniciAdi { get; set; }
    /// <summary>Firma ekranı: hata/sistem kayıtlarını ve kullanıcısız kayıtları gizler.</summary>
    public bool KullaniciIslemleriMi { get; set; }
    public bool? BasariliMi { get; set; }
    /// <summary>İç kullanım (dashboard vb.); liste API'sinde Sayfa/SayfaBoyutu tercih edilir.</summary>
    public int Adet { get; set; } = 20;
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public class SistemLogEkleDto
{
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string? KullaniciAdi { get; set; }
    public string Islem { get; set; } = string.Empty;
    public string? Modul { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string? IpAdresi { get; set; }
    public string? TarayiciBilgisi { get; set; }
    public bool BasariliMi { get; set; } = true;
}
