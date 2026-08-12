using Aurix.Application.Authorization;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Helpers;

namespace Aurix.Api.Tests;

public class YetkiKodlariTests
{
    [Fact]
    public void Format_Modul_Islem()
    {
        Assert.Equal("Cari.Goruntule", YetkiKodlari.Cari.Goruntule);
        Assert.Equal("Stok.Hareket", YetkiKodlari.Stok.Hareket);
        Assert.Equal("Satis.Olustur", YetkiKodlari.Satis.Olustur);
    }

    [Fact]
    public void ErpYetkiKatalogu_temel_modulleri_icerir()
    {
        Assert.Contains(YetkiKodlari.Cari.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Stok.Hareket, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Alis.Olustur, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Alis.Iptal, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Satis.Olustur, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Kur.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Kur.GecmisGoruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Kasa.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Kasa.Hareket, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Kasa.Transfer, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
    }

    [Fact]
    public void SayfadanUret_stok_degistir_hareket_ekler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("STOK", gorebilirMi: true, degistirebilirMi: true).ToList();
        Assert.Contains(YetkiKodlari.Stok.Goruntule, kodlar);
        Assert.Contains(YetkiKodlari.Stok.Hareket, kodlar);
        Assert.Contains(YetkiKodlari.Stok.Giris, kodlar);
        Assert.Contains(YetkiKodlari.Stok.Cikis, kodlar);
        Assert.Contains("STOK_DUZENLE", kodlar);
    }

    [Fact]
    public void SayfadanUret_satis_olustur_ekler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("SATIS", true, true).ToList();
        Assert.Contains(YetkiKodlari.Satis.Olustur, kodlar);
    }

    [Fact]
    public void SayfadanUret_alis_olustur_ve_iptal_ekler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("ALIS", true, true).ToList();
        Assert.Contains(YetkiKodlari.Alis.Olustur, kodlar);
        Assert.Contains(YetkiKodlari.Alis.Iptal, kodlar);
    }

    [Fact]
    public void SayfadanUret_kur_gecmis_ekler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("KUR", true, true).ToList();
        Assert.Contains(YetkiKodlari.Kur.Goruntule, kodlar);
        Assert.Contains(YetkiKodlari.Kur.GecmisGoruntule, kodlar);
        Assert.Contains(YetkiKodlari.Kur.Ekle, kodlar);
    }

    [Fact]
    public void Esdegerler_v1_ve_legacy()
    {
        var es = YetkiKodlari.Esdegerler(YetkiKodlari.Cari.Goruntule).ToList();
        Assert.Contains("Cari.Goruntule", es);
        Assert.Contains("CARI_GORUNTULE", es);
    }

    [Fact]
    public void ModulAdiAl_yetkiden_modul()
    {
        Assert.Equal("Cari", YetkiKodlari.ModulAdiAl(YetkiKodlari.Cari.Ekle));
        Assert.Equal("Stok", YetkiKodlari.ModulAdiAl("STOK_DUZENLE"));
    }

    [Fact]
    public void ErpVarsayilanRoller_seed_listesi()
    {
        Assert.Contains(ErpVarsayilanRoller.FirmaYonetici, ErpVarsayilanRoller.SeedRolleri);
        Assert.Contains(ErpVarsayilanRoller.SatisPersoneli, ErpVarsayilanRoller.SeedRolleri);
        Assert.Contains(ErpVarsayilanRoller.DepoPersoneli, ErpVarsayilanRoller.SeedRolleri);
        Assert.Contains(ErpVarsayilanRoller.Muhasebe, ErpVarsayilanRoller.SeedRolleri);
        Assert.Contains(ErpVarsayilanRoller.FirmaYonetici, YetkiSeviyeleri.FirmaYoneticiRolleri);
    }
}

public class LisansModulYardimcisiTests
{
    [Fact]
    public void Bos_liste_tum_moduller_acik()
    {
        Assert.True(LisansModulYardimcisi.ModulAktifMi([], "Cari"));
    }

    [Fact]
    public void Liste_kisitliysa_modul_kontrol()
    {
        var liste = new[] { "Cari", "Satış" };
        Assert.True(LisansModulYardimcisi.ModulAktifMi(liste, "Cari"));
        Assert.True(LisansModulYardimcisi.YetkiIcinModulAktifMi(liste, YetkiKodlari.Satis.Olustur));
        Assert.False(LisansModulYardimcisi.ModulAktifMi(liste, "Stok"));
    }
}
