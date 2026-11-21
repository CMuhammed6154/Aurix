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
    public int? KategoriId { get; set; }
    public string? KategoriAdi { get; set; }
    public int? MadenId { get; set; }
    public string? MadenAdi { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Gram { get; set; }
    public decimal? IscilikTutari { get; set; }
    public string? AnaBarkod { get; set; }
    public int? AnaUrunId { get; set; }
    public string? VaryantEtiketi { get; set; }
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
    public int? KategoriId { get; set; }
    public string? KategoriAdi { get; set; }
    public int? MarkaId { get; set; }
    public string? MarkaAdi { get; set; }
    public int? BirimId { get; set; }
    public string? BirimAdi { get; set; }
    public int? MadenId { get; set; }
    public string? MadenAdi { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public string Model { get; set; } = string.Empty;
    public string Koleksiyon { get; set; } = string.Empty;
    public string Uretici { get; set; } = string.Empty;
    public Guid? GorselDosyaId { get; set; }
    public string? GorselAdi { get; set; }
    /// <summary>Merkez dosya indirme yolu (GorselDosyaId varsa).</summary>
    public string? GorselUrl { get; set; }
    public int? AnaUrunId { get; set; }
    public string? AnaUrunNo { get; set; }
    public string? AnaUrunAdi { get; set; }
    public string VaryantEtiketi { get; set; } = string.Empty;
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal? TasGram { get; set; }
    public decimal? DigerBilesenGram { get; set; }
    public string IscilikTuru { get; set; } = string.Empty;
    public decimal? IscilikTutari { get; set; }
    public string FireHesapTipi { get; set; } = string.Empty;
    public decimal? FireDegeri { get; set; }
    public string FireAsamasi { get; set; } = string.Empty;
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    public string SatisFiyatiTipi { get; set; } = string.Empty;
    public decimal? SatisFiyatiDegeri { get; set; }
    public decimal? GuncelSatisFiyati { get; set; }
    public decimal? GuncelMaliyet { get; set; }
    public DateTime? FiyatGuncellemeTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

/// <summary>Ürün detay — kart + barkodlar + taşlar + bileşenler + sertifikalar + varyantlar.</summary>
public sealed class UrunDetayDto
{
    public UrunDto Urun { get; set; } = new();
    public IReadOnlyList<UrunBarkodDto> Barkodlar { get; set; } = Array.Empty<UrunBarkodDto>();
    public IReadOnlyList<UrunTasDto> Taslar { get; set; } = Array.Empty<UrunTasDto>();
    public IReadOnlyList<UrunBilesenDto> Bilesenler { get; set; } = Array.Empty<UrunBilesenDto>();
    public IReadOnlyList<UrunSertifikaDto> Sertifikalar { get; set; } = Array.Empty<UrunSertifikaDto>();
    /// <summary>Bu ürün bir ana ürünse bağlı varyantları (C9).</summary>
    public IReadOnlyList<UrunListeDto> Varyantlar { get; set; } = Array.Empty<UrunListeDto>();
}

/// <summary>Liste filtreleri (API query eşlemesi için).</summary>
public sealed class UrunFiltreDto
{
    public string? Arama { get; set; }
    public string? UrunNo { get; set; }
    public string? Barkod { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunTipi { get; set; }
    public int? UrunGrubuId { get; set; }
    public int? KategoriId { get; set; }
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
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }
    public decimal? Gram { get; set; }
    /// <summary>Has gram istemciden alınmaz — sunucu Gram × Ayar.Milyem'den üretir.</summary>
    public string? IscilikTuru { get; set; }
    public decimal? IscilikTutari { get; set; }
    /// <summary>Verilirse brüt/net ayrımı izlenir: Gram = Brüt − TaşGram (taşlardan) − DigerBilesenGram.</summary>
    public decimal? BrutGram { get; set; }
    public decimal DigerBilesenGram { get; set; }
    /// <summary>Yok/Yuzde/GramBazli/Islem — verilmezse Yok (fire takibi yapılmaz).</summary>
    public string? FireHesapTipi { get; set; }
    public decimal? FireDegeri { get; set; }
    /// <summary>Yok/Alis/Uretim/Stok/Maliyet/Satis — FireHesapTipi Yok değilse zorunludur.</summary>
    public string? FireAsamasi { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    /// <summary>Otomatik/Sabit/MaliyetYuzdeKar/MaliyetSabitKar — verilmezse Sabit.</summary>
    public string? SatisFiyatiTipi { get; set; }
    /// <summary>Tipe göre: Sabit→sabit fiyat, MaliyetYuzdeKar→kâr oranı (%), MaliyetSabitKar→kâr tutarı (TRY).</summary>
    public decimal? SatisFiyatiDegeri { get; set; }
    public string? Aciklama { get; set; }
    public string? Model { get; set; }
    public string? Koleksiyon { get; set; }
    public string? Uretici { get; set; }
    public Guid? GorselDosyaId { get; set; }
    public string? GorselAdi { get; set; }
    /// <summary>Bu ürün bir varyantsa bağlı olduğu ana ürün (C9) — kendiliğinden bağımsız stok kodu/barkoda sahiptir.</summary>
    public int? AnaUrunId { get; set; }
    public string? VaryantEtiketi { get; set; }
    public IReadOnlyList<UrunBarkodOlusturDto>? Barkodlar { get; set; }
    public IReadOnlyList<UrunTasOlusturDto>? Taslar { get; set; }
    public IReadOnlyList<UrunBilesenOlusturDto>? Bilesenler { get; set; }
    public IReadOnlyList<UrunSertifikaOlusturDto>? Sertifikalar { get; set; }
}

/// <summary>Ürün güncelleme. UrunNo değiştirilemez.</summary>
public sealed class UrunGuncelleDto
{
    public string UrunAdi { get; set; } = string.Empty;
    public string UrunTipi { get; set; } = string.Empty;
    public int? UrunGrubuId { get; set; }
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }
    public decimal? Gram { get; set; }
    /// <summary>Has gram istemciden alınmaz — sunucu Gram × Ayar.Milyem'den üretir.</summary>
    public string? IscilikTuru { get; set; }
    public decimal? IscilikTutari { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal DigerBilesenGram { get; set; }
    public string? FireHesapTipi { get; set; }
    public decimal? FireDegeri { get; set; }
    public string? FireAsamasi { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    public string? SatisFiyatiTipi { get; set; }
    public decimal? SatisFiyatiDegeri { get; set; }
    public string? Aciklama { get; set; }
    public string? Model { get; set; }
    public string? Koleksiyon { get; set; }
    public string? Uretici { get; set; }
    public Guid? GorselDosyaId { get; set; }
    public string? GorselAdi { get; set; }
    public int? AnaUrunId { get; set; }
    public string? VaryantEtiketi { get; set; }
    /// <summary>Verilirse barkod listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunBarkodOlusturDto>? Barkodlar { get; set; }
    /// <summary>Verilirse taş listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunTasOlusturDto>? Taslar { get; set; }
    /// <summary>Verilirse bileşen listesi transaction içinde değiştirilir.</summary>
    public IReadOnlyList<UrunBilesenOlusturDto>? Bilesenler { get; set; }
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
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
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
    public decimal? BirimMaliyet { get; set; }
}

/// <summary>Ürünün taş dışı bileşeni — altın dışı metal / diğer malzeme (C9).</summary>
public sealed class UrunBilesenDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string BilesenTuru { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal? Agirlik { get; set; }
    public int Adet { get; set; }
    public int? BirimId { get; set; }
    public string? BirimAdi { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class UrunBilesenOlusturDto
{
    public string BilesenTuru { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal? Agirlik { get; set; }
    public int Adet { get; set; } = 1;
    public int? BirimId { get; set; }
    public decimal? BirimMaliyet { get; set; }
}

public sealed class UrunBilesenGuncelleDto
{
    public string BilesenTuru { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal? Agirlik { get; set; }
    public int Adet { get; set; } = 1;
    public int? BirimId { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public bool AktifMi { get; set; } = true;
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
    public string Aciklama { get; set; } = string.Empty;
    public bool VarsayilanMi { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class AyarOlusturDto
{
    public int MadenId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    /// <summary>0–1 arası saflık (örn. 14 ayar = 0.585).</summary>
    public decimal? Milyem { get; set; }
    public string? Aciklama { get; set; }
    public bool VarsayilanMi { get; set; }
}

public sealed class AyarGuncelleDto
{
    public int MadenId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal? Milyem { get; set; }
    public string? Aciklama { get; set; }
    public bool VarsayilanMi { get; set; }
    public bool AktifMi { get; set; } = true;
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

/// <summary>
/// Ürün maliyet + satış fiyatı + kârlılık önizlemesi (C3) — merkezi hesaplama motorunu (C1/C2)
/// kullanır. Hiçbir kalıcı yazma yapmaz; salt hesaplama sonucu.
/// </summary>
public sealed class UrunMaliyetFiyatDto
{
    public int UrunId { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal? TasGram { get; set; }
    public decimal? DigerBilesenGram { get; set; }
    public decimal? Gram { get; set; }
    public decimal? Milyem { get; set; }
    public decimal? HasGram { get; set; }
    public decimal? HasKuruAlis { get; set; }
    public decimal? HasKuruSatis { get; set; }
    public decimal AltinMaliyeti { get; set; }
    public decimal IscilikMaliyeti { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    public decimal FireMiktariGram { get; set; }
    public decimal FireMaliyeti { get; set; }
    public decimal ToplamMaliyet { get; set; }
    public string SatisFiyatiTipi { get; set; } = string.Empty;
    public decimal SatisFiyati { get; set; }
    public decimal BrutKar { get; set; }
    public decimal KarMarjiYuzde { get; set; }
    public decimal KarOraniYuzde { get; set; }
}

/// <summary>Ürün fiyatını (ve/veya tipini) manuel günceller — kullanıcı onayı burada verilmiş olur.</summary>
public sealed class UrunFiyatGuncelleDto
{
    public string SatisFiyatiTipi { get; set; } = string.Empty;
    public decimal? SatisFiyatiDegeri { get; set; }
}

public sealed class UrunFiyatGecmisiDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string SatisFiyatiTipi { get; set; } = string.Empty;
    public decimal? EskiMaliyet { get; set; }
    public decimal? YeniMaliyet { get; set; }
    public decimal? EskiSatisFiyati { get; set; }
    public decimal? YeniSatisFiyati { get; set; }
    public string Kaynak { get; set; } = string.Empty;
    public int? OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class UrunTopluFiyatGuncelleSonucDto
{
    public int GuncellenenSayisi { get; set; }
    public int AtlananSayisi { get; set; }
    public int HataliSayisi { get; set; }
}
