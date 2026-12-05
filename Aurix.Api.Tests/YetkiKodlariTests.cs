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
        Assert.Contains(YetkiKodlari.Banka.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Banka.Hareket, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Banka.Transfer, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
    }

    [Fact]
    public void ErpModuller_banka_icerir()
    {
        Assert.Contains("Banka", YetkiKodlari.ErpModuller);
    }

    [Fact]
    public void SayfadanUret_banka_hareket_ve_transfer_ekler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("BANKA", gorebilirMi: true, degistirebilirMi: true).ToList();
        Assert.Contains(YetkiKodlari.Banka.Goruntule, kodlar);
        Assert.Contains(YetkiKodlari.Banka.HareketGoruntule, kodlar);
        Assert.Contains(YetkiKodlari.Banka.Hareket, kodlar);
        Assert.Contains(YetkiKodlari.Banka.Transfer, kodlar);
        Assert.Contains("BANKA_DUZENLE", kodlar);
    }

    [Fact]
    public void Esdegerler_banka_hareket_goruntule()
    {
        var es = YetkiKodlari.Esdegerler(YetkiKodlari.Banka.HareketGoruntule).ToList();
        Assert.Contains(YetkiKodlari.Banka.Goruntule, es);
        Assert.Contains("BANKA_GORUNTULE", es);
    }

    [Fact]
    public void ModulAdiAl_banka()
    {
        Assert.Equal("Banka", YetkiKodlari.ModulAdiAl(YetkiKodlari.Banka.Ekle));
        Assert.Equal("Banka", YetkiKodlari.ModulAdiAl("BANKA_DUZENLE"));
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

    [Fact]
    public void Tum_erp_modulleri_lisans_modul_secenekleri_arasindadir()
    {
        foreach (var modul in YetkiKodlari.ErpModuller)
        {
            Assert.Contains(modul, LisansModulYardimcisi.VarsayilanModuller);
        }

        Assert.Equal("Tamir", LisansModulYardimcisi.KanonikModulAdi("Tamir / Servis"));
        Assert.True(LisansModulYardimcisi.YetkiIcinModulAktifMi(["Cari", "Tamir"], YetkiKodlari.Tamir.Goruntule));
        Assert.False(LisansModulYardimcisi.YetkiIcinModulAktifMi(["Cari"], YetkiKodlari.Tamir.Goruntule));
    }

    [Fact]
    public void Merkez_migration_003_kisitli_paketlere_tamir_ekler_bos_listeye_dokunmaz()
    {
        var tanim = Aurix.Infrastructure.Database.Migrasyon.MerkezMigrasyonKayitDefteri.Gomulu
            .Single(m => m.Versiyon == 3);
        Assert.Equal("003_LisansPaketiTamirModulu.sql", tanim.DosyaAdi);
        Assert.Contains("jsonb_array_length(j) > 0", tanim.Sql);
        Assert.Contains("'[\"Tamir\"]'::JSONB", tanim.Sql);
        Assert.DoesNotContain("DELETE", tanim.Sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DROP", tanim.Sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Banka_varsayilan_modullerde_ve_lisansla_kisitlanabilir()
    {
        Assert.Contains("Banka", LisansModulYardimcisi.VarsayilanModuller);

        var liste = new[] { "Cari", "Kasa" };
        Assert.False(LisansModulYardimcisi.ModulAktifMi(liste, "Banka"));
        Assert.True(LisansModulYardimcisi.YetkiIcinModulAktifMi([.. liste, "Banka"], YetkiKodlari.Banka.Hareket));
    }
}
