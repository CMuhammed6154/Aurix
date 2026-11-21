using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C9 — Profesyonel kuyumcu ürün kartı ve ürün tanımlama sistemi. Ticket'ın 9. bölümündeki
/// 13 senaryoyu Domain kuralları üzerinden doğrular (DB/mock yok — repository UNIQUE/tenant
/// garantileri ilgili sınıflarda ayrıca doğrulanır, bkz. ilgili Assert.Contains kontrolleri).
/// </summary>
public class UrunKuyumcuKartiTests
{
    // ---- 1) Yeni ürün kartı oluşturma — temel bilgiler ----
    [Fact]
    public void Yeni_urun_karti_temel_bilgilerle_olusturulur()
    {
        var urun = Urun.Olustur(
            1, "UR000001", "Pırlanta Yüzük", UrunTipleri.Taki, olusturanKullaniciId: 1,
            urunGrubuId: 5, kategoriId: 2, markaId: 3, birimId: 1, madenId: 1, ayarId: 1, ayarMadenId: 1,
            gram: 5m, model: "M-100", koleksiyon: "2026 Bahar", uretici: "Atölye A");

        Assert.Equal(2, urun.KategoriId);
        Assert.Equal(5, urun.UrunGrubuId);
        Assert.Equal("M-100", urun.Model);
        Assert.Equal("2026 Bahar", urun.Koleksiyon);
        Assert.Equal("Atölye A", urun.Uretici);
        Assert.True(urun.AktifMi);
    }

    // ---- 2) Aynı firmada aynı stok kodu (UrunNo) — DB UNIQUE garantisi ----
    [Fact]
    public void Urun_firmaId_urunNo_unique_index_semada_tanimli()
    {
        var sql = SemaIcerigiOku();
        Assert.Contains("\"IX_Urun_FirmaId_UrunNo\"", sql);
        Assert.Contains("ON \"Urun\" (\"FirmaId\", \"UrunNo\")", sql);
    }

    // ---- 3) Aynı firmada aynı barkod ----
    [Fact]
    public void Barkod_tekrari_ayni_firmada_domain_mesajiyla_engellenir()
    {
        Assert.Equal("Bu barkod başka bir üründe kullanılıyor.", UrunKurallari.BarkodTekrarMesaji);
        var sql = SemaIcerigiOku();
        Assert.Contains("\"IX_UrunBarkod_FirmaId_Barkod\"", sql);
        Assert.Contains("ON \"UrunBarkod\" (\"FirmaId\", \"Barkod\")", sql);
    }

    // ---- 4) Farklı firmalarda aynı stok kodu / barkod serbest ----
    [Fact]
    public void Farkli_firmalarda_ayni_urunNo_serbesttir()
    {
        var a = Urun.Olustur(10, "UR000001", "Yüzük", UrunTipleri.Taki, 1);
        var b = Urun.Olustur(20, "UR000001", "Yüzük", UrunTipleri.Taki, 1);
        Assert.Equal(a.UrunNo, b.UrunNo);
        Assert.NotEqual(a.FirmaId, b.FirmaId);
    }

    // ---- 5) 22 ayar ürün — has gram hesabı merkezi motordan ----
    [Fact]
    public void Yirmiikiayar_urun_has_gram_merkezi_motordan_dogru_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var urun = Urun.Olustur(
            1, "UR000002", "Bilezik", UrunTipleri.Taki, 1,
            madenId: 1, ayarId: 1, ayarMadenId: 1, brutGram: 10m, tasGram: 0m, digerBilesenGram: 0m);
        var hasGram = UrunKurallari.HasGramHesapla(urun.Gram, milyem);

        Assert.Equal(10m, urun.Gram);
        Assert.Equal(KuyumculukHesapKurallari.HasGramHesapla(10m, milyem), hasGram);
    }

    // ---- 6) 14 ayar taşlı ürün — taş gramı düşülmüş net gram ----
    [Fact]
    public void Ondortayar_tasli_urun_net_gram_tas_gramindan_dusulerek_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(14);
        var urun = Urun.Olustur(
            1, "UR000003", "Yüzük", UrunTipleri.Taki, 1,
            madenId: 1, ayarId: 2, ayarMadenId: 1, brutGram: 6m, tasGram: 1m, digerBilesenGram: 0m);
        var hasGram = UrunKurallari.HasGramHesapla(urun.Gram, milyem);

        Assert.Equal(5m, urun.Gram); // 6 - 1 (taş)
        Assert.Equal(KuyumculukHesapKurallari.HasGramHesapla(5m, milyem), hasGram);
    }

    // ---- 7) Çok bileşenli ürün — taş + altın dışı bileşen birlikte ----
    [Fact]
    public void Cok_bilesenli_urun_tas_ve_altin_disi_bilesenleri_ayri_ayri_tasir()
    {
        var tas = UrunTas.Olustur(urunId: 1, tasId: 2, urunTipi: UrunTipleri.Taki, adet: 2, karat: 0.5m, birimMaliyet: 100m);
        var bilesen = UrunBilesen.Olustur(
            firmaId: 1, urunId: 1, bilesenTuru: UrunBilesenTurleri.AltinDisiMetal,
            aciklama: "Gümüş kilit", agirlik: 0.8m, adet: 1, birimId: null, birimMaliyet: 50m);

        Assert.Equal(2, tas.Adet);
        Assert.Equal(200m, tas.ToplamMaliyet); // 2 * 100
        Assert.Equal(UrunBilesenTurleri.AltinDisiMetal, bilesen.BilesenTuru);
        Assert.Equal(40m, bilesen.ToplamMaliyet); // 0.8 * 50
    }

    // ---- 8) Aynı model farklı gram varyantları ----
    [Fact]
    public void Varyant_farkli_gram_bagimsiz_stok_kodu_ve_barkoda_sahiptir()
    {
        var anaUrun = Urun.Olustur(1, "UR000010", "Alyans Model-X", UrunTipleri.Taki, 1, gram: 3m);
        anaUrun.Id = 10;

        var varyant = Urun.Olustur(
            1, "UR000011", "Alyans Model-X", UrunTipleri.Taki, 1,
            gram: 5m, anaUrunId: anaUrun.Id, varyantEtiketi: "5 gr");

        Assert.Equal(anaUrun.Id, varyant.AnaUrunId);
        Assert.NotEqual(anaUrun.UrunNo, varyant.UrunNo);
        Assert.Equal(3m, anaUrun.Gram);
        Assert.Equal(5m, varyant.Gram);
    }

    // ---- 9) Aynı model farklı ayar varyantları ----
    [Fact]
    public void Varyant_farkli_ayar_etiketiyle_ayristirilir()
    {
        var anaUrun = Urun.Olustur(1, "UR000020", "Yüzük Model-Y", UrunTipleri.Taki, 1, madenId: 1, ayarId: 1, ayarMadenId: 1);
        anaUrun.Id = 20;

        var varyant14 = Urun.Olustur(
            1, "UR000021", "Yüzük Model-Y", UrunTipleri.Taki, 1,
            madenId: 1, ayarId: 2, ayarMadenId: 1, anaUrunId: anaUrun.Id, varyantEtiketi: "14 Ayar");

        Assert.Equal("14 Ayar", varyant14.VaryantEtiketi);
        Assert.Equal(anaUrun.Id, varyant14.AnaUrunId);
        Assert.NotEqual(anaUrun.AyarId, varyant14.AyarId);
    }

    [Fact]
    public void Varyant_baska_bir_varyantin_ana_urunu_olamaz_yapisal_kisitlama()
    {
        // AnaUrunIdDogrula kendi Id'sine eşit anaUrunId'yi reddeder — döngüsel bağlantı
        // (varyantın varyantı) servis katmanında (IliskileriDogrulaAsync) ayrıca engellenir.
        var urun = Urun.Olustur(1, "UR000030", "Test", UrunTipleri.Taki, 1);
        urun.Id = 30;
        Assert.Throws<DomainDogrulamaException>(() =>
            urun.BilgileriGuncelle(
                "Test", UrunTipleri.Taki, guncelleyenKullaniciId: 1, anaUrunId: urun.Id));
    }

    // ---- 10) Ürün maliyeti merkezi hesaplama motoru üzerinden ----
    [Fact]
    public void Urun_maliyeti_merkezi_hesaplama_motoru_uzerinden_tutarlidir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasKuru = 3480m;
        var urun = Urun.Olustur(
            1, "UR000040", "Küpe", UrunTipleri.Taki, 1,
            madenId: 1, ayarId: 1, ayarMadenId: 1, brutGram: 4m, tasGram: 0m, digerBilesenGram: 0m,
            iscilikTuru: "Sabit", iscilikTutari: 50m, tasMaliyeti: 20m, digerMaliyet: 5m);
        var hasGram = UrunKurallari.HasGramHesapla(urun.Gram, milyem)!.Value;
        var altinMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuru);
        var toplamMaliyet = altinMaliyeti + urun.IscilikTutari!.Value + urun.TasMaliyeti + urun.DigerMaliyet;

        Assert.Equal(KuyumculukHesapKurallari.HasGramHesapla(4m, milyem), hasGram);
        Assert.True(toplamMaliyet > altinMaliyeti);
    }

    // ---- 11) Ürün pasife alma ----
    [Fact]
    public void Urun_pasife_alinca_islem_icin_kullanilamaz()
    {
        var urun = Urun.Olustur(1, "UR000050", "Zincir", UrunTipleri.Taki, 1);
        urun.PasifeAl(guncelleyenKullaniciId: 1);

        Assert.False(urun.AktifMi);
        Assert.Throws<DomainKuralIhlaliException>(() => UrunKurallari.IslemIcinAktifOlmali(urun));
    }

    // ---- 12) Geçmiş belgeye bağlı ürün korunur — fiziksel silme engeli ----
    [Fact]
    public void Kullanimda_olan_urun_fiziksel_silinemez_pasife_alinmalidir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() => UrunKurallari.SilinebilirOlmali(stokVeyaHareketVarMi: true));
        UrunKurallari.SilinebilirOlmali(stokVeyaHareketVarMi: false); // kullanılmıyorsa serbest — hata fırlatmaz
    }

    [Fact]
    public void Pasif_urun_mevcut_degerleriyle_okunabilir_gecmis_hesap_bozulmaz()
    {
        var urun = Urun.Olustur(1, "UR000060", "Set", UrunTipleri.Taki, 1, gram: 8m, hasGram: 7.3m);
        urun.PasifeAl(guncelleyenKullaniciId: 1);

        // Pasife alma geçmiş hesap alanlarını (Gram/HasGram) değiştirmez.
        Assert.Equal(8m, urun.Gram);
        Assert.Equal(7.3m, urun.HasGram);
        Assert.False(urun.AktifMi);
    }

    // ---- 13) Tenant (firma) izolasyonu ----
    [Fact]
    public void Baska_firmanin_urunune_erisim_firma_uyumu_ile_engellenir()
    {
        var urun = Urun.Olustur(1, "UR000070", "Bilezik", UrunTipleri.Taki, 1);
        Assert.Throws<DomainKuralIhlaliException>(() => urun.FirmaUyumuDogrula(calismaFirmaId: 2));
        urun.FirmaUyumuDogrula(calismaFirmaId: 1); // kendi firması — hata fırlatmaz
    }

    // ---- Kategori: UrunGrubu ağacının kök düğümü (yeni tablo YOK — anti-duplication) ----
    [Fact]
    public void Kategori_urungrubu_agacinin_kok_dugumudur_yeni_tablo_degildir()
    {
        var sql = SemaIcerigiOku();
        Assert.DoesNotContain("CREATE TABLE IF NOT EXISTS \"UrunKategori\"", sql);
        Assert.Contains("\"KategoriId\" INTEGER NULL", sql);
        Assert.Contains("\"FK_Urun_Kategori\" FOREIGN KEY (\"KategoriId\")", sql);
        Assert.Contains("REFERENCES \"UrunGrubu\" (\"Id\")", sql);
    }

    private static string SemaIcerigiOku()
    {
        var kok = BulRepoKok();
        return File.ReadAllText(Path.Combine(kok, "sql", "aurix_sema.sql"));
    }

    private static string BulRepoKok()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "sql", "aurix_sema.sql")))
            {
                return dizin.FullName;
            }

            dizin = dizin.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
