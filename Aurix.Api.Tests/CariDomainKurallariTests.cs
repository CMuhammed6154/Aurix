using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class CariDomainKurallariTests
{
    [Fact]
    public void Cari_Olustur_firma_bazli_sube_yok()
    {
        var cari = Cari.Olustur(10, "CR-1", "Altın Ticaret", CariTipleri.Musteri, olusturanKullaniciId: 5);

        Assert.Equal(10, cari.FirmaId);
        Assert.Equal("CR-1", cari.CariKodu);
        Assert.Equal(CariTipleri.Musteri, cari.CariTipi);
        Assert.True(cari.AktifMi);
        Assert.True(cari.MusteriIslemineUygunMu);
        Assert.False(cari.TedarikciIslemineUygunMu);
    }

    [Fact]
    public void CariTipi_HerIkisi_her_iki_isleme_uygun()
    {
        var tip = CariTipi.Olustur(CariTipleri.HerIkisi);
        Assert.True(tip.MusteriIslemineUygunMu);
        Assert.True(tip.TedarikciIslemineUygunMu);
    }

    [Fact]
    public void Cari_Olustur_gecersiz_tip_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Cari.Olustur(1, "A", "B", "XYZ", 1));
    }

    [Fact]
    public void Cari_BilgileriGuncelle_pasifte_hata()
    {
        var cari = Cari.Olustur(1, "A", "B", CariTipleri.Musteri, 1);
        cari.PasifeAl(1);
        Assert.Throws<DomainKuralIhlaliException>(() =>
            cari.BilgileriGuncelle("A", "B", CariTipleri.Musteri, 1));
    }

    [Fact]
    public void CariHareket_Olustur_firma_sube_kullanici_zorunlu()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            CariHareket.Olustur(
                firmaId: 1,
                subeId: 0,
                cariId: 5,
                hareketTarihi: DateTime.UtcNow,
                hareketTipi: CariHareketTipleri.Borc,
                borc: 100,
                alacak: 0,
                olusturanKullaniciId: 1));
    }

    [Fact]
    public void CariHareket_Olustur_gecerli_baglam()
    {
        var hareket = CariHareket.Olustur(
            firmaId: 1,
            subeId: 2,
            cariId: 5,
            hareketTarihi: DateTime.UtcNow.Date,
            hareketTipi: CariHareketTipleri.Tahsilat,
            borc: 0,
            alacak: 250.5m,
            olusturanKullaniciId: 9);

        Assert.Equal(1, hareket.FirmaId);
        Assert.Equal(2, hareket.SubeId);
        Assert.Equal(5, hareket.CariId);
        Assert.Equal(-250.5m, hareket.NetBakiyeKatki);
    }

    [Fact]
    public void CariHareket_aktif_cari_firma_uyumu()
    {
        var cari = Cari.Olustur(1, "A", "B", CariTipleri.Musteri, 1);
        cari.Id = 5;
        var hareket = CariHareket.Olustur(1, 2, 5, DateTime.UtcNow, CariHareketTipleri.Borc, 10, 0, 1);
        hareket.AktifCariIcinDogrula(cari);

        var baskaFirmaCari = Cari.Olustur(99, "X", "Y", CariTipleri.Musteri, 1);
        baskaFirmaCari.Id = 5;
        Assert.Throws<DomainKuralIhlaliException>(() =>
            hareket.AktifCariIcinDogrula(baskaFirmaCari));
    }

    [Fact]
    public void CariAdres_ve_Yetkili_olustur()
    {
        var adres = CariAdres.Olustur(3, CariAdresTipleri.Fatura, "Cadde 1", "İstanbul", "Kadıköy", true);
        Assert.Equal(3, adres.CariId);
        Assert.True(adres.VarsayilanMi);

        var yetkili = CariYetkili.Olustur(3, "Ayşe Yılmaz", "0532", "a@b.com");
        Assert.Equal("Ayşe Yılmaz", yetkili.AdSoyad);
        Assert.Throws<DomainDogrulamaException>(() => CariYetkili.Olustur(3, "  "));
    }

    [Fact]
    public void CariKurallari_bos_kod_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => CariKurallari.CariKoduDogrula("  "));
        Assert.Throws<DomainDogrulamaException>(() => CariKurallari.UnvanDogrula(""));
    }
}
