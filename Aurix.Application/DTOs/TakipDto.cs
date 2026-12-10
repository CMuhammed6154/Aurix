namespace Aurix.Application.DTOs;

// ---------------- Çek / Senet ----------------

public static class CekSenetSabitleri
{
    public const string Cek = "Cek";
    public const string Senet = "Senet";
    public const string Alinan = "Alinan";
    public const string Verilen = "Verilen";

    public const string Beklemede = "Beklemede";
    public const string Tamamlandi = "Tamamlandi";
    public const string Karsiliksiz = "Karsiliksiz";
    public const string Iptal = "Iptal";
}

public sealed class CekSenetDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string Tur { get; set; } = string.Empty;
    public string Yon { get; set; } = string.Empty;
    public string BelgeNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public DateTime DuzenlemeTarihi { get; set; }
    public DateTime VadeTarihi { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Vadeye kalan gün (negatif = vadesi geçmiş).</summary>
    public int KalanGun { get; set; }
}

public sealed class CekSenetOlusturDto
{
    public string Tur { get; set; } = string.Empty;
    public string Yon { get; set; } = string.Empty;
    public string? BelgeNo { get; set; }
    public int? CariId { get; set; }
    public decimal Tutar { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? DuzenlemeTarihi { get; set; }
    public DateTime VadeTarihi { get; set; }
    public string? BankaAdi { get; set; }
    public string? Aciklama { get; set; }
}

/// <summary>Toplam tutarı eşit aylık vadelere bölen çek/senet taksit planı isteği.</summary>
public sealed class CekSenetTaksitPlaniDto
{
    public string Tur { get; set; } = string.Empty;
    public string Yon { get; set; } = string.Empty;
    public string? BelgeNoOnEki { get; set; }
    public int? CariId { get; set; }
    public decimal ToplamTutar { get; set; }
    public string? ParaBirimi { get; set; }
    public int TaksitSayisi { get; set; }
    public DateTime IlkVadeTarihi { get; set; }
    /// <summary>Taksitler arası ay sayısı (varsayılan 1).</summary>
    public int AralikAy { get; set; } = 1;
    public DateTime? DuzenlemeTarihi { get; set; }
    public string? BankaAdi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class CekSenetDurumDto
{
    /// <summary>Tamamlandi (tahsil edildi / ödendi), Karsiliksiz veya Iptal.</summary>
    public string Durum { get; set; } = string.Empty;
    /// <summary>Tamamlandı durumunda kasa hareketi oluşturulacaksa kasa.</summary>
    public int? KasaId { get; set; }
}

// ---------------- Sipariş / Emanet ----------------

public static class SiparisEmanetSabitleri
{
    public const string Siparis = "Siparis";
    public const string Emanet = "Emanet";
    public const string Acik = "Acik";
    public const string Teslim = "Teslim";
    public const string Iptal = "Iptal";
}

public sealed class SiparisEmanetDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string Tur { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string UrunAciklama { get; set; } = string.Empty;
    public decimal? Gram { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal Kapora { get; set; }
    public decimal Kalan { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public DateTime? TeslimTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class SiparisEmanetOlusturDto
{
    public string Tur { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? UrunAciklama { get; set; }
    public decimal? Gram { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal Kapora { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? TeslimTarihi { get; set; }
    public string? Aciklama { get; set; }
    /// <summary>Kapora alındıysa tahsilatın yazılacağı kasa (opsiyonel).</summary>
    public int? KasaId { get; set; }
}

public sealed class SiparisEmanetDurumDto
{
    /// <summary>Teslim veya Iptal.</summary>
    public string Durum { get; set; } = string.Empty;
}

// ---------------- Stok Sayımı ----------------

public static class StokSayimSabitleri
{
    public const string Acik = "Acik";
    public const string Tamamlandi = "Tamamlandi";
    public const string Iptal = "Iptal";
}

public sealed class StokSayimListeDto
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public DateTime SayimTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public int KalemSayisi { get; set; }
    public int FarkliKalemSayisi { get; set; }
}

public sealed class StokSayimKalemDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal SistemMiktari { get; set; }
    public decimal? SayilanMiktar { get; set; }
    /// <summary>Sayılan − Sistem; sayılmamışsa null.</summary>
    public decimal? Fark { get; set; }
}

public sealed class StokSayimDetayDto
{
    public StokSayimListeDto Sayim { get; set; } = new();
    public List<StokSayimKalemDto> Kalemler { get; set; } = new();
}

public sealed class StokSayimOlusturDto
{
    public DateTime? SayimTarihi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class StokSayimKalemGirisDto
{
    public int UrunId { get; set; }
    public decimal? SayilanMiktar { get; set; }
}

public sealed class StokSayimKalemGuncelleDto
{
    public List<StokSayimKalemGirisDto> Kalemler { get; set; } = new();
}
