using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class CariDomainKurallariTests
{
    [Fact]
    public void Cari_Olustur_kisi_adsoyad_zorunlu()
    {
        var cari = Cari.Olustur(
            10,
            "CR000001",
            CariTipleri.Kisi,
            olusturanKullaniciId: 5,
            adSoyad: "Ahmet Yılmaz");

        Assert.Equal(10, cari.FirmaId);
        Assert.Equal("CR000001", cari.CariNo);
        Assert.Equal(CariTipleri.Kisi, cari.CariTipi);
        Assert.Equal("Ahmet Yılmaz", cari.AdSoyad);
        Assert.Equal("Ahmet Yılmaz", cari.GorunenAd);
        Assert.True(cari.AktifMi);
    }

    [Fact]
    public void Cari_Olustur_firma_firmaadi_zorunlu()
    {
        var cari = Cari.Olustur(
            1,
            "CR000002",
            CariTipleri.Firma,
            1,
            firmaAdi: "Altın Ticaret",
            unvan: "Altın Ticaret A.Ş.");

        Assert.Equal("Altın Ticaret", cari.FirmaAdi);
        Assert.Equal("Altın Ticaret A.Ş.", cari.Unvan);
        Assert.Equal("Altın Ticaret", cari.GorunenAd);
        Assert.Equal(string.Empty, cari.AdSoyad);
    }

    [Fact]
    public void Cari_Olustur_kisi_adsiz_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Cari.Olustur(1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "  "));
    }

    [Fact]
    public void Cari_Olustur_gecersiz_tip_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Cari.Olustur(1, "CR000001", "Musteri", 1, adSoyad: "A"));
    }

    [Fact]
    public void Cari_BilgileriGuncelle_pasifte_hata()
    {
        var cari = Cari.Olustur(1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "A");
        cari.PasifeAl(1);
        Assert.Throws<DomainKuralIhlaliException>(() =>
            cari.BilgileriGuncelle(CariTipleri.Kisi, 1, adSoyad: "B"));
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
        var cari = Cari.Olustur(1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "A");
        cari.Id = 5;
        var hareket = CariHareket.Olustur(1, 2, 5, DateTime.UtcNow, CariHareketTipleri.Borc, 10, 0, 1);
        hareket.AktifCariIcinDogrula(cari);

        var baskaFirmaCari = Cari.Olustur(99, "CR000001", CariTipleri.Kisi, 1, adSoyad: "X");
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
    public void CariNoBicimle_ve_unvan_opsiyonel()
    {
        Assert.Equal("CR000001", CariKurallari.CariNoBicimle(1));
        Assert.Equal("CR000042", CariKurallari.CariNoBicimle(42));
        CariKurallari.UnvanDogrula("");
        CariKurallari.UnvanDogrula(null);
        Assert.Throws<DomainDogrulamaException>(() => CariKurallari.UnvanDogrula(new string('x', 251)));
    }

    [Fact]
    public void Cari_SilinebilirOlmali_hareket_varsa_reddedilir()
    {
        CariKurallari.SilinebilirOlmali(false);
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => CariKurallari.SilinebilirOlmali(true));
        Assert.Contains("ticari işlemlerde kullanıldığı için silinemez", ex.Message);
    }
}
