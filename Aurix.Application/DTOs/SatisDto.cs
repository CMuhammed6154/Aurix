namespace Aurix.Application.DTOs;

public sealed class SatisListeDto
{
    public int Id { get; set; }
    public string SatisNo { get; set; } = string.Empty;
    public DateTime SatisTarihi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
}

public sealed class SatisDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string SatisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime SatisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
    public IReadOnlyList<SatisKalemDto> Kalemler { get; set; } = [];
    public IReadOnlyList<SatisOdemeDto> Odemeler { get; set; } = [];
}

public sealed class SatisKalemDto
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
    public decimal? Maliyet { get; set; }
    public decimal? BrutKar { get; set; }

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

public sealed class SatisOdemeDto
{
    public int Id { get; set; }
    public string OdemeTipi { get; set; } = string.Empty;
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    /// <summary>Tahsilatın yansıdığı kasanın para birimi.</summary>
    public string KasaParaBirimi { get; set; } = string.Empty;
    /// <summary>Kasaya yansıyan tutar (KasaParaBirimi cinsinden).</summary>
    public decimal KasaTutari { get; set; }
    /// <summary>Dönüşümde kullanılan kur; para birimleri aynıysa null.</summary>
    public decimal? KurDegeri { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class SatisFiltreDto
{
    public string? Arama { get; set; }
    public string? SatisNo { get; set; }
    public int? CariId { get; set; }
    public int? SubeId { get; set; }
    public string? Durum { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class SatisKalemOlusturDto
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
    /// <summary>Taş maliyeti (birim, C6) — verilmezse 0.</summary>
    public decimal TasMaliyeti { get; set; }
    /// <summary>Diğer ek maliyet (birim, C6) — verilmezse 0.</summary>
    public decimal DigerMaliyet { get; set; }
}

public sealed class SatisOdemeOlusturDto
{
    public string OdemeTipi { get; set; } = "Nakit";
    public int KasaId { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class SatisOlusturDto
{
    public int SubeId { get; set; }
    public int? CariId { get; set; }
    public DateTime SatisTarihi { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public decimal IndirimTutari { get; set; }
    public string? Aciklama { get; set; }
    /// <summary>true ise kayıt sonrası hemen tamamlanır (stok+kasa).</summary>
    public bool Tamamla { get; set; }
    public List<SatisKalemOlusturDto> Kalemler { get; set; } = [];
    public List<SatisOdemeOlusturDto> Odemeler { get; set; } = [];
}

public sealed class SatisGuncelleDto
{
    public int? CariId { get; set; }
    public DateTime SatisTarihi { get; set; }
    public decimal IndirimTutari { get; set; }
    public string? Aciklama { get; set; }
    public List<SatisKalemOlusturDto> Kalemler { get; set; } = [];
    public List<SatisOdemeOlusturDto> Odemeler { get; set; } = [];
}
