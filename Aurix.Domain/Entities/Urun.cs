using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — ürün kartı (kuyumcu ERP).
/// Firma bazlıdır; şubeye ait değildir. UrunNo sistem tarafından üretilir.
/// Şube stok bakiyesi <c>Stok</c> tablosunda UrunId ile tutulur.
/// </summary>
public class Urun : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    /// <summary>Sistem üretimi — örn. UR000001. Kullanıcı değiştirmez.</summary>
    public string UrunNo { get; set; } = string.Empty;
    public string UrunAdi { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="UrunTipleri"/>.</summary>
    public string UrunTipi { get; set; } = UrunTipleri.Taki;

    public int? UrunGrubuId { get; set; }
    /// <summary>Üst düzey kategori — aynı <see cref="UrunGrubu"/> ağacının kök (UstGrupId=NULL) düğümü (C9).</summary>
    public int? KategoriId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }

    public string Model { get; set; } = string.Empty;
    public string Koleksiyon { get; set; } = string.Empty;
    public string Uretici { get; set; } = string.Empty;

    /// <summary>Ürün görseli — Merkez DosyaBilgisi kaydına referans (C9, UrunSertifika ile aynı desen).</summary>
    public Guid? GorselDosyaId { get; set; }
    public string? GorselAdi { get; set; }

    /// <summary>
    /// Bu ürün bir varyantsa bağlı olduğu ana ürün — varyant, bağımsız stok kodu/barkodu olan
    /// tam bir <see cref="Urun"/> kaydıdır (C9). Ana ürünlerde null.
    /// </summary>
    public int? AnaUrunId { get; set; }
    /// <summary>Varyantı tanımlayan kısa etiket (örn. "22 Ayar / 5 gr", "Kırmızı Taş") — C9.</summary>
    public string VaryantEtiketi { get; set; } = string.Empty;

    /// <summary>
    /// Net altın gramı (BrutGram izlenmiyorsa doğrudan kullanıcı girdisidir — eski kayıtlarla
    /// birebir uyumlu; BrutGram izleniyorsa NetAltinGramHesapla ile sunucuda üretilir).
    /// </summary>
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    /// <summary>Brüt (taş + diğer bileşenler dahil) ürün gramı — C4. Verilmezse brüt/net ayrımı izlenmez.</summary>
    public decimal? BrutGram { get; set; }
    /// <summary>Üründeki tüm taşların toplam gramı (Adet × Karat × 0.2) — sunucuda taş listesinden üretilir.</summary>
    public decimal? TasGram { get; set; }
    /// <summary>Altın/taş dışı diğer bileşenlerin (kilit, çerçeve vb.) toplam gramı — C4.</summary>
    public decimal? DigerBilesenGram { get; set; }
    public string IscilikTuru { get; set; } = string.Empty;
    public decimal? IscilikTutari { get; set; }

    /// <summary>DB VARCHAR — <see cref="ValueObjects.FireHesapTipleri"/>. Varsayılan: fire takibi yok.</summary>
    public string FireHesapTipi { get; set; } = ValueObjects.FireHesapTipleri.Yok;
    /// <summary>Tipe göre: Yuzde→%, GramBazli/Islem→sabit gram.</summary>
    public decimal? FireDegeri { get; set; }
    /// <summary>DB VARCHAR — <see cref="ValueObjects.FireAsamalari"/>. Fire tam olarak bu tek aşamada uygulanır.</summary>
    public string FireAsamasi { get; set; } = ValueObjects.FireAsamalari.Yok;

    /// <summary>Ürün kartı taş maliyeti (TRY, birim) — C3. Alış kalemine varsayılan olarak aktarılır.</summary>
    public decimal TasMaliyeti { get; set; }
    /// <summary>Ürün kartı diğer ek maliyet (TRY, birim) — C3.</summary>
    public decimal DigerMaliyet { get; set; }

    /// <summary>DB VARCHAR — <see cref="UrunSatisFiyatiTipleri"/>. Satış fiyatının belirlenme yöntemi.</summary>
    public string SatisFiyatiTipi { get; set; } = UrunSatisFiyatiTipleri.Sabit;
    /// <summary>Tipe göre: Sabit→sabit fiyat, MaliyetYuzdeKar→kâr oranı (%), MaliyetSabitKar→kâr tutarı (TRY).</summary>
    public decimal? SatisFiyatiDegeri { get; set; }
    /// <summary>Son hesaplanan/uygulanan satış fiyatı (önizleme ve varsayılan satış birim fiyatı).</summary>
    public decimal? GuncelSatisFiyati { get; set; }
    /// <summary>Son hesaplanan toplam ürün maliyeti (has gram × has kuru + işçilik + taş/diğer).</summary>
    public decimal? GuncelMaliyet { get; set; }
    public DateTime? FiyatGuncellemeTarihi { get; set; }

    public string Aciklama { get; set; } = string.Empty;

    public bool AktifMi { get; set; } = true;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    public UrunTipi Tip => ValueObjects.UrunTipi.Olustur(UrunTipi);

    /// <summary>Yeni ürün kartı. UrunNo servis/repository tarafından atanır.</summary>
    public static Urun Olustur(
        int firmaId,
        string urunNo,
        string urunAdi,
        string urunTipi,
        int olusturanKullaniciId,
        int? urunGrubuId = null,
        int? markaId = null,
        int? birimId = null,
        int? madenId = null,
        int? ayarId = null,
        int? ayarMadenId = null,
        decimal? gram = null,
        decimal? hasGram = null,
        string? iscilikTuru = null,
        decimal? iscilikTutari = null,
        string? aciklama = null,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0,
        string? satisFiyatiTipi = null,
        decimal? satisFiyatiDegeri = null,
        decimal? brutGram = null,
        decimal tasGram = 0,
        decimal digerBilesenGram = 0,
        string? fireHesapTipi = null,
        decimal? fireDegeri = null,
        string? fireAsamasi = null,
        int? kategoriId = null,
        string? model = null,
        string? koleksiyon = null,
        string? uretici = null,
        int? anaUrunId = null,
        string? varyantEtiketi = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (olusturanKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Oluşturan kullanıcı kimliği geçersiz.");
        }

        UrunKurallari.UrunNoDogrula(urunNo);
        UrunKurallari.UrunAdiDogrula(urunAdi);
        var tip = ValueObjects.UrunTipi.Olustur(urunTipi);

        var iscilik = (iscilikTuru ?? string.Empty).Trim();
        UrunKurallari.TipIcinAlanlariNormalizeEt(
            tip,
            ref madenId,
            ref ayarId,
            ref gram,
            ref hasGram,
            ref iscilik,
            ref iscilikTutari);

        // Brüt/net ayrımı izleniyorsa (C4) net altın gramı sunucuda üretilir — eski kayıtlarda
        // BrutGram yoktur, Gram doğrudan kullanıcı girdisi olarak kalmaya devam eder.
        if (brutGram.HasValue)
        {
            gram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram.Value, tasGram, digerBilesenGram);
        }

        UrunKurallari.GramHasIscilikDogrula(gram, hasGram, iscilikTutari, iscilik);
        UrunKurallari.MadenAyarUyumuDogrula(madenId, ayarId, ayarMadenId);
        KuyumculukHesapKurallari.MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);
        var fiyatTipi = UrunSatisFiyatiTipleri.Dogrula(satisFiyatiTipi);
        var fireTipi = FireHesapTipleri.Dogrula(fireHesapTipi);
        var fireAsama = FireAsamalari.Dogrula(fireAsamasi);
        FireAyarlariniDogrula(fireTipi, fireDegeri, fireAsama);
        PozitifIdDogrula(urunGrubuId, "Ürün grubu");
        PozitifIdDogrula(kategoriId, "Kategori");
        PozitifIdDogrula(markaId, "Marka");
        PozitifIdDogrula(birimId, "Birim");
        PozitifIdDogrula(madenId, "Maden");
        PozitifIdDogrula(ayarId, "Ayar");
        AnaUrunIdDogrula(anaUrunId);

        return new Urun
        {
            FirmaId = firmaId,
            UrunNo = urunNo.Trim(),
            UrunAdi = urunAdi.Trim(),
            UrunTipi = tip.Deger,
            UrunGrubuId = urunGrubuId,
            KategoriId = kategoriId,
            MarkaId = markaId,
            BirimId = birimId,
            MadenId = madenId,
            AyarId = ayarId,
            Gram = gram,
            HasGram = hasGram,
            BrutGram = brutGram,
            TasGram = brutGram.HasValue ? tasGram : null,
            DigerBilesenGram = brutGram.HasValue ? digerBilesenGram : null,
            IscilikTuru = iscilik,
            IscilikTutari = iscilikTutari,
            FireHesapTipi = fireTipi,
            FireDegeri = fireDegeri,
            FireAsamasi = fireAsama,
            TasMaliyeti = tasMaliyeti,
            DigerMaliyet = digerMaliyet,
            SatisFiyatiTipi = fiyatTipi,
            SatisFiyatiDegeri = satisFiyatiDegeri,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            Model = (model ?? string.Empty).Trim(),
            Koleksiyon = (koleksiyon ?? string.Empty).Trim(),
            Uretici = (uretici ?? string.Empty).Trim(),
            AnaUrunId = anaUrunId,
            VaryantEtiketi = (varyantEtiketi ?? string.Empty).Trim(),
            AktifMi = true,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    /// <summary>Kart bilgilerini günceller. UrunNo değiştirilemez.</summary>
    public void BilgileriGuncelle(
        string urunAdi,
        string urunTipi,
        int guncelleyenKullaniciId,
        int? urunGrubuId = null,
        int? markaId = null,
        int? birimId = null,
        int? madenId = null,
        int? ayarId = null,
        int? ayarMadenId = null,
        decimal? gram = null,
        decimal? hasGram = null,
        string? iscilikTuru = null,
        decimal? iscilikTutari = null,
        string? aciklama = null,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0,
        string? satisFiyatiTipi = null,
        decimal? satisFiyatiDegeri = null,
        decimal? brutGram = null,
        decimal tasGram = 0,
        decimal digerBilesenGram = 0,
        string? fireHesapTipi = null,
        decimal? fireDegeri = null,
        string? fireAsamasi = null,
        int? kategoriId = null,
        string? model = null,
        string? koleksiyon = null,
        string? uretici = null,
        int? anaUrunId = null,
        string? varyantEtiketi = null)
    {
        UrunKurallari.IslemIcinAktifOlmali(this);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        UrunKurallari.UrunAdiDogrula(urunAdi);
        var tip = ValueObjects.UrunTipi.Olustur(urunTipi);

        var iscilik = (iscilikTuru ?? string.Empty).Trim();
        UrunKurallari.TipIcinAlanlariNormalizeEt(
            tip,
            ref madenId,
            ref ayarId,
            ref gram,
            ref hasGram,
            ref iscilik,
            ref iscilikTutari);

        if (brutGram.HasValue)
        {
            gram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram.Value, tasGram, digerBilesenGram);
        }

        UrunKurallari.GramHasIscilikDogrula(gram, hasGram, iscilikTutari, iscilik);
        UrunKurallari.MadenAyarUyumuDogrula(madenId, ayarId, ayarMadenId);
        KuyumculukHesapKurallari.MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);
        var fiyatTipi = UrunSatisFiyatiTipleri.Dogrula(satisFiyatiTipi);
        var fireTipi = FireHesapTipleri.Dogrula(fireHesapTipi);
        var fireAsama = FireAsamalari.Dogrula(fireAsamasi);
        FireAyarlariniDogrula(fireTipi, fireDegeri, fireAsama);
        PozitifIdDogrula(urunGrubuId, "Ürün grubu");
        PozitifIdDogrula(kategoriId, "Kategori");
        PozitifIdDogrula(markaId, "Marka");
        PozitifIdDogrula(birimId, "Birim");
        PozitifIdDogrula(madenId, "Maden");
        PozitifIdDogrula(ayarId, "Ayar");
        AnaUrunIdDogrula(anaUrunId, Id);

        UrunAdi = urunAdi.Trim();
        UrunTipi = tip.Deger;
        UrunGrubuId = urunGrubuId;
        KategoriId = kategoriId;
        MarkaId = markaId;
        BirimId = birimId;
        MadenId = madenId;
        AyarId = ayarId;
        Gram = gram;
        HasGram = hasGram;
        BrutGram = brutGram;
        TasGram = brutGram.HasValue ? tasGram : null;
        DigerBilesenGram = brutGram.HasValue ? digerBilesenGram : null;
        IscilikTuru = iscilik;
        IscilikTutari = iscilikTutari;
        FireHesapTipi = fireTipi;
        FireDegeri = fireDegeri;
        FireAsamasi = fireAsama;
        TasMaliyeti = tasMaliyeti;
        DigerMaliyet = digerMaliyet;
        SatisFiyatiTipi = fiyatTipi;
        SatisFiyatiDegeri = satisFiyatiDegeri;
        Aciklama = (aciklama ?? string.Empty).Trim();
        Model = (model ?? string.Empty).Trim();
        Koleksiyon = (koleksiyon ?? string.Empty).Trim();
        Uretici = (uretici ?? string.Empty).Trim();
        AnaUrunId = anaUrunId;
        VaryantEtiketi = (varyantEtiketi ?? string.Empty).Trim();
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    /// <summary>Bir ürün kendi varyantı olamaz (döngüsel bağlantı engeli — basit, tek seviyeli kontrol).</summary>
    private static void AnaUrunIdDogrula(int? anaUrunId, int? kendiId = null)
    {
        if (anaUrunId is null)
        {
            return;
        }

        if (anaUrunId <= 0 || anaUrunId == kendiId)
        {
            throw new DomainDogrulamaException("Ana ürün kimliği geçersiz.");
        }
    }

    /// <summary>Görsel ataması (C9) — Merkez DosyaBilgisi kaydına referans.</summary>
    public void GorselAta(Guid? dosyaId, string? dosyaAdi)
    {
        GorselDosyaId = dosyaId;
        GorselAdi = dosyaId is null ? null : (dosyaAdi ?? string.Empty).Trim();
    }

    /// <summary>Fire tipi "Yok" değilse değer ve aşama zorunludur — eksik/çelişkili tanım engellenir.</summary>
    private static void FireAyarlariniDogrula(string fireTipi, decimal? fireDegeri, string fireAsamasi)
    {
        if (fireTipi == ValueObjects.FireHesapTipleri.Yok)
        {
            return;
        }

        if (fireDegeri is not >= 0)
        {
            throw new DomainDogrulamaException("Fire değeri girilmelidir ve negatif olamaz.");
        }

        if (fireAsamasi == ValueObjects.FireAsamalari.Yok)
        {
            throw new DomainDogrulamaException("Fire tipi seçildiğinde fire aşaması belirtilmelidir.");
        }
    }

    /// <summary>
    /// Hesaplanan/uygulanan satış fiyatı ve maliyeti kaydeder (C3) — toplu güncelleme veya
    /// tekil "fiyat hesapla" akışında kullanılır. Fiyat değişikliği geçmişi çağıran tarafça
    /// (UrunFiyatGecmisi) ayrıca kalıcı olarak yazılır; bu metot yalnızca Ürün kartındaki
    /// "güncel" önbelleği günceller.
    /// </summary>
    public void FiyatGuncelle(decimal? yeniSatisFiyati, decimal? yeniMaliyet, int guncelleyenKullaniciId)
    {
        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        if (yeniSatisFiyati is < 0)
        {
            throw new DomainDogrulamaException("Satış fiyatı negatif olamaz.");
        }

        if (yeniMaliyet is < 0)
        {
            throw new DomainDogrulamaException("Maliyet negatif olamaz.");
        }

        GuncelSatisFiyati = yeniSatisFiyati;
        GuncelMaliyet = yeniMaliyet;
        FiyatGuncellemeTarihi = DateTime.UtcNow;
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void PasifeAl(int guncelleyenKullaniciId)
    {
        if (!AktifMi)
        {
            return;
        }

        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        AktifMi = false;
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void AktifeAl(int guncelleyenKullaniciId)
    {
        if (AktifMi)
        {
            return;
        }

        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        AktifMi = true;
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void FirmaUyumuDogrula(int calismaFirmaId) =>
        UrunKurallari.FirmaUyumuDogrula(this, calismaFirmaId);

    private static void PozitifIdDogrula(int? id, string alanAdi)
    {
        if (id is <= 0)
        {
            throw new DomainDogrulamaException($"{alanAdi} kimliği geçersiz.");
        }
    }
}
