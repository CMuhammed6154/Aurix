using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

public class UrunKurallariTests
{
    [Fact]
    public void HasGram_10_gram_916_milyem()
    {
        var has = UrunKurallari.HasGramHesapla(10m, 0.916667m);
        Assert.Equal(9.166670m, has);
    }

    [Fact]
    public void HasGram_10_gram_995_milyem()
    {
        var has = UrunKurallari.HasGramHesapla(10m, 0.995m);
        Assert.Equal(9.950000m, has);
    }

    [Fact]
    public void HasGram_10_gram_750_milyem()
    {
        var has = UrunKurallari.HasGramHesapla(10m, 0.750m);
        Assert.Equal(7.500000m, has);
    }

    [Fact]
    public void HasGram_sifir_gram_sifir_doner()
    {
        var has = UrunKurallari.HasGramHesapla(0m, 0.916m);
        Assert.Equal(0m, has);
    }

    [Fact]
    public void HasGram_negatif_gram_red()
    {
        Assert.Throws<DomainDogrulamaException>(() => UrunKurallari.HasGramHesapla(-1m, 0.916m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1.5)]
    [InlineData(-0.5)]
    public void HasGram_gecersiz_milyem_red(double milyem)
    {
        Assert.Throws<DomainDogrulamaException>(() => UrunKurallari.HasGramHesapla(10m, (decimal)milyem));
    }

    [Fact]
    public void HasGram_gram_veya_milyem_yoksa_null()
    {
        Assert.Null(UrunKurallari.HasGramHesapla(null, 0.916m));
        Assert.Null(UrunKurallari.HasGramHesapla(10m, null));
        Assert.Null(UrunKurallari.HasGramHesapla(null, null));
    }

    [Fact]
    public void UrunOlusturDto_HasGram_alani_yok()
    {
        Assert.Null(typeof(UrunOlusturDto).GetProperty("HasGram"));
        Assert.Null(typeof(UrunGuncelleDto).GetProperty("HasGram"));
    }

    [Fact]
    public void Urun_olustur_sunucuda_hesaplanan_hasGram_ile_tutarli()
    {
        var hesaplanan = UrunKurallari.HasGramHesapla(10m, 0.916667m);
        var urun = Urun.Olustur(
            firmaId: 1,
            urunNo: "UR000001",
            urunAdi: "Bilezik",
            urunTipi: "Taki",
            olusturanKullaniciId: 1,
            madenId: 1,
            ayarId: 1,
            ayarMadenId: 1,
            gram: 10m,
            hasGram: hesaplanan);

        Assert.Equal(hesaplanan, urun.HasGram);
        Assert.Equal(9.166670m, urun.HasGram);
    }

    [Fact]
    public void Urun_guncelle_gram_degisince_hasGram_yeniden_hesaplanmis_deger_ile_tutarli()
    {
        var urun = Urun.Olustur(
            firmaId: 1,
            urunNo: "UR000001",
            urunAdi: "Bilezik",
            urunTipi: "Taki",
            olusturanKullaniciId: 1,
            madenId: 1,
            ayarId: 1,
            ayarMadenId: 1,
            gram: 10m,
            hasGram: UrunKurallari.HasGramHesapla(10m, 0.916667m));

        var yeniGram = 20m;
        var yeniHesaplanan = UrunKurallari.HasGramHesapla(yeniGram, 0.750m);
        urun.BilgileriGuncelle(
            urunAdi: "Bilezik",
            urunTipi: "Taki",
            guncelleyenKullaniciId: 1,
            madenId: 1,
            ayarId: 2,
            ayarMadenId: 1,
            gram: yeniGram,
            hasGram: yeniHesaplanan);

        Assert.Equal(15m, urun.HasGram);
    }

    [Fact]
    public void Satis_kalemi_gram_belirtmezse_urun_kartindan_dogru_hasGram_turer()
    {
        var urunHasGram = UrunKurallari.HasGramHesapla(10m, 0.916667m);
        var (gram, has) = StokHareketKurallari.HareketAgirliklariniCoz(
            miktar: 1m,
            kalemGram: null,
            kalemHasGram: null,
            urunKartGram: 10m,
            urunKartHasGram: urunHasGram);

        Assert.Equal(10.0000m, gram);
        Assert.Equal(9.1667m, has);
    }

    [Fact]
    public void Satis_kalemi_iki_adet_urun_kartindan_orantili_hasGram_turer()
    {
        var urunHasGram = UrunKurallari.HasGramHesapla(10m, 0.750m);
        var (gram, has) = StokHareketKurallari.HareketAgirliklariniCoz(
            miktar: 2m,
            kalemGram: null,
            kalemHasGram: null,
            urunKartGram: 10m,
            urunKartHasGram: urunHasGram);

        Assert.Equal(20.0000m, gram);
        Assert.Equal(15.0000m, has);
    }
}
