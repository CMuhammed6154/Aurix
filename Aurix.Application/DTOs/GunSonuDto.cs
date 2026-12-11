namespace Aurix.Application.DTOs;

public sealed class GunSonuKasaDto
{
    public int KasaId { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = "TRY";
    public decimal AcilisBakiye { get; set; }
    public decimal Giris { get; set; }
    public decimal Cikis { get; set; }
    public decimal SistemBakiye { get; set; }
    public decimal? SayilanTutar { get; set; }
    public decimal? Fark { get; set; }
}

public sealed class GunSonuDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public DateTime Tarih { get; set; }
    public string Durum { get; set; } = "Kapali";
    public string Aciklama { get; set; } = string.Empty;
    public DateTime KapanisTarihi { get; set; }
    public int KapatanKullaniciId { get; set; }
    public List<GunSonuKasaDto> Kasalar { get; set; } = new();
}

public sealed class GunSonuSatirGirisDto
{
    public int KasaId { get; set; }
    public decimal SayilanTutar { get; set; }
}

public sealed class GunSonuKaydetDto
{
    public DateTime Tarih { get; set; }
    public string? Aciklama { get; set; }
    public List<GunSonuSatirGirisDto> Satirlar { get; set; } = new();
}
