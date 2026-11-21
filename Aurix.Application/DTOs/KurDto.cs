using Aurix.Domain.Entities;

namespace Aurix.Application.DTOs;

public sealed class KurDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string KurTuru { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string Kaynak { get; set; } = string.Empty;
    public int? AyarId { get; set; }
    public string? AyarAd { get; set; }
    public bool AktifMi { get; set; }
    public int? OlusturanKullaniciId { get; set; }
    public string? OlusturanKullaniciAd { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class KurListeDto
{
    public int Id { get; set; }
    public string KurTuru { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string Kaynak { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public string? OlusturanKullaniciAd { get; set; }
}

public sealed class KurOlusturDto
{
    public string KurTuru { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public DateTime Tarih { get; set; }
    public string? Kaynak { get; set; }
    public int? AyarId { get; set; }
}

/// <summary>Aynı kod için yeni revizyon (geçmiş bozulmaz; yeni satır).</summary>
public sealed class KurRevizyonDto
{
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public DateTime? Tarih { get; set; }
    public string? Ad { get; set; }
    public string? ParaBirimi { get; set; }
    public string? Kaynak { get; set; }
}

public sealed class KurFiltreDto
{
    public string? KurTuru { get; set; }
    public string? Kod { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public string? Kaynak { get; set; }
    public bool? AktifMi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class KurHasHesapIstekDto
{
    public decimal Gram { get; set; }
    /// <summary>0–1 saflık (Ayar.Milyem). Verilirse AyarSayisi yok sayılır.</summary>
    public decimal? Milyem { get; set; }
    /// <summary>Örn. 22 → 22/24. Milyem yoksa kullanılır.</summary>
    public decimal? AyarSayisi { get; set; }
    /// <summary>Opsiyonel: firma Ayar.Id → Milyem okunur.</summary>
    public int? AyarId { get; set; }
}

public sealed class KurHasHesapSonucDto
{
    public decimal Gram { get; set; }
    public decimal Milyem { get; set; }
    public decimal HasGram { get; set; }
}

/// <summary>
/// Ayar bazlı kuyumculuk fiyatlandırması (C2) — merkezi hesaplama motorunu (C1) kullanır.
/// Has kuru üzerinden ayar fiyatı + işçilik + taş/ek maliyet ile alış/satış fiyatını ayırır.
/// </summary>
public sealed class KurAyarFiyatHesapIstekDto
{
    public decimal Gram { get; set; }
    /// <summary>TRY/has gram alış kuru.</summary>
    public decimal HasKuruAlis { get; set; }
    /// <summary>TRY/has gram satış kuru.</summary>
    public decimal HasKuruSatis { get; set; }
    /// <summary>0–1 saflık (Ayar.Milyem). Verilirse AyarSayisi yok sayılır.</summary>
    public decimal? Milyem { get; set; }
    /// <summary>Örn. 8, 14, 18, 21, 22, 24 → ayarSayisi/24. Milyem yoksa kullanılır.</summary>
    public decimal? AyarSayisi { get; set; }
    /// <summary>Opsiyonel: firma Ayar.Id → Milyem okunur.</summary>
    public int? AyarId { get; set; }
    /// <summary>Verilirse (Sabit/GramBasi/Yuzde) IscilikTutari bu tip+IscilikDegeri'nden hesaplanır.</summary>
    public string? IscilikHesapTipi { get; set; }
    public decimal? IscilikDegeri { get; set; }
    /// <summary>Doğrudan işçilik tutarı — IscilikHesapTipi verilmezse kullanılır.</summary>
    public decimal IscilikTutari { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
}

public sealed class KurAyarFiyatHesapSonucDto
{
    public decimal Gram { get; set; }
    public decimal Milyem { get; set; }
    public decimal HasGram { get; set; }
    public decimal MetalAlisFiyati { get; set; }
    public decimal MetalSatisFiyati { get; set; }
    public decimal IscilikTutari { get; set; }
    public decimal TasVeDigerMaliyet { get; set; }
    public decimal AlisFiyati { get; set; }
    public decimal SatisFiyati { get; set; }
}

/// <summary>Liste satırı (repository join).</summary>
public sealed class KurSatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string KurTuru { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string Kaynak { get; set; } = string.Empty;
    public int? AyarId { get; set; }
    public string? AyarAd { get; set; }
    public bool AktifMi { get; set; }
    public int? OlusturanKullaniciId { get; set; }
    public string? OlusturanKullaniciAd { get; set; }
    public DateTime OlusturmaTarihi { get; set; }

    public static KurSatir FromEntity(Kur k) => new()
    {
        Id = k.Id,
        FirmaId = k.FirmaId,
        KurTuru = k.KurTuru,
        Kod = k.Kod,
        Ad = k.Ad,
        Alis = k.Alis,
        Satis = k.Satis,
        ParaBirimi = k.ParaBirimi,
        Tarih = k.Tarih,
        Kaynak = k.Kaynak,
        AyarId = k.AyarId,
        AktifMi = k.AktifMi,
        OlusturanKullaniciId = k.OlusturanKullaniciId,
        OlusturmaTarihi = k.OlusturmaTarihi
    };
}
