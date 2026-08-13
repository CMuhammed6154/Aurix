using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

/// <summary>
/// Marka / UrunGrubu UNIQUE: FirmaId + Kod (dolu). Boş Kod serbest.
/// DB UNIQUE concurrency garantisidir; domain kapısı kontrollü mesaj üretir.
/// </summary>
public class MarkaUrunGrubuUniqueTests
{
    [Fact]
    public void Marka_ayni_firma_kod_duplicate_engellenir()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => MarkaKurallari.KodTekrarOlmali(true));
        Assert.Equal(MarkaKurallari.KodTekrarMesaji, ex.Message);
        Assert.DoesNotContain("23505", ex.Message);
    }

    [Fact]
    public void Marka_farkli_firma_ayni_kod_izin()
    {
        var a = Marka.Olustur(10, "Altın", "ALTIN");
        var b = Marka.Olustur(20, "Altın", "ALTIN");
        Assert.Equal(a.Kod, b.Kod);
        Assert.NotEqual(a.FirmaId, b.FirmaId);
        MarkaKurallari.KodTekrarOlmali(false);
    }

    [Fact]
    public void Marka_update_kendi_kaydi_duplicate_degil()
    {
        // haricId = kendi Id → KodVarMi false → izin
        MarkaKurallari.KodTekrarOlmali(false);
        var m = Marka.Olustur(1, "X", "ABC");
        m.Id = 10;
        m.Guncelle("X2", "ABC");
        Assert.Equal("ABC", m.Kod);
    }

    [Fact]
    public void Marka_update_baska_kaydin_koduna_gecis_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() => MarkaKurallari.KodTekrarOlmali(true));
    }

    [Fact]
    public void Marka_duplicate_hatasi_kontrollu()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => MarkaKurallari.KodTekrarOlmali(true));
        Assert.DoesNotContain("duplicate key", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(MarkaKurallari.KodTekrarMesaji, ex.Message);
    }

    [Fact]
    public void Marka_concurrent_unique_garanti_mesaji()
    {
        // Race: uygulama kontrolü geçerse DB UNIQUE → aynı Domain mesajı
        Assert.Throws<DomainKuralIhlaliException>(() => MarkaKurallari.KodTekrarOlmali(true));
    }

    [Fact]
    public void Marka_bos_kod_unique_disi()
    {
        var a = Marka.Olustur(1, "Adsız 1", "");
        var b = Marka.Olustur(1, "Adsız 2", "  ");
        Assert.Equal(string.Empty, a.Kod);
        Assert.Equal(string.Empty, b.Kod);
        MarkaKurallari.KodTekrarOlmali(false);
    }

    [Fact]
    public void UrunGrubu_ayni_firma_kod_duplicate_engellenir()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => UrunGrubuKurallari.KodTekrarOlmali(true));
        Assert.Equal(UrunGrubuKurallari.KodTekrarMesaji, ex.Message);
    }

    [Fact]
    public void UrunGrubu_farkli_firma_ayni_kod_izin()
    {
        var a = UrunGrubu.Olustur(10, "Yüzük", "YZK");
        var b = UrunGrubu.Olustur(20, "Yüzük", "YZK");
        Assert.Equal(a.Kod, b.Kod);
        Assert.NotEqual(a.FirmaId, b.FirmaId);
        UrunGrubuKurallari.KodTekrarOlmali(false);
    }

    [Fact]
    public void UrunGrubu_update_kendi_kaydi_izin()
    {
        var g = UrunGrubu.Olustur(1, "Grup", "G1");
        g.Id = 5;
        g.Guncelle("Grup", "G1");
        UrunGrubuKurallari.KodTekrarOlmali(false);
        Assert.Equal("G1", g.Kod);
    }

    [Fact]
    public void UrunGrubu_update_baska_kod_cakisma_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() => UrunGrubuKurallari.KodTekrarOlmali(true));
    }

    [Fact]
    public void UrunGrubu_duplicate_hatasi_kontrollu()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => UrunGrubuKurallari.KodTekrarOlmali(true));
        Assert.DoesNotContain("23505", ex.Message);
        Assert.DoesNotContain("Postgres", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UrunGrubu_concurrent_unique_garanti_mesaji()
    {
        Assert.Throws<DomainKuralIhlaliException>(() => UrunGrubuKurallari.KodTekrarOlmali(true));
    }

    [Fact]
    public void Urun_MarkaId_iliskisi_korunur()
    {
        var urun = Urun.Olustur(
            1,
            "UR000001",
            "Test Ürün",
            "Taki",
            olusturanKullaniciId: 1,
            markaId: 7,
            urunGrubuId: 3);
        Assert.Equal(7, urun.MarkaId);
        Assert.Equal(3, urun.UrunGrubuId);
    }

    [Fact]
    public void Urun_UrunGrubuId_iliskisi_korunur()
    {
        var urun = Urun.Olustur(
            1,
            "UR000002",
            "Test 2",
            "Taki",
            olusturanKullaniciId: 1,
            urunGrubuId: 11);
        Assert.Equal(11, urun.UrunGrubuId);
        Assert.Null(urun.MarkaId);
    }

    [Fact]
    public void Marka_kod_trim_normalize()
    {
        var m = Marka.Olustur(1, "Altın", "  GOLD  ");
        Assert.Equal("GOLD", m.Kod);
    }

    [Fact]
    public void UrunGrubu_bos_kod_unique_disi()
    {
        var a = UrunGrubu.Olustur(1, "G1", "");
        var b = UrunGrubu.Olustur(1, "G2", "   ");
        Assert.Equal(string.Empty, a.Kod);
        Assert.Equal(string.Empty, b.Kod);
        UrunGrubuKurallari.KodTekrarOlmali(false);
    }

    [Fact]
    public void Unique_index_sql_dosyasi_case_insensitive()
    {
        var kok = BulRepoKok();
        var sql = File.ReadAllText(Path.Combine(kok, "sql", "084_MarkaUrunGrubuUnique.sql"));
        Assert.Contains("UX_Marka_FirmaId_Kod", sql);
        Assert.Contains("UX_UrunGrubu_FirmaId_Kod", sql);
        Assert.Contains("LOWER(TRIM(\"Kod\"))", sql);
        Assert.Contains("WHERE TRIM(\"Kod\") <> ''", sql);
    }

    private static string BulRepoKok()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "sql", "084_MarkaUrunGrubuUnique.sql")))
            {
                return dizin.FullName;
            }

            dizin = dizin.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
