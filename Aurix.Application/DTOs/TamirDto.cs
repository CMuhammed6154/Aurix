namespace Aurix.Application.DTOs;

public sealed class TamirListeDto
{
    public int Id { get; set; }
    public string TamirNo { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public DateTime KabulTarihi { get; set; }
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public sealed class TamirDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string TamirNo { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string? CariKodu { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunTipi { get; set; }
    public string? MadenAdi { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Gram { get; set; }
    public DateTime KabulTarihi { get; set; }
    public string TeslimAlmaAciklamasi { get; set; } = string.Empty;
    public string YapilacakIslem { get; set; } = string.Empty;
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string Durum { get; set; } = string.Empty;
    public DateTime? TeslimTarihi { get; set; }
    public string TeslimAciklamasi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class TamirFiltreDto
{
    public string? Arama { get; set; }
    public string? Durum { get; set; }
    public int? SubeId { get; set; }
    public int? CariId { get; set; }
    public DateTime? KabulBaslangic { get; set; }
    public DateTime? KabulBitis { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class TamirOlusturDto
{
    public int CariId { get; set; }
    public int UrunId { get; set; }
    public int SubeId { get; set; }
    public DateTime KabulTarihi { get; set; }
    public string? TeslimAlmaAciklamasi { get; set; }
    public string? YapilacakIslem { get; set; }
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class TamirGuncelleDto
{
    public DateTime KabulTarihi { get; set; }
    public string? TeslimAlmaAciklamasi { get; set; }
    public string? YapilacakIslem { get; set; }
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class TamirDurumGuncelleDto
{
    public string Durum { get; set; } = string.Empty;
}

public sealed class TamirTeslimDto
{
    public DateTime TeslimTarihi { get; set; }
    public string? TeslimAciklamasi { get; set; }
}
