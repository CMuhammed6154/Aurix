namespace Aurix.Application.DTOs;

public sealed class AlisListeDto
{
    public int Id { get; set; }
    public string AlisNo { get; set; } = string.Empty;
    public DateTime AlisTarihi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public string AlisTuru { get; set; } = "Normal";
    public string HurdaSahibiAdi { get; set; } = string.Empty;
}

public sealed class AlisDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string AlisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime AlisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
    /// <summary>Normal | Hurda.</summary>
    public string AlisTuru { get; set; } = "Normal";
    public string HurdaSahibiAdi { get; set; } = string.Empty;
    public string HurdaSahibiKimlikNo { get; set; } = string.Empty;
    public string HurdaSahibiTelefon { get; set; } = string.Empty;
    public IReadOnlyList<AlisKalemDto> Kalemler { get; set; } = [];
    public IReadOnlyList<AlisOdemeDto> Odemeler { get; set; } = [];
}

public sealed class AlisKalemDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal? KdvOrani { get; set; }
    public decimal IscilikTutari { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }

    // ---- C6: belgeye özel hesaplama anlık görüntüsü (yalnızca görüntüleme; sunucu hesaplar) ----
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Milyem { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal? TasGram { get; set; }
    public decimal? FireMiktari { get; set; }
    public decimal? AltinKuru { get; set; }
    public decimal? DovizKuru { get; set; }
}

public sealed class AlisOdemeDto
{
    public int Id { get; set; }
    public string OdemeTipi { get; set; } = string.Empty;
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    /// <summary>Ödemenin yansıdığı kasanın para birimi.</summary>
    public string KasaParaBirimi { get; set; } = string.Empty;
    /// <summary>Kasadan çıkan tutar (KasaParaBirimi cinsinden).</summary>
    public decimal KasaTutari { get; set; }
    /// <summary>Dönüşümde kullanılan kur; para birimleri aynıysa null.</summary>
    public decimal? KurDegeri { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class AlisFiltreDto
{
    public string? Arama { get; set; }
    public string? AlisNo { get; set; }
    public int? CariId { get; set; }
    public int? SubeId { get; set; }
    public string? Durum { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class AlisKalemOlusturDto
{
    public int UrunId { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal? KdvOrani { get; set; }
    /// <summary>Verilmezse ürün kartındaki işçilik tutarı kullanılır (kaleme sabitlenir).</summary>
    public decimal? IscilikTutari { get; set; }
    /// <summary>
    /// Verilirse (Sabit/GramBasi/Yuzde — C1) IscilikTutari bu tip+IscilikDegeri'nden merkezi
    /// motorla hesaplanır ve IscilikTutari alanı varsa göz ardı edilir.
    /// </summary>
    public string? IscilikHesapTipi { get; set; }
    /// <summary>IscilikHesapTipi ile birlikte kullanılır: Sabit→TRY, GramBasi→TRY/gram, Yuzde→%.</summary>
    public decimal? IscilikDegeri { get; set; }
    /// <summary>Taş maliyeti (birim, C-18) — verilmezse 0.</summary>
    public decimal TasMaliyeti { get; set; }
    /// <summary>Diğer ek maliyet (birim, C-18) — verilmezse 0.</summary>
    public decimal DigerMaliyet { get; set; }
}

public sealed class AlisOdemeOlusturDto
{
    public string OdemeTipi { get; set; } = "Nakit";
    public int KasaId { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class AlisOlusturDto
{
    public int SubeId { get; set; }
    public int? CariId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public decimal IndirimTutari { get; set; }
    public string? Aciklama { get; set; }
    /// <summary>true ise kayıt sonrası hemen tamamlanır (stok+kasa).</summary>
    public bool Tamamla { get; set; }
    /// <summary>Normal (tedarikçi) | Hurda (müşteriden hurda alımı; cari opsiyonel, kimlik zorunlu).</summary>
    public string AlisTuru { get; set; } = "Normal";
    public string? HurdaSahibiAdi { get; set; }
    public string? HurdaSahibiKimlikNo { get; set; }
    public string? HurdaSahibiTelefon { get; set; }
    public List<AlisKalemOlusturDto> Kalemler { get; set; } = [];
    public List<AlisOdemeOlusturDto> Odemeler { get; set; } = [];
}

public sealed class AlisGuncelleDto
{
    public int? CariId { get; set; }
    public string? HurdaSahibiAdi { get; set; }
    public string? HurdaSahibiKimlikNo { get; set; }
    public string? HurdaSahibiTelefon { get; set; }
    public DateTime AlisTarihi { get; set; }
    public decimal IndirimTutari { get; set; }
    public string? Aciklama { get; set; }
    public List<AlisKalemOlusturDto> Kalemler { get; set; } = [];
    public List<AlisOdemeOlusturDto> Odemeler { get; set; } = [];
}
