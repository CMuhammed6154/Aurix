using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

public class KurDonusumTahsilatTests
{
    [Fact]
    public void TRY_satisin_TRY_kasasindan_tahsilati_donusumsuz()
    {
        var (tutar, kur) = KurKurallari.ParaBirimiCevir(100m, "TRY", "TRY", null, null);
        Assert.Equal(100m, tutar);
        Assert.Null(kur);
    }

    [Fact]
    public void USD_satisin_TRY_kasasindan_tahsilati_alis_kuruyla_cevrilir()
    {
        var (tutar, kur) = KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", 40m, 40.5m);
        Assert.Equal(4000m, tutar);
        Assert.Equal(40m, kur);
    }

    [Fact]
    public void EUR_satisin_TRY_kasasindan_tahsilati_alis_kuruyla_cevrilir()
    {
        var (tutar, kur) = KurKurallari.ParaBirimiCevir(100m, "EUR", "TRY", 43m, 43.5m);
        Assert.Equal(4300m, tutar);
        Assert.Equal(43m, kur);
    }

    [Fact]
    public void TRY_satisin_USD_kasasindan_tahsilati_satis_kuruyla_cevrilir()
    {
        var (tutar, kur) = KurKurallari.ParaBirimiCevir(4050m, "TRY", "USD", 40m, 40.5m);
        Assert.Equal(100m, tutar);
        Assert.Equal(40.5m, kur);
    }

    [Fact]
    public void Doviz_doviz_capraz_donusum_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(
            () => KurKurallari.ParaBirimiCevir(100m, "USD", "EUR", 40m, 40.5m));
    }

    [Fact]
    public void Kur_kaydi_yoksa_sessizce_1_kullanmaz_hata_verir()
    {
        Assert.Throws<DomainKuralIhlaliException>(
            () => KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", null, null));
        Assert.Throws<DomainKuralIhlaliException>(
            () => KurKurallari.ParaBirimiCevir(4050m, "TRY", "USD", null, null));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Sifir_veya_negatif_tutar_reddedilir(double tutar)
    {
        Assert.Throws<DomainDogrulamaException>(
            () => KurKurallari.ParaBirimiCevir((decimal)tutar, "USD", "TRY", 40m, 40.5m));
    }

    [Fact]
    public void Yuvarlama_iki_hane_hassasiyetle_yapilir()
    {
        // 100 / 3 = 33.333... -> 33.33 (2 hane, AwayFromZero)
        var (tutar, _) = KurKurallari.ParaBirimiCevir(100m, "TRY", "USD", 3m, 3m);
        Assert.Equal(33.33m, tutar);
    }

    [Fact]
    public void SatisOdeme_parcali_tahsilat_farkli_para_birimleriyle_dogru_sonuc_verir()
    {
        // Aynı satış (USD, 300 toplam), ikiye bölünmüş tahsilat: biri USD kasadan, biri TRY kasadan.
        var usdOdeme = SatisOdeme.Olustur(
            kasaId: 1, tutar: 200m, paraBirimi: "USD",
            kasaParaBirimi: "USD", kasaTutari: 200m, kurDegeri: null);
        var (tryTutar, tryKur) = KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", 40m, 40.5m);
        var tryOdeme = SatisOdeme.Olustur(
            kasaId: 2, tutar: 100m, paraBirimi: "USD",
            kasaParaBirimi: "TRY", kasaTutari: tryTutar, kurDegeri: tryKur);

        Assert.Equal(200m, usdOdeme.Tutar);
        Assert.Equal(200m, usdOdeme.KasaTutari);
        Assert.Null(usdOdeme.KurDegeri);

        Assert.Equal(100m, tryOdeme.Tutar);
        Assert.Equal(4000m, tryOdeme.KasaTutari);
        Assert.Equal(40m, tryOdeme.KurDegeri);

        // Cari her zaman satış para biriminde (Tutar) etkilenir: 200 + 100 = 300 USD.
        Assert.Equal(300m, usdOdeme.Tutar + tryOdeme.Tutar);
    }

    [Fact]
    public void Kur_sonradan_degisse_de_olusturulmus_odeme_kaydi_degismez()
    {
        var eskiKur = KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", 40m, 40.5m);
        var odeme = SatisOdeme.Olustur(
            kasaId: 1, tutar: 100m, paraBirimi: "USD",
            kasaParaBirimi: "TRY", kasaTutari: eskiKur.Tutar, kurDegeri: eskiKur.KurDegeri);

        // Kur daha sonra 45'e çıksa bile zaten oluşturulmuş kayıt sabittir.
        var yeniKur = KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", 45m, 45.5m);

        Assert.Equal(4000m, odeme.KasaTutari);
        Assert.Equal(40m, odeme.KurDegeri);
        Assert.Equal(4500m, yeniKur.Tutar);
        Assert.Equal(45m, yeniKur.KurDegeri);
    }

    [Fact]
    public void SatisOdeme_olustur_kasa_tutari_sifir_veya_negatifse_red()
    {
        Assert.Throws<DomainDogrulamaException>(() => SatisOdeme.Olustur(
            kasaId: 1, tutar: 100m, paraBirimi: "USD",
            kasaParaBirimi: "TRY", kasaTutari: 0m, kurDegeri: 40m));
    }

    [Fact]
    public void SatisOdeme_olustur_kur_degeri_negatifse_red()
    {
        Assert.Throws<DomainDogrulamaException>(() => SatisOdeme.Olustur(
            kasaId: 1, tutar: 100m, paraBirimi: "USD",
            kasaParaBirimi: "TRY", kasaTutari: 4000m, kurDegeri: -1m));
    }

    [Fact]
    public void AlisOdeme_de_satis_ile_simetrik_calisir()
    {
        var (tutar, kur) = KurKurallari.ParaBirimiCevir(100m, "USD", "TRY", 40m, 40.5m);
        var odeme = AlisOdeme.Olustur(
            kasaId: 1, tutar: 100m, paraBirimi: "USD",
            kasaParaBirimi: "TRY", kasaTutari: tutar, kurDegeri: kur);

        Assert.Equal(100m, odeme.Tutar);
        Assert.Equal(4000m, odeme.KasaTutari);
        Assert.Equal(40m, odeme.KurDegeri);
    }

    [Fact]
    public void Ayni_para_biriminde_dogrudan_tutar_kullanilir_donusum_yapilmaz()
    {
        var odeme = SatisOdeme.Olustur(
            kasaId: 1, tutar: 500m, paraBirimi: "TRY",
            kasaParaBirimi: "TRY", kasaTutari: 500m, kurDegeri: null);

        Assert.Equal(odeme.Tutar, odeme.KasaTutari);
        Assert.Null(odeme.KurDegeri);
    }
}
