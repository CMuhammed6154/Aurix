namespace Aurix.Application.DTOs;

/// <summary>Ürün liste satırı.</summary>
public sealed class UrunListeDto
{
    public int Id { get; set; }
    public string UrunNo { get; set; } = string.Empty;
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunTipi { get; set; } = string.Empty;
    public int? UrunGrubuId { get; set; }
    public string? UrunGrubuAdi { get; set; }
    public int? MadenId { get; set; }
    public string? MadenAdi { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Gram { get; set; }
    public string? AnaBarkod { get; set; }
    public bool AktifMi { get; set; }
}

/// <summary>Ürün kart özeti / form çıktısı.</summary>
public sealed class UrunDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string UrunNo { get; set; } = string.Empty;
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunTipi { get; set; } = string.Empty;
    public int? UrunGrubuId { get; set; }
    public string? UrunGrubuAdi { get; set; }
    public int? MarkaId { get; set; }
    public string? MarkaAdi { get; set; }
    public int? BirimId { get; set; }
    public string? BirimAdi { get; set; }
    public int? MadenId { get; set; }
    public string? MadenAdi { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public string IscilikTuru { get; set; } = string.Empty;
    public decimal? IscilikTutari { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string MuhasebeKodu { get; set; } = string.Empty;
    public string DisSistemId { get; set; } = string.Empty;
    public string EntegrasyonDurumu { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

/// <summary>Ürün detay — kart + barkodlar + taşlar + sertifikalar.</summary>
public sealed class UrunDetayDto
{
    public UrunDto Urun { get; set; } = new();
    public IReadOnlyList<UrunBarkodDto> Barkodlar { get; set; } = Array.Empty<UrunBarkodDto>();
    public IReadOnlyList<UrunTasDto> Taslar { get; set; } = Array.Empty<UrunTasDto>();
    public IReadOnlyList<UrunSertifikaDto> Sertifikalar { get; set; } = Array.Empty<UrunSertifikaDto>();
}

/// <summary>Liste filtreleri (API query eşlemesi için).</summary>
public sealed class UrunFiltreDto
{
    public string? Arama { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunTipi { get; set; }
    public int? UrunGrubuId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }
    public bool? AktifMi { get; set; } = true;
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

/// <summary>Ürün oluşturma. UrunNo istemciden gelmez — sistem üretir.</summary>
public sealed class UrunOlusturDto
{
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunTipi { get; set; } = string.Empty;
    public int? UrunGrubuId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public string? IscilikTuru { get; set; }
    public decimal? IscilikTutari { get; set; }
    public string? Aciklama { get; set; }
    public string? MuhasebeKodu { get; set; }
    public string? DisSistemId { get; set; }
    public string? EntegrasyonDurumu { get; set; }
    public IReadOnlyList<UrunBarkodOlusturDto>? Barkodlar { get; set; }
    public IReadOnlyList<UrunTasOlusturDto>? Taslar { get; set; }
    public IReadOnlyList<UrunSertifikaOlusturDto>? Sertifikalar { get; set; }
}

/// <summary>Ürün güncelleme. UrunNo değiştirilemez.</summary>
public sealed class UrunGuncelleDto
{
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunTipi { get; set; } = string.Empty;
    public int? UrunGrubuId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public string? IscilikTuru { get; set; }
    public decimal? IscilikTutari { get; set; }
    public string? Aciklama { get; set; }
    public string? MuhasebeKodu { get; set; }
    public string? DisSistemId { get; set; }
    public string? EntegrasyonDurumu { get; set; }
    /// <summary>Verilirse barkod listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunBarkodOlusturDto>? Barkodlar { get; set; }
    /// <summary>Verilirse taş listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunTasOlusturDto>? Taslar { get; set; }
    /// <summary>Verilirse sertifika listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunSertifikaOlusturDto>? Sertifikalar { get; set; }
}

public sealed class UrunAktifPasifDto
{
    public bool AktifMi { get; set; }
}

public sealed class UrunBarkodDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string Barkod { get; set; } = string.Empty;
    public string BarkodTipi { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class UrunBarkodOlusturDto
{
    public string Barkod { get; set; } = string.Empty;
    public string? BarkodTipi { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class UrunTasDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public int TasId { get; set; }
    public string? TasAdi { get; set; }
    public int Adet { get; set; }
    public decimal? Karat { get; set; }
    public string Renk { get; set; } = string.Empty;
    public string Berraklik { get; set; } = string.Empty;
    public string Kesim { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class UrunTasOlusturDto
{
    public int TasId { get; set; }
    public int Adet { get; set; } = 1;
    public decimal? Karat { get; set; }
    public string? Renk { get; set; }
    public string? Berraklik { get; set; }
    public string? Kesim { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class UrunSertifikaDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string SertifikaNo { get; set; } = string.Empty;
    public string SertifikaTuru { get; set; } = string.Empty;
    public string SertifikaKurumu { get; set; } = string.Empty;
    public DateTime? SertifikaTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public Guid? DosyaId { get; set; }
    public string BelgeAdi { get; set; } = string.Empty;
    /// <summary>Merkez dosya indirme yolu (DosyaId varsa).</summary>
    public string? BelgeUrl { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class UrunSertifikaOlusturDto
{
    public string SertifikaNo { get; set; } = string.Empty;
    public string? SertifikaTuru { get; set; }
    public string? SertifikaKurumu { get; set; }
    public DateTime? SertifikaTarihi { get; set; }
    public string? Aciklama { get; set; }
    public Guid? DosyaId { get; set; }
    public string? BelgeAdi { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class UrunSertifikaGuncelleDto
{
    public string SertifikaNo { get; set; } = string.Empty;
    public string? SertifikaTuru { get; set; }
    public string? SertifikaKurumu { get; set; }
    public DateTime? SertifikaTarihi { get; set; }
    public string? Aciklama { get; set; }
    public Guid? DosyaId { get; set; }
    public string? BelgeAdi { get; set; }
    /// <summary>false ise mevcut dosya referansı korunur.</summary>
    public bool DosyaGuncelle { get; set; } = true;
}

public sealed class UrunGrubuDto
{
    public int Id { get; set; }
    public int? UstGrupId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public int SiraNo { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class MadenDto
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

public sealed class AyarDto
{
    public int Id { get; set; }
    public int MadenId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal? Milyem { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class BirimDto
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

public sealed class MarkaDto
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

public sealed class MarkaOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
}

public sealed class MarkaGuncelleDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class UrunGrubuOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
    public int? UstGrupId { get; set; }
    public int SiraNo { get; set; }
}

public sealed class UrunGrubuGuncelleDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
    public int? UstGrupId { get; set; }
    public int? SiraNo { get; set; }
    public bool AktifMi { get; set; } = true;
}

public sealed class TasTanimDto
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}
