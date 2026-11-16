namespace Aurix.Application.DTOs;

/// <summary>Ayar görüntüleme — gizli alanlar (ApiAnahtari/Sifre) asla düz metin dönmez.</summary>
public class MuhasebeEntegrasyonAyarDto
{
    public int Id { get; set; }
    public string Saglayici { get; set; } = "Yok";
    public bool AktifMi { get; set; }
    public bool OtomatikGonderimMi { get; set; } = true;
    public string ApiUrl { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string FirmaKodu { get; set; } = string.Empty;
    /// <summary>Sağlayıcıya göre anlamı değişir (örn. Paraşüt'te OAuth2 Client Id).</summary>
    public string EkBilgi { get; set; } = string.Empty;
    public bool ApiAnahtariTanimliMi { get; set; }
    public bool SifreTanimliMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

/// <summary>
/// ApiAnahtari/Sifre: null → mevcut değeri değiştirme, "" → sil, dolu → şifrelenip güncelle.
/// </summary>
public class MuhasebeEntegrasyonAyarGuncelleDto
{
    public string Saglayici { get; set; } = "Yok";
    public bool AktifMi { get; set; }
    public bool OtomatikGonderimMi { get; set; } = true;
    public string ApiUrl { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string FirmaKodu { get; set; } = string.Empty;
    public string EkBilgi { get; set; } = string.Empty;
    public string? ApiAnahtari { get; set; }
    public string? Sifre { get; set; }
}

public class MuhasebeGonderimKaydiDto
{
    public int Id { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public int HareketId { get; set; }
    public string? HareketNo { get; set; }
    public string Durum { get; set; } = string.Empty;
    public int DenemeSayisi { get; set; }
    public string HataMesaji { get; set; } = string.Empty;
    public string? DisKayitId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? SonDenemeTarihi { get; set; }
}

public class MuhasebeGonderimFiltreDto
{
    public string? Durum { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}
