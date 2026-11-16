namespace Aurix.Application.DTOs;

public sealed class BankaHesapListeDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class BankaHesapDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string BankaSubeAdi { get; set; } = string.Empty;
    public string BankaSubeKodu { get; set; } = string.Empty;
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string HesapNo { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class BankaHesapFiltreDto
{
    public string? Arama { get; set; }
    public int? SubeId { get; set; }
    public string? ParaBirimi { get; set; }
    public bool? AktifMi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class BankaHesapOlusturDto
{
    public int SubeId { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string? BankaSubeAdi { get; set; }
    public string? BankaSubeKodu { get; set; }
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string? HesapNo { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public string? Aciklama { get; set; }
}

public sealed class BankaHesapGuncelleDto
{
    public string BankaAdi { get; set; } = string.Empty;
    public string? BankaSubeAdi { get; set; }
    public string? BankaSubeKodu { get; set; }
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string? HesapNo { get; set; }
    public string? Aciklama { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class BankaHareketListeDto
{
    public int Id { get; set; }
    public int BankaHesapId { get; set; }
    public string? HesapAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal OncekiBakiye { get; set; }
    public decimal SonrakiBakiye { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
}

public sealed class BankaHareketDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int BankaHesapId { get; set; }
    public string? HesapAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal OncekiBakiye { get; set; }
    public decimal SonrakiBakiye { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class BankaHareketFiltreDto
{
    public int? BankaHesapId { get; set; }
    public int? SubeId { get; set; }
    public string? HareketTipi { get; set; }
    public int? CariId { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class BankaHareketOlusturDto
{
    public int BankaHesapId { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public DateTime HareketTarihi { get; set; }
    public int? CariId { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class BankaTransferDto
{
    public int KaynakHesapId { get; set; }
    public int HedefHesapId { get; set; }
    public decimal Tutar { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class BankaTransferSonucDto
{
    public BankaHareketDto CikisHareket { get; set; } = null!;
    public BankaHareketDto GirisHareket { get; set; } = null!;
}
