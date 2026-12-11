using System.Security.Claims;
using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;
using Aurix.Infrastructure.Helpers;

namespace Aurix.Api.Tests;

/// <summary>Rol yetkileri: Ekle/Güncelle/Sil ayrımı ve alt sayfa (Kasa → Masraf vb.) yetkileri.</summary>
public class AltSayfaYetkiTests
{
    private static ClaimsPrincipal Kullanici(params string[] yetkiler) =>
        new(new ClaimsIdentity(yetkiler.Select(y => new Claim("Yetki", y)), "test"));

    [Fact]
    public void SayfadanUret_YalnizEkle_GuncelleVeSilUretmez()
    {
        var kodlar = YetkiKodlari.SayfadanUret("CARI", true, ekleyebilirMi: true, guncelleyebilirMi: false, silebilirMi: false).ToList();

        Assert.Contains("Cari.Ekle", kodlar);
        Assert.DoesNotContain("Cari.Guncelle", kodlar);
        Assert.DoesNotContain("Cari.Sil", kodlar);
        Assert.DoesNotContain("CARI_DUZENLE", kodlar);
    }

    [Fact]
    public void SayfadanUret_UcuBirlikte_EskiDuzenleKodunuDaUretir()
    {
        var kodlar = YetkiKodlari.SayfadanUret("CARI", true, true, true, true).ToList();

        Assert.Contains("CARI_DUZENLE", kodlar);
        Assert.Contains("Cari.Ekle", kodlar);
        Assert.Contains("Cari.Guncelle", kodlar);
        Assert.Contains("Cari.Sil", kodlar);
    }

    [Fact]
    public void SayfadanUret_EskiImza_DegistirebilirUceUygulanir()
    {
        var eski = YetkiKodlari.SayfadanUret("KASA", true, true).OrderBy(x => x).ToList();
        var yeni = YetkiKodlari.SayfadanUret("KASA", true, true, true, true).OrderBy(x => x).ToList();

        Assert.Equal(yeni, eski);
    }

    [Theory]
    [InlineData("Cari.Sil", "Cari.Ekle")]
    [InlineData("Cari.Sil", "Cari.Guncelle")]
    [InlineData("Cari.Ekle", "Cari.Sil")]
    [InlineData("Cari.Guncelle", "Cari.Ekle")]
    public void Esdegerler_EkleGuncelleSil_BirbirininYerineGecmez(string gereken, string mevcut)
    {
        Assert.False(KimlikYardimcisi.YetkiVarMi(Kullanici(mevcut), gereken));
    }

    [Fact]
    public void Esdegerler_EskiBirlesikDuzenleKodu_HalaKabulEdilir()
    {
        Assert.True(KimlikYardimcisi.YetkiVarMi(Kullanici("CARI_DUZENLE"), "Cari.Sil"));
    }

    [Fact]
    public void Esdegerler_Hareket_EkleYetkisiylePaylasilir()
    {
        Assert.True(KimlikYardimcisi.YetkiVarMi(Kullanici("Kasa.Ekle"), YetkiKodlari.Kasa.Hareket));
        Assert.False(KimlikYardimcisi.YetkiVarMi(Kullanici("Kasa.Sil"), YetkiKodlari.Kasa.Hareket));
    }

    [Fact]
    public void AltSayfaKodu_YalnizKendisiGecerlidir()
    {
        Assert.True(KimlikYardimcisi.YetkiVarMi(Kullanici("Kasa.Masraf.Ekle"), "Kasa.Masraf.Ekle"));
        Assert.False(KimlikYardimcisi.YetkiVarMi(Kullanici("Kasa.Ekle", "Kasa.Goruntule", "KASA_DUZENLE"), "Kasa.Masraf.Ekle"));
        Assert.Equal("Kasa", YetkiKodlari.ModulAdiAl("Kasa.Masraf.Ekle"));
    }

    [Theory]
    [InlineData("GET", "Goruntule")]
    [InlineData("POST", "Ekle")]
    [InlineData("PUT", "Guncelle")]
    [InlineData("PATCH", "Guncelle")]
    [InlineData("DELETE", "Sil")]
    public void AltSayfaAttribute_HttpYonteminiAksiyonaCevirir(string yontem, string beklenen)
    {
        Assert.Equal(beklenen, FirmaAltSayfaYetkiAttribute.AksiyonAl(yontem));
    }

    [Fact]
    public void Hesapla_EskiRol_AltSayfalarAnaSayfaYetkisiniIzler()
    {
        var kodlar = FirmaYetkiHesaplayici.Hesapla([(1, "KASA", null, true, true, true, true)]);

        Assert.Contains("Kasa.Masraf.Goruntule", kodlar);
        Assert.Contains("Kasa.Masraf.Ekle", kodlar);
        Assert.Contains("Kasa.GunSonu.Sil", kodlar);
        Assert.DoesNotContain("Cari.Kvkk.Goruntule", kodlar);
    }

    [Fact]
    public void Hesapla_EskiRolSadeceGorebilir_AltSayfadaYazmaYok()
    {
        var kodlar = FirmaYetkiHesaplayici.Hesapla([(1, "KASA", null, true, false, false, false)]);

        Assert.Contains("Kasa.Masraf.Goruntule", kodlar);
        Assert.DoesNotContain("Kasa.Masraf.Ekle", kodlar);
    }

    [Fact]
    public void Hesapla_AcikMod_YalnizKayitliAltSayfalarGecerli()
    {
        var kodlar = FirmaYetkiHesaplayici.Hesapla(
        [
            (1, "KASA", null, true, true, true, true),
            (1, "KASA.MASRAF", "KASA", true, true, false, false),
            (1, "KASA.GUNSONU", "KASA", false, false, false, false),
        ]);

        Assert.Contains("Kasa.Masraf.Goruntule", kodlar);
        Assert.Contains("Kasa.Masraf.Ekle", kodlar);
        Assert.DoesNotContain("Kasa.Masraf.Guncelle", kodlar);
        Assert.DoesNotContain("Kasa.GunSonu.Goruntule", kodlar);
        Assert.DoesNotContain("Kasa.Karma.Goruntule", kodlar);
        // Ana sayfa yetkisi alt sayfalardan bağımsız sürer.
        Assert.Contains("Kasa.Goruntule", kodlar);
    }

    [Fact]
    public void Hesapla_SadeceAltSayfa_AnaSayfaYetkisiVermez()
    {
        var kodlar = FirmaYetkiHesaplayici.Hesapla([(1, "KASA.MASRAF", "KASA", true, true, false, false)]);

        Assert.Contains("Kasa.Masraf.Ekle", kodlar);
        Assert.DoesNotContain("Kasa.Goruntule", kodlar);
        Assert.DoesNotContain("Kasa.Ekle", kodlar);
    }

    [Fact]
    public void Hesapla_BirdenFazlaRol_YetkilerBirlesir()
    {
        var kodlar = FirmaYetkiHesaplayici.Hesapla(
        [
            (1, "CARI", null, true, false, false, false),
            (2, "CARI", null, true, true, false, false),
        ]);

        Assert.Contains("Cari.Goruntule", kodlar);
        Assert.Contains("Cari.Ekle", kodlar);
        Assert.DoesNotContain("Cari.Sil", kodlar);
    }

    [Fact]
    public void AltSayfaKatalogu_Migrasyon117SqlIleUyumlu()
    {
        var sql = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 117).Sql;

        foreach (var alt in YetkiKodlari.AltSayfalar)
        {
            Assert.Contains($"'{alt.SayfaKodu}'", sql, StringComparison.Ordinal);
            Assert.Contains($"'{alt.UstSayfaKodu}'", sql, StringComparison.Ordinal);
        }

        Assert.Contains("ADD COLUMN IF NOT EXISTS \"EkleyebilirMi\"", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("SistemVersiyon", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("UPDATE ", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void AltSayfaKatalogu_KodlariBenzersizVeRotalariTanimli()
    {
        var kodlar = YetkiKodlari.AltSayfalar.Select(a => a.SayfaKodu).ToList();
        Assert.Equal(kodlar.Count, kodlar.Distinct().Count());
        Assert.All(YetkiKodlari.AltSayfalar, a =>
        {
            Assert.StartsWith("api/", a.RotaOnEki);
            Assert.Contains(a.UstSayfaKodu, YetkiKodlari.ErpModuller.Select(m => m.ToUpperInvariant()));
        });
    }
}
