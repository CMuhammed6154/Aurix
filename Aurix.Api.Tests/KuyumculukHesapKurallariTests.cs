using System.Globalization;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C1 — Merkezi kuyumculuk hesaplama motoru. Gram/Milyem/HasGram, işçilik (Sabit/GramBasi/Yuzde),
/// taş/ek maliyet ve Alış/Satış tutarlılığı senaryoları.
/// </summary>
public class KuyumculukHesapKurallariTests
{
    // ---- 1) 10 gram 22 ayar altın ----
    [Fact]
    public void On_gram_22_ayar_has_dogru_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var has = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem);
        Assert.Equal(KurKurallari.HasHesaplaAyarSayisindan(10m, 22), has);
        Assert.Equal(9.16667m, has);
    }

    // ---- 2) 5 gram 14 ayar altın ----
    [Fact]
    public void Bes_gram_14_ayar_has_dogru_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(14);
        var has = KuyumculukHesapKurallari.HasGramHesapla(5m, milyem);
        Assert.Equal(KurKurallari.HasHesaplaAyarSayisindan(5m, 14), has);
        Assert.Equal(2.916665m, has);
    }

    // ---- 3) 20 gram 24 ayar (tam milyem) has altın ----
    [Fact]
    public void Yirmi_gram_24_ayar_tam_milyemde_has_gram_esittir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(24);
        Assert.Equal(1m, milyem);
        var has = KuyumculukHesapKurallari.HasGramHesapla(20m, milyem);
        Assert.Equal(20m, has);
    }

    [Fact]
    public void Gram_veya_milyem_yoksa_has_gram_null_doner()
    {
        Assert.Null(KuyumculukHesapKurallari.HasGramHesapla(null, 0.916667m));
        Assert.Null(KuyumculukHesapKurallari.HasGramHesapla(10m, null));
        Assert.Null(KuyumculukHesapKurallari.HasGramHesapla(null, null));
    }

    // ---- Kullanıcı girişi hesaplananla çelişirse reddedilir ----
    [Fact]
    public void Girilen_has_gram_hesaplananla_uyusmuyorsa_reddedilir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var ex = Assert.Throws<DomainKuralIhlaliException>(() =>
            KuyumculukHesapKurallari.HasGramTutarliligniDogrula(10m, 9.50m, milyem));
        Assert.Contains("uyuşmuyor", ex.Message);
    }

    [Fact]
    public void Girilen_has_gram_hesaplananla_ayniysa_kabul_edilir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var dogruHas = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem);
        KuyumculukHesapKurallari.HasGramTutarliligniDogrula(10m, dogruHas, milyem);
    }

    [Fact]
    public void Milyem_bilinmiyorsa_has_gram_kontrolu_atlanir()
    {
        // Adet ürün / ayarsız: kullanıcı değeri hesaplanamayacağından reddedilmez.
        KuyumculukHesapKurallari.HasGramTutarliligniDogrula(10m, 99m, null);
    }

    [Fact]
    public void Yuvarlama_toleransi_icindeki_fark_kabul_edilir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var dogruHas = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem)!.Value;
        KuyumculukHesapKurallari.HasGramTutarliligniDogrula(10m, dogruHas + 0.00005m, milyem);
    }

    // ---- 4) Sabit işçilik ----
    [Fact]
    public void Sabit_iscilik_gramdan_bagimsizdir()
    {
        var tutar = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.Sabit, deger: 150m, birimGram: 37m, birimFiyat: 5000m);
        Assert.Equal(150m, tutar);
    }

    // ---- 5) Gram başına işçilik ----
    [Fact]
    public void Gram_basina_iscilik_birim_gramla_carpilir()
    {
        var tutar = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.GramBasi, deger: 150m, birimGram: 5m, birimFiyat: 5000m);
        Assert.Equal(750m, tutar);
    }

    [Fact]
    public void Gram_basina_iscilik_gram_bilgisi_yoksa_reddedilir()
    {
        var ex = Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.IscilikTutariHesapla(
                IscilikHesapTipleri.GramBasi, deger: 150m, birimGram: null, birimFiyat: 5000m));
        Assert.Contains("gram bilgisi gereklidir", ex.Message);
    }

    // ---- 6) Yüzdesel işçilik ----
    [Fact]
    public void Yuzdesel_iscilik_birim_fiyat_uzerinden_hesaplanir()
    {
        var tutar = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.Yuzde, deger: 10m, birimGram: 5m, birimFiyat: 5000m);
        Assert.Equal(500m, tutar);
    }

    [Fact]
    public void Yuzdesel_iscilik_birim_fiyat_sifirsa_sifir_doner()
    {
        var tutar = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.Yuzde, deger: 10m, birimGram: null, birimFiyat: 0m);
        Assert.Equal(0m, tutar);
    }

    [Theory]
    [InlineData("Gecersiz")]
    [InlineData("")]
    [InlineData(null)]
    public void Gecersiz_iscilik_hesap_tipi_reddedilir(string? tip)
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.IscilikTutariHesapla(tip!, 10m, 5m, 100m));
    }

    [Fact]
    public void Negatif_iscilik_degeri_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.IscilikTutariHesapla(IscilikHesapTipleri.Sabit, -1m, null, 100m));
    }

    // ---- 7) Taş ve ek maliyet ----
    [Fact]
    public void Tas_ve_diger_maliyet_brut_toplama_dahil_edilir()
    {
        var brut = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            miktar: 2m, birimFiyat: 1000m, iscilikTutari: 50m, tasMaliyeti: 30m, digerMaliyet: 10m);
        // (1000+50+30+10) * 2 = 2180
        Assert.Equal(2180m, brut);
    }

    [Fact]
    public void Tas_maliyeti_alis_satir_toplamina_dogru_aktarilir()
    {
        // AlisKurallari (satış tarafı değil) taş/diğer destekler — merkezi motora devredildiğini doğrular.
        var satir = AlisKurallari.SatirToplamiHesapla(
            miktar: 1m, birimFiyat: 1000m, indirimTutari: 0m, kdvOrani: null,
            iscilikTutari: 0m, tasMaliyeti: 200m, digerMaliyet: 50m);
        Assert.Equal(1250m, satir);
    }

    [Fact]
    public void Negatif_tas_maliyeti_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, 100m, 0m, tasMaliyeti: -1m));
    }

    [Fact]
    public void Negatif_diger_maliyet_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, 100m, 0m, digerMaliyet: -1m));
    }

    // ---- 8) Yuvarlama ve hassasiyet ----
    [Theory]
    [InlineData("10.005", "10.01")] // AwayFromZero: yukarı — decimal literalleri string ile taşınır
    [InlineData("10.004", "10.00")]
    [InlineData("-10.005", "-10.01")]
    public void Para_yuvarlama_away_from_zero_uygulanir(string girdi, string beklenen)
    {
        var sonuc = KuyumculukHesapKurallari.ParaYuvarla(decimal.Parse(girdi, CultureInfo.InvariantCulture));
        Assert.Equal(decimal.Parse(beklenen, CultureInfo.InvariantCulture), sonuc);
    }

    [Fact]
    public void Gram_yuvarlama_dort_hane_hassasiyetinde()
    {
        var sonuc = KuyumculukHesapKurallari.GramYuvarla(1.111159m);
        Assert.Equal(1.1112m, sonuc);
    }

    [Fact]
    public void Kucuk_tutarlarda_hassasiyet_kaybi_olmaz()
    {
        // 3 x 0.333333 TRY/adet gibi küçük kesirli girdiler toplam üzerinde kayıp yaratmamalı.
        var brut = KuyumculukHesapKurallari.KalemBrutToplamHesapla(3m, 0.333333m, 0m);
        Assert.Equal(1.00m, brut); // 3 * 0.333333 = 0.999999 -> yuvarlama ile 1.00 değil, gerçek: round(0.999999,2)=1.00
    }

    // ---- 9) Sıfır, negatif ve geçersiz değerler ----
    [Fact]
    public void Sifir_miktar_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(0m, 100m, 0m));
    }

    [Fact]
    public void Negatif_miktar_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(-1m, 100m, 0m));
    }

    [Fact]
    public void Negatif_birim_fiyat_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, -1m, 0m));
    }

    [Fact]
    public void Gecersiz_milyem_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.HasHesapla(10m, 0m));
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.HasHesapla(10m, 1.01m));
    }

    [Fact]
    public void Has_gram_gramdan_buyukse_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.KalemGramHasDogrula(1m, 5m, 6m));
    }

    [Fact]
    public void Indirim_brut_toplamdan_buyukse_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KuyumculukHesapKurallari.KalemNetToplamHesapla(brutToplam: 100m, indirimTutari: 150m, kdvOrani: null));
    }

    // ---- 10) Alış ve satış hesaplamalarında aynı girdilerin tutarlılığı ----
    [Theory]
    [InlineData("1", "1000", "0", null)]
    [InlineData("3", "2500.50", "100", "20")]
    [InlineData("2", "999.99", "0", "18")]
    public void Alis_ve_satis_ayni_girdilerle_ayni_sonucu_uretir(
        string miktar, string birimFiyat, string indirim, string? kdv)
    {
        var m = decimal.Parse(miktar, CultureInfo.InvariantCulture);
        var bf = decimal.Parse(birimFiyat, CultureInfo.InvariantCulture);
        var ind = decimal.Parse(indirim, CultureInfo.InvariantCulture);
        var k = kdv is null ? (decimal?)null : decimal.Parse(kdv, CultureInfo.InvariantCulture);

        var alis = AlisKurallari.SatirToplamiHesapla(m, bf, ind, k, iscilikTutari: 25m);
        var satis = SatisKurallari.SatirToplamiHesapla(m, bf, ind, k, iscilikTutari: 25m);
        Assert.Equal(alis, satis);
    }

    [Fact]
    public void Alis_ve_satis_odeme_dogrulama_tutarlidir()
    {
        AlisKurallari.OdemeToplamiDogrula(1000m, 1000m, cariId: null);
        SatisKurallari.OdemeToplamiDogrula(1000m, 1000m, cariId: null);

        Assert.Throws<DomainKuralIhlaliException>(() =>
            AlisKurallari.OdemeToplamiDogrula(1000m, 900m, cariId: null));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            SatisKurallari.OdemeToplamiDogrula(1000m, 900m, cariId: null));
    }

    [Fact]
    public void Alis_ve_satis_belge_toplami_tutarlidir()
    {
        var satirlar = new List<decimal> { 100m, 200m, 300m };
        var alis = AlisKurallari.BelgeToplamiHesapla(satirlar, 50m);
        var satis = SatisKurallari.BelgeToplamiHesapla(satirlar, 50m);
        Assert.Equal(alis, satis);
        Assert.Equal((600m, 550m), alis);
    }
}
