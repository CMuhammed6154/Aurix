namespace Aurix.Application.DTOs;

/// <summary>Cari liste satırı.</summary>
public sealed class CariListeDto
{
    public int Id { get; set; }
    public string CariNo { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public bool MusteriMi { get; set; }
    public bool TedarikciMi { get; set; }
    public string TicariRolEtiket { get; set; } = string.Empty;
    public string GorunenAd { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string FirmaAdi { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string KisaAdi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public int? CariGrubuId { get; set; }
    public string CariGrubuAdi { get; set; } = string.Empty;
    /// <summary>Geriye uyum: CariGrubuAdi ile aynı.</summary>
    public string CariGrubu
    {
        get => CariGrubuAdi;
        set => CariGrubuAdi = value ?? string.Empty;
    }
    public string EntegrasyonDurumu { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    /// <summary>Güncel net bakiye (Borç − Alacak), tüm şubeler / tüm zamanlar.</summary>
    public decimal Bakiye { get; set; }
}

/// <summary>Cari kart özeti / form çıktısı.</summary>
public sealed class CariDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string CariNo { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public bool MusteriMi { get; set; }
    public bool TedarikciMi { get; set; }
    public string TicariRolEtiket { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string FirmaAdi { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string KisaAdi { get; set; } = string.Empty;
    public string GorunenAd { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public string TcKimlikNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Telefon2 { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WebSitesi { get; set; } = string.Empty;
    public string MuhasebeKodu { get; set; } = string.Empty;
    public string DisSistemId { get; set; } = string.Empty;
    public string EntegrasyonDurumu { get; set; } = string.Empty;
    public int? CariGrubuId { get; set; }
    public string CariGrubuAdi { get; set; } = string.Empty;
    /// <summary>Geriye uyum: CariGrubuAdi ile aynı.</summary>
    public string CariGrubu
    {
        get => CariGrubuAdi;
        set => CariGrubuAdi = value ?? string.Empty;
    }
    public string OzelKod1 { get; set; } = string.Empty;
    public string OzelKod2 { get; set; } = string.Empty;
    public decimal? RiskLimiti { get; set; }
    public int? VadeGun { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
    /// <summary>Güncel net bakiye (Borç − Alacak), tüm şubeler / tüm zamanlar.</summary>
    public decimal Bakiye { get; set; }
}

/// <summary>Cari detay — kart + adresler + yetkililer.</summary>
public sealed class CariDetayDto
{
    public CariDto Cari { get; set; } = new();
    public IReadOnlyList<CariAdresDto> Adresler { get; set; } = Array.Empty<CariAdresDto>();
    public IReadOnlyList<CariYetkiliDto> Yetkililer { get; set; } = Array.Empty<CariYetkiliDto>();
}

/// <summary>Cari oluşturma. CariNo istemciden gelmez — sistem üretir.</summary>
public sealed class CariOlusturDto
{
    public string CariTipi { get; set; } = string.Empty;
    public bool MusteriMi { get; set; } = true;
    public bool TedarikciMi { get; set; }
    public string? AdSoyad { get; set; }
    public string? FirmaAdi { get; set; }
    public string? Unvan { get; set; }
    public string? KisaAdi { get; set; }
    public string? VergiDairesi { get; set; }
    public string? VergiNumarasi { get; set; }
    public string? TcKimlikNo { get; set; }
    public string? Telefon { get; set; }
    public string? Telefon2 { get; set; }
    public string? Email { get; set; }
    public string? WebSitesi { get; set; }
    public string? MuhasebeKodu { get; set; }
    public string? DisSistemId { get; set; }
    public string? EntegrasyonDurumu { get; set; }
    public int? CariGrubuId { get; set; }
    public string? OzelKod1 { get; set; }
    public string? OzelKod2 { get; set; }
    public decimal? RiskLimiti { get; set; }
    public int? VadeGun { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>Cari güncelleme. CariNo değiştirilemez.</summary>
public sealed class CariGuncelleDto
{
    public string CariTipi { get; set; } = string.Empty;
    public bool MusteriMi { get; set; } = true;
    public bool TedarikciMi { get; set; }
    public string? AdSoyad { get; set; }
    public string? FirmaAdi { get; set; }
    public string? Unvan { get; set; }
    public string? KisaAdi { get; set; }
    public string? VergiDairesi { get; set; }
    public string? VergiNumarasi { get; set; }
    public string? TcKimlikNo { get; set; }
    public string? Telefon { get; set; }
    public string? Telefon2 { get; set; }
    public string? Email { get; set; }
    public string? WebSitesi { get; set; }
    public string? MuhasebeKodu { get; set; }
    public string? DisSistemId { get; set; }
    public string? EntegrasyonDurumu { get; set; }
    public int? CariGrubuId { get; set; }
    public string? OzelKod1 { get; set; }
    public string? OzelKod2 { get; set; }
    public decimal? RiskLimiti { get; set; }
    public int? VadeGun { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>Cari aktif/pasif isteği.</summary>
public sealed class CariAktifPasifDto
{
    public bool AktifMi { get; set; }
}

public sealed class CariAdresDto
{
    public int Id { get; set; }
    public int CariId { get; set; }
    public string AdresTipi { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public bool VarsayilanMi { get; set; }
}

public sealed class CariAdresOlusturDto
{
    public string AdresTipi { get; set; } = string.Empty;
    public string? Adres { get; set; }
    public string? Il { get; set; }
    public string? Ilce { get; set; }
    public bool VarsayilanMi { get; set; }
}

public sealed class CariAdresGuncelleDto
{
    public string AdresTipi { get; set; } = string.Empty;
    public string? Adres { get; set; }
    public string? Il { get; set; }
    public string? Ilce { get; set; }
    public bool VarsayilanMi { get; set; }
}

public sealed class CariYetkiliDto
{
    public int Id { get; set; }
    public int CariId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class CariYetkiliOlusturDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class CariYetkiliGuncelleDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class CariHareketDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public int CariId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

/// <summary>Bir carinin (filtrelenmiş veya genel) borç/alacak/net özeti.</summary>
public sealed class CariBakiyeDto
{
    public decimal ToplamBorc { get; set; }
    public decimal ToplamAlacak { get; set; }
    public decimal NetBakiye { get; set; }
}

/// <summary>Hareket sayfası + aktif filtreye göre gerçek (sayfa bağımsız) bakiye özeti.</summary>
public sealed class CariHareketSayfaDto : SayfalamaYanit<CariHareketDto>
{
    public CariBakiyeDto Bakiye { get; set; } = new();
}

/// <summary>Manuel cari hareket ekleme (açılış bakiyesi, ödeme, tahsilat vb.).</summary>
public sealed class CariHareketOlusturDto
{
    public DateTime HareketTarihi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public string? Aciklama { get; set; }
}
