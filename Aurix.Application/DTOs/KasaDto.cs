namespace Aurix.Application.DTOs;

public sealed class KasaListeDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class KasaDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class KasaFiltreDto
{
    public string? Arama { get; set; }
    public int? SubeId { get; set; }
    public string? ParaBirimi { get; set; }
    public bool? AktifMi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class KasaOlusturDto
{
    public int SubeId { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = "TRY";
    public string? Aciklama { get; set; }
}

public sealed class KasaGuncelleDto
{
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class KasaHareketListeDto
{
    public int Id { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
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

public sealed class KasaHareketDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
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

public sealed class KasaHareketFiltreDto
{
    public int? KasaId { get; set; }
    public int? SubeId { get; set; }
    public string? HareketTipi { get; set; }
    public int? CariId { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class KasaHareketOlusturDto
{
    public int KasaId { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public DateTime HareketTarihi { get; set; }
    public int? CariId { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class KasaTransferDto
{
    public int KaynakKasaId { get; set; }
    public int HedefKasaId { get; set; }
    public decimal Tutar { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class KasaTransferSonucDto
{
    public KasaHareketDto CikisHareket { get; set; } = null!;
    public KasaHareketDto GirisHareket { get; set; } = null!;
}
