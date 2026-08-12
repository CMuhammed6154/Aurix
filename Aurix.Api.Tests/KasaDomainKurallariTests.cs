using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class KasaDomainKurallariTests
{
    [Fact]
    public void Kasa_olustur_baslangic_bakiyesi_sifir()
    {
        var kasa = Kasa.Olustur(1, 2, "Ana Kasa", "ANA", "try", 10, "Açıklama");
        Assert.Equal(0, kasa.Bakiye);
        Assert.Equal("TRY", kasa.ParaBirimi);
        Assert.Equal("ANA", kasa.KasaKodu);
        Assert.True(kasa.AktifMi);
    }

    [Fact]
    public void Kasa_guncelle_ve_pasif()
    {
        var kasa = Kasa.Olustur(1, 2, "Ana", "A1", "TRY", 10);
        kasa.Guncelle("Ana Kasa", "A1", "x", 10);
        Assert.Equal("Ana Kasa", kasa.KasaAdi);
        kasa.PasifYap(10);
        Assert.False(kasa.AktifMi);
        kasa.AktifYap(10);
        Assert.True(kasa.AktifMi);
    }

    [Theory]
    [InlineData(KasaHareketTipleri.Tahsilat, true)]
    [InlineData(KasaHareketTipleri.KasaGirisi, true)]
    [InlineData(KasaHareketTipleri.TransferGirisi, true)]
    [InlineData(KasaHareketTipleri.IadeOdeme, true)]
    [InlineData(KasaHareketTipleri.AcilisBakiyesi, true)]
    [InlineData(KasaHareketTipleri.Duzeltme, true)]
    [InlineData(KasaHareketTipleri.Odeme, false)]
    [InlineData(KasaHareketTipleri.KasaCikisi, false)]
    [InlineData(KasaHareketTipleri.TransferCikisi, false)]
    [InlineData(KasaHareketTipleri.IadeTahsilat, false)]
    public void BakiyeArtirirMi_yon(string tip, bool artirir)
    {
        Assert.Equal(artirir, KasaHareketTipleri.BakiyeArtirirMi(tip));
        Assert.Equal(!artirir, KasaHareketTipleri.BakiyeAzaltirMi(tip));
    }

    [Fact]
    public void Giris_bakiye_artar()
    {
        var yeni = KasaHareketKurallari.YeniBakiyeHesapla(
            KasaHareketTipleri.KasaGirisi, 10000, 2000);
        Assert.Equal(12000, yeni);
    }

    [Fact]
    public void Cikis_bakiye_azalir()
    {
        var yeni = KasaHareketKurallari.YeniBakiyeHesapla(
            KasaHareketTipleri.KasaCikisi, 10000, 500);
        Assert.Equal(9500, yeni);
    }

    [Fact]
    public void Yetersiz_bakiye_cikis_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KasaHareketKurallari.YeniBakiyeHesapla(
                KasaHareketTipleri.KasaCikisi, 100, 150));
    }

    [Fact]
    public void Transfer_ayni_kasa_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KasaHareketKurallari.TransferKasalarıDogrula(5, 5));
    }

    [Fact]
    public void Hareket_bakiye_anliklari()
    {
        var kasa = Kasa.Olustur(1, 2, "K", "K1", "TRY", 1);
        kasa.HareketUygula(KasaHareketTipleri.AcilisBakiyesi, 1000, 1);
        Assert.Equal(1000, kasa.Bakiye);

        var hareket = KasaHareket.Olustur(
            1, 2, 1, KasaHareketTipleri.Tahsilat, 200, "TRY",
            DateTime.UtcNow, 1, cariId: 9);
        hareket.BakiyeAnliklariniAta(1000, 1200);
        Assert.Equal(1000, hareket.OncekiBakiye);
        Assert.Equal(1200, hareket.SonrakiBakiye);
        Assert.Equal(9, hareket.CariId);
    }

    [Fact]
    public void Tahsilat_cari_zorunlu()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KasaHareket.Olustur(
                1, 2, 1, KasaHareketTipleri.Tahsilat, 100, "TRY",
                DateTime.UtcNow, 1));
    }

    [Fact]
    public void Para_birimi_eslesmeli()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KasaHareketKurallari.ParaBirimiEslesmeli("TRY", "USD"));
    }

    [Fact]
    public void Bakiye_senaryosu_11500()
    {
        var b = 10000m;
        b = KasaHareketKurallari.YeniBakiyeHesapla(KasaHareketTipleri.Tahsilat, b, 2000);
        b = KasaHareketKurallari.YeniBakiyeHesapla(KasaHareketTipleri.Odeme, b, 500);
        Assert.Equal(11500, b);
    }

    [Fact]
    public void Cari_baglantili_tipler()
    {
        Assert.True(KasaHareketTipleri.CariBaglantiliMi(KasaHareketTipleri.Tahsilat));
        Assert.True(KasaHareketTipleri.CariBaglantiliMi(KasaHareketTipleri.Odeme));
        Assert.False(KasaHareketTipleri.CariBaglantiliMi(KasaHareketTipleri.KasaGirisi));
    }
}
