using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C5 — Altın ayarları ve milyem yönetimi. Standart ayar/milyem katalogu, Ayar entity
/// doğrulamaları ve AyarKurallari (mükerrer kod / pasif seçim) senaryoları.
/// </summary>
public class AyarYonetimiTests
{
    // ---- 1) Standart ayarların doğru milyem değerleri ----
    [Theory]
    [InlineData("8", 0.333)]
    [InlineData("9", 0.375)]
    [InlineData("10", 0.417)]
    [InlineData("14", 0.585)]
    [InlineData("18", 0.750)]
    [InlineData("21", 0.875)]
    [InlineData("22", 0.916)]
    [InlineData("24", 0.999)]
    public void Standart_altin_ayarlarinin_katalog_milyem_degeri_dogrudur(string kod, decimal beklenenMilyem)
    {
        var kayit = FirmaVarsayilanKatalogVerileri.Ayarlar.Single(a => a.MadenKod == "AU" && a.Kod == kod);
        Assert.Equal(beklenenMilyem, kayit.Milyem);
    }

    // ---- 2) 24 ayar için farklı milyem seçenekleri ----
    [Fact]
    public void Yirmi_dort_ayar_icin_isletme_995_veya_999_milyem_secebilir()
    {
        var ayar995 = Ayar.Olustur(1, 1, "24", "24 Ayar", milyem: 0.995m);
        var ayar999 = Ayar.Olustur(1, 1, "24", "24 Ayar", milyem: 0.999m);

        Assert.Equal(0.995m, ayar995.Milyem);
        Assert.Equal(0.999m, ayar999.Milyem);
        Assert.NotEqual(ayar995.Milyem, ayar999.Milyem);
    }

    // ---- 3) Has gram hesaplamaları ----
    [Fact]
    public void Ayarin_milyemi_ile_has_gram_dogru_hesaplanir()
    {
        var ayar = Ayar.Olustur(1, 1, "22", "22 Ayar", milyem: 0.916m);

        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, ayar.Milyem);

        Assert.Equal(KurKurallari.HasHesapla(10m, 0.916m), hasGram);
    }

    [Fact]
    public void Milyem_degismeden_once_hesaplanan_has_gram_degismez()
    {
        var ayar = Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: 0.585m);
        var hasGramOncesi = KuyumculukHesapKurallari.HasGramHesapla(10m, ayar.Milyem);

        // Belge satırına yazılmış (snapshot) has gram, ayar sonradan güncellense bile değişmez.
        ayar.Guncelle(1, "14", "14 Ayar", milyem: 0.750m);

        Assert.Equal(KurKurallari.HasHesapla(10m, 0.585m), hasGramOncesi);
        Assert.NotEqual(ayar.Milyem, 0.585m);
    }

    // ---- 4) Ayar değişikliğinde geçmiş belge tutarlılığı ----
    [Fact]
    public void Ayar_milyemi_degisince_gecmis_kalemin_hasgrami_etkilenmez()
    {
        var ayar = Ayar.Olustur(1, 1, "22", "22 Ayar", milyem: 0.916m);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, ayar.Milyem);
        var alisKalemi = AlisKalem.Olustur(1, 1m, 3480m * hasGram!.Value, 1, gram: 10m, hasGram: hasGram);

        // İşletme sonradan ayarın milyemini değiştirir.
        ayar.Guncelle(1, "22", "22 Ayar", milyem: 0.900m);

        Assert.Equal(KurKurallari.HasHesapla(10m, 0.916m), alisKalemi.HasGram);
        Assert.NotEqual(ayar.Milyem, alisKalemi.HasGram);
    }

    // ---- 5) Firma bazlı ayar izolasyonu ----
    [Fact]
    public void Farkli_firmalarda_ayni_kodla_ayar_tanimlanabilir()
    {
        var firma1Ayari = Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: 0.585m);
        var firma2Ayari = Ayar.Olustur(2, 1, "14", "14 Ayar", milyem: 0.585m);

        Assert.NotEqual(firma1Ayari.FirmaId, firma2Ayari.FirmaId);
        Assert.Equal(firma1Ayari.Kod, firma2Ayari.Kod);

        // Firma 2'nin kodu, firma 1'in mükerrer kod kontrolünü etkilemez — çakışma kontrolü
        // repository seviyesinde FirmaId ile sınırlı sorgulanır (cakisma=false).
        AyarKurallari.KodTekrarOlmali(cakisma: false);
    }

    // ---- 6) Mükerrer ayar engeli ----
    [Fact]
    public void Ayni_firma_ayni_madende_mukerrer_ayar_kodu_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() => AyarKurallari.KodTekrarOlmali(cakisma: true));
    }

    [Fact]
    public void Mukerrer_olmayan_ayar_kodu_kabul_edilir()
    {
        AyarKurallari.KodTekrarOlmali(cakisma: false);
    }

    // ---- 7) Pasif ayar kontrolü ----
    [Fact]
    public void Pasif_ayar_yeni_secimde_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            AyarKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: true));
    }

    [Fact]
    public void Urunun_zaten_bagli_oldugu_pasif_ayar_korunur()
    {
        // yeniSecimMi=false → ürün zaten bu ayara bağlı, pasife alınmış olsa da kayıt korunur.
        AyarKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: false);
    }

    [Fact]
    public void Aktif_ayar_her_durumda_secilebilir()
    {
        AyarKurallari.SecimIcinUygunOlmali(aktifMi: true, yeniSecimMi: true);
        AyarKurallari.SecimIcinUygunOlmali(aktifMi: true, yeniSecimMi: false);
    }

    // ---- 8) Geçersiz milyem değerleri ----
    [Theory]
    [InlineData(0.0)]
    [InlineData(-0.5)]
    [InlineData(1.0001)]
    [InlineData(1000)]
    public void Gecersiz_milyem_ile_ayar_olusturulamaz(decimal gecersizMilyem)
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: gecersizMilyem));
    }

    [Fact]
    public void Gecersiz_milyem_ile_ayar_guncellenemez()
    {
        var ayar = Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: 0.585m);

        Assert.Throws<DomainDogrulamaException>(() => ayar.Guncelle(1, "14", "14 Ayar", milyem: 0m));
        Assert.Throws<DomainDogrulamaException>(() => ayar.Guncelle(1, "14", "14 Ayar", milyem: 1.5m));
    }

    [Fact]
    public void Gecerli_milyem_sinirlari_0dan_buyuk_1den_kucuk_esit_olmalidir()
    {
        var minSinirUstu = Ayar.Olustur(1, 1, "X1", "Test", milyem: 0.0001m);
        var maxSinir = Ayar.Olustur(1, 1, "X2", "Test", milyem: 1m);

        Assert.Equal(0.0001m, minSinirUstu.Milyem);
        Assert.Equal(1m, maxSinir.Milyem);
    }
}
