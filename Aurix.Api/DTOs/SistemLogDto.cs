namespace Aurix.Api.DTOs;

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
    public bool? BasariliMi { get; set; }
    public int Adet { get; set; } = 200;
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
