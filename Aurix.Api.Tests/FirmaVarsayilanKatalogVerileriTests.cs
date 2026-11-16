using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;

namespace Aurix.Api.Tests;

/// <summary>
/// C-23: Zorunlu sistem katalog tanımları (Birim/Maden/Ayar/Taş) — işletmeye özel veri DEĞİLDİR,
/// migration SQL'inden bağımsız, idempotent, tekrar çalıştırılabilir bir seed kaynağına taşındı.
/// Shipped migration 020_Urun'un SQL metnine dokunulmadı; bu testler onun değişmediğini ve yeni
/// seed kaynağıyla (FirmaVarsayilanKatalogVerileri) aynı verileri temsil ettiğini doğrular.
/// </summary>
public class FirmaVarsayilanKatalogVerileriTests
{
    [Fact]
    public void Birimler_beklenen_kodlari_icerir_ve_tekil()
    {
        var kodlar = FirmaVarsayilanKatalogVerileri.Birimler.Select(b => b.Kod).ToList();
        Assert.Equal(new[] { "AD", "GR", "KG" }, kodlar);
        Assert.Equal(kodlar.Count, kodlar.Distinct().Count());
    }

    [Fact]
    public void Madenler_beklenen_kodlari_icerir_ve_tekil()
    {
        var kodlar = FirmaVarsayilanKatalogVerileri.Madenler.Select(m => m.Kod).ToList();
        Assert.Equal(new[] { "AU", "AG", "PT" }, kodlar);
        Assert.Equal(kodlar.Count, kodlar.Distinct().Count());
    }

    [Fact]
    public void Ayarlar_her_biri_tanimli_bir_madene_referans_verir()
    {
        var madenKodlari = FirmaVarsayilanKatalogVerileri.Madenler.Select(m => m.Kod).ToHashSet();
        foreach (var ayar in FirmaVarsayilanKatalogVerileri.Ayarlar)
        {
            Assert.Contains(ayar.MadenKod, madenKodlari);
            Assert.InRange(ayar.Milyem, 0.000001m, 1m);
        }
    }

    [Fact]
    public void Ayarlar_maden_kodu_ve_kod_kombinasyonunda_tekil()
    {
        var anahtarlar = FirmaVarsayilanKatalogVerileri.Ayarlar
            .Select(a => (a.MadenKod, a.Kod))
            .ToList();
        Assert.Equal(anahtarlar.Count, anahtarlar.Distinct().Count());
    }

    [Fact]
    public void Taslar_beklenen_kodlari_icerir_ve_tekil()
    {
        var kodlar = FirmaVarsayilanKatalogVerileri.Taslar.Select(t => t.Kod).ToList();
        Assert.Equal(new[] { "PRL", "YKT", "ZMR", "SFR" }, kodlar);
        Assert.Equal(kodlar.Count, kodlar.Distinct().Count());
    }

    [Fact]
    public void Shipped_migration_020_Urun_seed_degerleriyle_birebir_eslesir()
    {
        var m20 = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 20);
        Assert.Equal("020_Urun", m20.MigrationAdi);

        // Migration metni DEĞİŞTİRİLMEDİ; yeni seed kaynağının aynı kodları temsil ettiğini
        // (çatallanma/sapma olmadığını) doğrular.
        foreach (var (kod, _) in FirmaVarsayilanKatalogVerileri.Birimler)
        {
            Assert.Contains($"'{kod}',", m20.Sql);
        }

        foreach (var (kod, _) in FirmaVarsayilanKatalogVerileri.Taslar)
        {
            Assert.Contains($"'{kod}',", m20.Sql);
        }

        Assert.Contains("0.585000", m20.Sql);
        Assert.Contains("0.916000", m20.Sql);
    }
}

/// <summary>Kaynak taraması: canlı DB gerektirmeden mimari değişmezleri doğrular (C-23).</summary>
public class FirmaVarsayilanKatalogSeedKaynakTaramasiTests
{
    private static string KaynakOku(params string[] parcalar)
    {
        var yol = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "..", Path.Combine(parcalar)));
        return File.ReadAllText(yol);
    }

    [Fact]
    public void FirmaSemaOlusturucu_katalog_seed_her_tablo_icin_idempotenttir()
    {
        var kaynak = KaynakOku("Aurix.Infrastructure", "FirmaDatabase", "FirmaSemaOlusturucu.cs");

        Assert.Contains("VarsayilanKatalogVerileriniEkleAsync", kaynak);
        // Her bir INSERT, aynı firma+kod için mükerrer kayıt oluşturmaması için WHERE NOT EXISTS
        // korumasına sahip olmalı (işletme verisini yok etmeden tekrar çalıştırılabilirlik).
        var notExistsSayisi = System.Text.RegularExpressions.Regex.Matches(kaynak, "NOT EXISTS").Count;
        Assert.True(notExistsSayisi >= 4, $"En az 4 idempotent kontrol beklenir, bulunan: {notExistsSayisi}");

        Assert.Contains("INSERT INTO \"Birim\"", kaynak);
        Assert.Contains("INSERT INTO \"Maden\"", kaynak);
        Assert.Contains("INSERT INTO \"Ayar\"", kaynak);
        Assert.Contains("INSERT INTO \"Tas\"", kaynak);
    }

    [Fact]
    public void FirmaSemaOlusturucu_katalog_seed_islenme_verisi_icermez()
    {
        var kaynak = KaynakOku("Aurix.Infrastructure", "FirmaDatabase", "FirmaSemaOlusturucu.cs");
        // İşletmeye özel veri (gerçek firma/cari/kullanıcı adı, e-posta) sızmamalı.
        Assert.DoesNotContain("@example.com", kaynak);
        Assert.DoesNotContain("Demo Firma", kaynak);
    }

    [Fact]
    public void FirmaDbMigrasyonServisi_katalog_seedini_migrasyonlardan_sonra_cagirir()
    {
        var kaynak = KaynakOku(
            "Aurix.Infrastructure", "FirmaDatabase", "Migrasyon", "FirmaDbMigrasyonServisi.cs");

        Assert.Contains("FirmaSemaOlusturucu.VarsayilanKatalogVerileriniEkleAsync(baglanti, firmaId)", kaynak);

        // Seed çağrısı migration döngüsünden (foreach eksikler) SONRA, Basarili=true'dan ÖNCE
        // yapılmalı — tablo varlığı garanti, sonuç her zaman tutarlı güncellenir.
        var dongu = kaynak.IndexOf("foreach (var migration in eksikler)", StringComparison.Ordinal);
        var seed = kaynak.IndexOf("VarsayilanKatalogVerileriniEkleAsync(baglanti, firmaId)", StringComparison.Ordinal);
        var basarili = kaynak.IndexOf("sonuc.Basarili = true;", StringComparison.Ordinal);

        Assert.True(dongu >= 0 && seed >= 0 && basarili >= 0);
        Assert.True(dongu < seed, "Seed çağrısı migration döngüsünden önce olamaz.");
        Assert.True(seed < basarili, "Seed çağrısı sonuç başarılı işaretlenmeden önce yapılmalı.");
    }

    [Fact]
    public void Migration_020_Urun_sql_metni_degismedi()
    {
        var kaynak = KaynakOku(
            "Aurix.Infrastructure", "FirmaDatabase", "Migrasyon", "FirmaMigrasyonKayitDefteri.cs");

        // Shipped migration'ın başlığı/sırası bozulmamış olmalı (geriye dönük değiştirme yasağı).
        Assert.Contains("20,", kaynak);
        Assert.Contains("\"020_Urun\"", kaynak);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Birim\"", kaynak);
    }
}
