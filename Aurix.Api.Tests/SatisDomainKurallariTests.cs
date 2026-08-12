using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class SatisDomainKurallariTests
{
    [Fact]
    public void Satis_olustur_taslak()
    {
        var s = Satis.Olustur(1, 2, DateTime.UtcNow, "try", 5, cariId: 9, indirimTutari: 10);
        Assert.Equal(SatisDurumlari.Taslak, s.Durum);
        Assert.Equal("TRY", s.ParaBirimi);
        Assert.Equal(9, s.CariId);
    }

    [Fact]
    public void Satir_toplami_ve_belge()
    {
        var s1 = SatisKurallari.SatirToplamiHesapla(2, 100, 20);
        Assert.Equal(180, s1);
        var (ara, genel) = SatisKurallari.BelgeToplamiHesapla([180, 50], 30);
        Assert.Equal(230, ara);
        Assert.Equal(200, genel);
    }

    [Fact]
    public void Odeme_eslesmeli()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            SatisKurallari.OdemeToplamiEslesmeli(100, 90));
        SatisKurallari.OdemeToplamiEslesmeli(100, 100);
    }

    [Fact]
    public void Tamamla_ve_iptal_akis()
    {
        var s = Satis.Olustur(1, 2, DateTime.UtcNow, "TRY", 1);
        s.ToplamlariAta(100, 100);
        s.Tamamla(1);
        Assert.Equal(SatisDurumlari.Tamamlandi, s.Durum);
        s.IptalEt(1);
        Assert.Equal(SatisDurumlari.Iptal, s.Durum);
        Assert.Throws<DomainKuralIhlaliException>(() => s.IptalEt(1));
    }

    [Fact]
    public void Taslak_degilse_duzenlenemez()
    {
        var s = Satis.Olustur(1, 2, DateTime.UtcNow, "TRY", 1);
        s.ToplamlariAta(50, 50);
        s.Tamamla(1);
        Assert.Throws<DomainKuralIhlaliException>(() =>
            s.BilgileriGuncelle(DateTime.UtcNow, null, 0, null, 1));
    }

    [Fact]
    public void Kalem_olustur()
    {
        var k = SatisKalem.Olustur(5, 1, 1000, 1, gram: 10, hasGram: 9);
        Assert.Equal(1000, k.SatirToplami);
        Assert.Equal(10, k.Gram);
    }

    [Fact]
    public void SatisNo_bicim()
    {
        Assert.Equal("SF000001", SatisKurallari.SatisNoBicimle(1));
    }

    [Fact]
    public void Coklu_kalem_indirim()
    {
        var a = SatisKurallari.SatirToplamiHesapla(1, 50000, 0);
        var b = SatisKurallari.SatirToplamiHesapla(1, 50000, 0);
        var (ara, genel) = SatisKurallari.BelgeToplamiHesapla([a, b], 5000);
        Assert.Equal(100000, ara);
        Assert.Equal(95000, genel);
    }

    [Fact]
    public void Yetersiz_stok_kurali_stok_tipi()
    {
        Assert.True(StokHareketTipleri.BakiyeAzaltirMi(StokHareketTipleri.SatisCikisi));
        Assert.True(StokHareketTipleri.BakiyeArtirirMi(StokHareketTipleri.IadeGirisi));
    }
}
