using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C-16: Banka hesabı/hareket domain kuralları — Kasa ile aynı mimariyi (bakiye hesaplama,
/// hareket yönü, transfer, cari bağlantı zorunluluğu) takip eder; ayrıca IBAN doğrulaması içerir.
/// </summary>
public class BankaDomainKurallariTests
{
    // Yaygın örnek/doküman amaçlı Türkiye IBAN'ı (gerçek bir hesaba ait değildir).
    private const string OrnekGecerliIban = "TR330006100519786457841326";

    [Fact]
    public void BankaHesap_olustur_baslangic_bakiyesi_sifir()
    {
        var hesap = BankaHesap.Olustur(
            1, 2, "Ziraat Bankası", "İşletme Hesabı", OrnekGecerliIban, "try", 10,
            bankaSubeAdi: "Merkez", bankaSubeKodu: "1234", hesapNo: "999", aciklama: "Açıklama");

        Assert.Equal(0, hesap.Bakiye);
        Assert.Equal("TRY", hesap.ParaBirimi);
        Assert.Equal(OrnekGecerliIban, hesap.Iban);
        Assert.True(hesap.AktifMi);
    }

    [Fact]
    public void BankaHesap_guncelle_ve_pasif()
    {
        var hesap = BankaHesap.Olustur(1, 2, "Banka", "Hesap", OrnekGecerliIban, "TRY", 10);
        hesap.Guncelle("Banka A.Ş.", "Hesap 2", OrnekGecerliIban, "Merkez", "1", "1", "x", 10);
        Assert.Equal("Banka A.Ş.", hesap.BankaAdi);
        hesap.PasifYap(10);
        Assert.False(hesap.AktifMi);
        hesap.AktifYap(10);
        Assert.True(hesap.AktifMi);
    }

    [Theory]
    [InlineData(BankaHareketTipleri.GelenHavale, true)]
    [InlineData(BankaHareketTipleri.Tahsilat, true)]
    [InlineData(BankaHareketTipleri.TransferGirisi, true)]
    [InlineData(BankaHareketTipleri.AcilisBakiyesi, true)]
    [InlineData(BankaHareketTipleri.Duzeltme, true)]
    [InlineData(BankaHareketTipleri.GidenHavale, false)]
    [InlineData(BankaHareketTipleri.Odeme, false)]
    [InlineData(BankaHareketTipleri.TransferCikisi, false)]
    public void BakiyeArtirirMi_yon(string tip, bool artirir)
    {
        Assert.Equal(artirir, BankaHareketTipleri.BakiyeArtirirMi(tip));
        Assert.Equal(!artirir, BankaHareketTipleri.BakiyeAzaltirMi(tip));
    }

    [Fact]
    public void Giris_bakiye_artar()
    {
        var yeni = BankaHareketKurallari.YeniBakiyeHesapla(BankaHareketTipleri.GelenHavale, 10000, 2000);
        Assert.Equal(12000, yeni);
    }

    [Fact]
    public void Cikis_bakiye_azalir()
    {
        var yeni = BankaHareketKurallari.YeniBakiyeHesapla(BankaHareketTipleri.GidenHavale, 10000, 500);
        Assert.Equal(9500, yeni);
    }

    [Fact]
    public void Yetersiz_bakiye_cikis_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            BankaHareketKurallari.YeniBakiyeHesapla(BankaHareketTipleri.GidenHavale, 100, 150));
    }

    [Fact]
    public void Transfer_ayni_hesap_engellenir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            BankaHareketKurallari.TransferHesaplarınıDogrula(5, 5));
    }

    [Fact]
    public void Hareket_bakiye_anliklari()
    {
        var hesap = BankaHesap.Olustur(1, 2, "B", "H", OrnekGecerliIban, "TRY", 1);
        hesap.HareketUygula(BankaHareketTipleri.AcilisBakiyesi, 1000, 1);
        Assert.Equal(1000, hesap.Bakiye);

        var hareket = BankaHareket.Olustur(
            1, 2, 1, BankaHareketTipleri.Tahsilat, 200, "TRY",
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
            BankaHareket.Olustur(
                1, 2, 1, BankaHareketTipleri.Tahsilat, 100, "TRY",
                DateTime.UtcNow, 1));
    }

    [Fact]
    public void Para_birimi_eslesmeli()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            BankaHareketKurallari.ParaBirimiEslesmeli("TRY", "USD"));
    }

    [Fact]
    public void Cari_baglantili_tipler()
    {
        Assert.True(BankaHareketTipleri.CariBaglantiliMi(BankaHareketTipleri.Tahsilat));
        Assert.True(BankaHareketTipleri.CariBaglantiliMi(BankaHareketTipleri.Odeme));
        Assert.False(BankaHareketTipleri.CariBaglantiliMi(BankaHareketTipleri.GelenHavale));
    }

    // ---- IBAN doğrulaması ----

    [Fact]
    public void Iban_gecerli_ornek_kabul_edilir()
    {
        var sonuc = BankaKurallari.IbanDogrula(OrnekGecerliIban);
        Assert.Equal(OrnekGecerliIban, sonuc);
        Assert.True(BankaKurallari.IbanGecerliMi(OrnekGecerliIban));
    }

    [Fact]
    public void Iban_bosluklar_ve_kucuk_harf_normalize_edilir()
    {
        var bosluklu = "tr33 0006 1005 1978 6457 8413 26";
        var sonuc = BankaKurallari.IbanDogrula(bosluklu);
        Assert.Equal(OrnekGecerliIban, sonuc);
    }

    [Fact]
    public void Iban_bos_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => BankaKurallari.IbanDogrula(""));
        Assert.Throws<DomainDogrulamaException>(() => BankaKurallari.IbanDogrula(null));
    }

    [Fact]
    public void Iban_tr_ile_baslamiyorsa_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            BankaKurallari.IbanDogrula("DE330006100519786457841326"));
    }

    [Fact]
    public void Iban_yanlis_uzunluk_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => BankaKurallari.IbanDogrula("TR3300061005197864578413"));
        Assert.Throws<DomainDogrulamaException>(() => BankaKurallari.IbanDogrula("TR33000610051978645784132699"));
    }

    [Fact]
    public void Iban_gecersiz_karakter_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            BankaKurallari.IbanDogrula("TR33000610051978-457841326"));
    }

    [Fact]
    public void Iban_kontrol_toplami_hatali_reddedilir()
    {
        // Son hanesi değiştirilmiş (checksum artık geçersiz).
        Assert.False(BankaKurallari.IbanGecerliMi("TR330006100519786457841327"));
        Assert.Throws<DomainDogrulamaException>(() =>
            BankaKurallari.IbanDogrula("TR330006100519786457841327"));
    }

    [Fact]
    public void BankaHesap_olustur_gecersiz_ibanla_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            BankaHesap.Olustur(1, 2, "Banka", "Hesap", "GECERSIZ-IBAN", "TRY", 1));
    }
}

/// <summary>C-16: migration 95'in yapısını ve shipped migrationların değişmediğini doğrular.</summary>
public class BankaMigrationTests
{
    [Fact]
    public void Gomulu_095_BankaHesap_tablolari_icerir()
    {
        var h = Aurix.Infrastructure.FirmaDatabase.Migrasyon.FirmaMigrasyonKayitDefteri.Gomulu
            .Single(m => m.Versiyon == 95);
        Assert.Equal("095_BankaHesap", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"BankaHesap\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"BankaHareket\"", h.Sql);
        Assert.Contains("FK_BankaHareket_BankaHesap", h.Sql);
        Assert.Contains("'GelenHavale', 'GidenHavale', 'Tahsilat', 'Odeme'", h.Sql);
        Assert.Contains("SELECT 'BANKA', 'Banka Hesapları'", h.Sql);
        // Firma izolasyonu: IBAN tekilliği firma bazında (global değil).
        Assert.Contains("IX_BankaHesap_FirmaId_Iban", h.Sql);
    }

    [Fact]
    public void Migration_94_060_070_degismedi()
    {
        var kayitlar = Aurix.Infrastructure.FirmaDatabase.Migrasyon.FirmaMigrasyonKayitDefteri.Gomulu;
        var m94 = kayitlar.Single(m => m.Versiyon == 94);
        Assert.Equal("094_SatisAlisOdemeTipiGenislet", m94.MigrationAdi);

        var m50 = kayitlar.Single(m => m.Versiyon == 50);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Kasa\"", m50.Sql);
        Assert.DoesNotContain("BankaHesapId", m50.Sql);
    }
}
