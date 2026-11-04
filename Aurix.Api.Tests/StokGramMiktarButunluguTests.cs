using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>Düzeltme 37 — Miktar / Gram / HasGram veri bütünlüğü.</summary>
public class StokGramMiktarButunluguTests
{
    [Fact]
    public void Gramli_giris_miktar_ve_gram_artar()
    {
        var (m, g, h) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.ManuelGiris,
            mevcutMiktar: 1,
            mevcutGram: 5,
            mevcutHasGram: 4,
            hareketMiktar: 2,
            hareketGram: 10,
            hareketHasGram: 8);
        Assert.Equal(3, m);
        Assert.Equal(15, g);
        Assert.Equal(12, h);
    }

    [Fact]
    public void Gramli_cikis_miktar_ve_gram_azalir()
    {
        var (m, g, h) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.SatisCikisi,
            mevcutMiktar: 5,
            mevcutGram: 20,
            mevcutHasGram: 18,
            hareketMiktar: 2,
            hareketGram: 8,
            hareketHasGram: 7);
        Assert.Equal(3, m);
        Assert.Equal(12, g);
        Assert.Equal(11, h);
    }

    [Fact]
    public void Miktarli_giris_gram_null_kalir()
    {
        var (m, g, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi,
            mevcutMiktar: 0,
            mevcutGram: null,
            mevcutHasGram: null,
            hareketMiktar: 3,
            hareketGram: null,
            hareketHasGram: null);
        Assert.Equal(3, m);
        Assert.Null(g);
    }

    [Fact]
    public void Miktarli_cikis_gram_null_kalir()
    {
        var (m, g, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.ManuelCikis,
            mevcutMiktar: 4,
            mevcutGram: null,
            mevcutHasGram: null,
            hareketMiktar: 1,
            hareketGram: null,
            hareketHasGram: null);
        Assert.Equal(3, m);
        Assert.Null(g);
    }

    [Fact]
    public void Satis_cikis_ve_iade_giris_gram_simetrik()
    {
        var (m1, g1, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.SatisCikisi, 10, 50m, null, 2, 12m, null);
        var (m2, g2, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeGirisi, m1, g1, null, 2, 12m, null);
        Assert.Equal(10, m2);
        Assert.Equal(50, g2);
    }

    [Fact]
    public void Alis_giris_ve_iade_cikis_gram_simetrik()
    {
        var (m1, g1, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi, 0, null, null, 1, 7.5m, null);
        var (m2, g2, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeCikisi, m1, g1, null, 1, 7.5m, null);
        Assert.Equal(0, m2);
        Assert.Equal(0, g2);
    }

    [Fact]
    public void Tamir_cikis_giris_gram_simetrik()
    {
        var (m1, g1, h1) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.TamirCikisi, 2, 14m, 12m, 1, 14m, 12m);
        var (m2, g2, h2) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.TamirGirisi, m1, g1, h1, 1, 14m, 12m);
        Assert.Equal(2, m2);
        Assert.Equal(14, g2);
        Assert.Equal(12, h2);
    }

    [Fact]
    public void Yetersiz_gram_cikis_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            StokHareketKurallari.YeniBakiyeHesapla(
                StokHareketTipleri.SatisCikisi,
                5, 3m, null, 1, 10m, null));
    }

    [Fact]
    public void Yetersiz_miktar_korunur()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            StokHareketKurallari.YeniBakiyeHesapla(
                StokHareketTipleri.ManuelCikis,
                1, 10m, null, 2, 5m, null));
    }

    [Fact]
    public void HasGram_tek_basina_red()
    {
        var ex = Assert.Throws<DomainDogrulamaException>(() =>
            StokHareketKurallari.HareketMiktarlariniDogrula(1, null, 5m));
        Assert.Contains("gram zorunludur", ex.Message);
    }

    [Fact]
    public void Negatif_miktar_hareket_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            StokHareketKurallari.HareketMiktarlariniDogrula(-1, 1, null));
    }

    [Fact]
    public void Negatif_gram_hareket_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            StokHareketKurallari.HareketMiktarlariniDogrula(1, -0.1m, null));
    }

    [Fact]
    public void Kalem_gram_yoksa_urun_karti_x_miktar()
    {
        var (g, h) = StokHareketKurallari.HareketAgirliklariniCoz(
            miktar: 2,
            kalemGram: null,
            kalemHasGram: null,
            urunKartGram: 5.25m,
            urunKartHasGram: 4.8m);
        Assert.Equal(10.5m, g);
        Assert.Equal(9.6m, h);
    }

    [Fact]
    public void Kalem_gram_varsa_urun_kartina_bakilmaz()
    {
        var (g, h) = StokHareketKurallari.HareketAgirliklariniCoz(
            2, 3m, 2m, urunKartGram: 99m, urunKartHasGram: 88m);
        Assert.Equal(3m, g);
        Assert.Equal(2m, h);
    }

    [Fact]
    public void Adet_urun_kart_gramsiz_null_kalir()
    {
        var (g, h) = StokHareketKurallari.HareketAgirliklariniCoz(
            5, null, null, null, null);
        Assert.Null(g);
        Assert.Null(h);
    }

    [Fact]
    public void Rounding_4_hane_away_from_zero()
    {
        var (g, _) = StokHareketKurallari.HareketAgirliklariniCoz(
            3, null, null, 1.11115m, null);
        Assert.Equal(3.3335m, g);
    }

    [Fact]
    public void Stok_bakiyesi_has_gramsiz_gram_zorunlu()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            StokKurallari.BakiyeleriDogrula(1, null, 1m));
    }

    [Fact]
    public void Satis_kalem_has_tek_basina_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            SatisKurallari.KalemDogrula(1, 1, null, 1m, 100, 0));
    }

    [Fact]
    public void Alis_kalem_has_tek_basina_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            AlisKurallari.KalemDogrula(1, 1, null, 1m, 100, 0));
    }
}
