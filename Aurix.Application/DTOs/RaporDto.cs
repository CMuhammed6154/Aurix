namespace Aurix.Application.DTOs;

/// <summary>Ortak rapor filtreleri (query).</summary>
public sealed class RaporFiltreDto
{
    /// <summary>Bugun | Dun | BuHafta | BuAy | GecenAy | Ozel</summary>
    public string? Donem { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int? SubeId { get; set; }
    public int? CariId { get; set; }
    public int? KullaniciId { get; set; }
    public int? KasaId { get; set; }
    public int? UrunId { get; set; }
    public string? Durum { get; set; }
    public string? ParaBirimi { get; set; }
    public string? HareketTipi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class RaporOzetDto
{
    public decimal BugunSatisToplam { get; set; }
    public int BugunSatisAdet { get; set; }
    public decimal BugunAlisToplam { get; set; }
    public int BugunAlisAdet { get; set; }
    public decimal BugunTahsilat { get; set; }
    public decimal BugunOdeme { get; set; }
    public decimal KasaToplamBakiye { get; set; }
    public int CariSayisi { get; set; }
    public int UrunSayisi { get; set; }
    public int SifirStokluUrunSayisi { get; set; }
    public int AcikTamirSayisi { get; set; }
    public IReadOnlyList<RaporGunlukSeriDto> Son7GunSatis { get; set; } = [];
    public IReadOnlyList<RaporGunlukSeriDto> Son7GunAlis { get; set; } = [];
}

public sealed class RaporGunlukSeriDto
{
    public DateTime Tarih { get; set; }
    public decimal Tutar { get; set; }
    public int Adet { get; set; }
}

public sealed class RaporBelgeOzetDto
{
    public int BelgeSayisi { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal IndirimToplami { get; set; }
    public decimal NetToplam { get; set; }
    public decimal OrtalamaTutar { get; set; }
}

public sealed class RaporBelgeSatirDto
{
    public int Id { get; set; }
    public string BelgeNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public int? KullaniciId { get; set; }
    public string? KullaniciAdi { get; set; }
    public decimal GenelToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
}

public sealed class RaporBelgeSonucDto
{
    public RaporBelgeOzetDto Ozet { get; set; } = new();
    public SayfalamaYanit<RaporBelgeSatirDto> Liste { get; set; } = new();
    public IReadOnlyList<RaporGunlukSeriDto> GunlukSeri { get; set; } = [];
}

public sealed class RaporKasaOzetDto
{
    public decimal AcilisBakiyesi { get; set; }
    public decimal ToplamGiris { get; set; }
    public decimal ToplamCikis { get; set; }
    public decimal NetHareket { get; set; }
    public decimal KapanisBakiyesi { get; set; }
}

public sealed class RaporKasaHareketSatirDto
{
    public int Id { get; set; }
    public DateTime HareketTarihi { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal Tutar { get; set; }
    public decimal? OncekiBakiye { get; set; }
    public decimal? SonrakiBakiye { get; set; }
    public string? KaynakTipi { get; set; }
    public int? KaynakId { get; set; }
    public string? KullaniciAdi { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
}

public sealed class RaporKasaSonucDto
{
    public RaporKasaOzetDto Ozet { get; set; } = new();
    public SayfalamaYanit<RaporKasaHareketSatirDto> Liste { get; set; } = new();
    public IReadOnlyList<RaporGunlukSeriDto> GunlukGiris { get; set; } = [];
    public IReadOnlyList<RaporGunlukSeriDto> GunlukCikis { get; set; } = [];
}

public sealed class RaporStokDurumSatirDto
{
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public string? AyarAd { get; set; }
    /// <summary>Ağırlıklı ortalama birim maliyet (TRY/adet, C-18).</summary>
    public decimal BirimMaliyet { get; set; }
    /// <summary>Stok değeri = Miktar × BirimMaliyet (TRY, C-18).</summary>
    public decimal StokDegeri { get; set; }
}

public sealed class RaporStokHareketSatirDto
{
    public int Id { get; set; }
    public DateTime HareketTarihi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public bool GirisMi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public string? KaynakTipi { get; set; }
    public int? KaynakId { get; set; }
}

public sealed class RaporCariOzetSatirDto
{
    public int CariId { get; set; }
    public string? CariNo { get; set; }
    public string? CariAdi { get; set; }
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public decimal Bakiye { get; set; }
    public decimal Tahsilat { get; set; }
    public decimal Odeme { get; set; }
}

public sealed class RaporCariHareketSatirDto
{
    public int Id { get; set; }
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public decimal Bakiye { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
}

public sealed class RaporUrunSatirDto
{
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal SatisMiktari { get; set; }
    public decimal SatisToplami { get; set; }
    public int SatisSayisi { get; set; }
    /// <summary>Satılan malın toplam maliyeti (COGS, TRY, C-18) — maliyeti bilinmeyen kalemler hariçtir.</summary>
    public decimal ToplamMaliyet { get; set; }
    /// <summary>Toplam brüt kâr (TRY, C-18) — maliyeti bilinmeyen kalemler hariçtir.</summary>
    public decimal BrutKar { get; set; }
}

public sealed class RaporTamirOzetDto
{
    public int AcikSayisi { get; set; }
    public int TamamlananSayisi { get; set; }
    public int TeslimEdilenSayisi { get; set; }
    public int IptalSayisi { get; set; }
    public int ToplamSayisi { get; set; }
}

public sealed class RaporTamirSatirDto
{
    public int Id { get; set; }
    public string TamirNo { get; set; } = string.Empty;
    public DateTime KabulTarihi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public decimal? MusteriFiyati { get; set; }
}
