namespace Aurix.Application.DTOs;

/// <summary>Cari liste satırı.</summary>
public sealed class CariListeDto
{
    public int Id { get; set; }
    public string CariKodu { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

/// <summary>Cari kart özeti / form çıktısı.</summary>
public sealed class CariDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string CariKodu { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

/// <summary>Cari detay — kart + adresler + yetkililer.</summary>
public sealed class CariDetayDto
{
    public CariDto Cari { get; set; } = new();
    public IReadOnlyList<CariAdresDto> Adresler { get; set; } = Array.Empty<CariAdresDto>();
    public IReadOnlyList<CariYetkiliDto> Yetkililer { get; set; } = Array.Empty<CariYetkiliDto>();
}

public sealed class CariOlusturDto
{
    public string CariKodu { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public string? VergiDairesi { get; set; }
    public string? VergiNumarasi { get; set; }
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class CariGuncelleDto
{
    public string CariKodu { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public string? VergiDairesi { get; set; }
    public string? VergiNumarasi { get; set; }
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public string? Aciklama { get; set; }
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
