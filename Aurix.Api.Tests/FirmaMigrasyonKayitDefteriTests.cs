using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;

namespace Aurix.Api.Tests;

public class FirmaMigrasyonKayitDefteriTests
{
    [Fact]
    public void EksikleriBul_sifir_versiyonda_tum_migrationlari_doner()
    {
        var eksikler = FirmaMigrasyonKayitDefteri.EksikleriBul(0);
        Assert.NotEmpty(eksikler);
        Assert.Equal(1, eksikler[0].Versiyon);
        Assert.Equal(FirmaMigrasyonKayitDefteri.BaselineMigrationAdi, eksikler[0].MigrationAdi);
    }

    [Fact]
    public void EksikleriBul_baseline_sonrasi_sonraki_migrationlar()
    {
        var eksikler = FirmaMigrasyonKayitDefteri.EksikleriBul(FirmaMigrasyonKayitDefteri.BaselineVersiyon);
        Assert.Equal(3, eksikler.Count);
        Assert.Equal(2, eksikler[0].Versiyon);
        Assert.Equal("002_RefreshTokenHash", eksikler[0].MigrationAdi);
        Assert.Equal(3, eksikler[1].Versiyon);
        Assert.Equal("003_KullaniciGirisGuvenlik", eksikler[1].MigrationAdi);
        Assert.Equal(10, eksikler[2].Versiyon);
        Assert.Equal("010_Cari", eksikler[2].MigrationAdi);
    }

    [Fact]
    public void EksikleriBul_hedef_versiyon_sonrasi_bos()
    {
        var eksikler = FirmaMigrasyonKayitDefteri.EksikleriBul(FirmaMigrasyonKayitDefteri.HedefVersiyon());
        Assert.Empty(eksikler);
    }

    [Fact]
    public void HedefVersiyon_en_az_baseline()
    {
        Assert.True(FirmaMigrasyonKayitDefteri.HedefVersiyon() >= FirmaMigrasyonKayitDefteri.BaselineVersiyon);
        Assert.Equal(10, FirmaMigrasyonKayitDefteri.HedefVersiyon());
    }

    [Fact]
    public void Tum_sirali_ve_benzersiz_versiyon()
    {
        var versiyonlar = FirmaMigrasyonKayitDefteri.Tum.Select(m => m.Versiyon).ToList();
        Assert.Equal(versiyonlar.OrderBy(v => v), versiyonlar);
        Assert.Equal(versiyonlar.Distinct().Count(), versiyonlar.Count);
    }

    [Fact]
    public void Gomulu_010_Cari_tablolari_icerir()
    {
        var cari = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 10);
        Assert.Equal("010_Cari", cari.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Cari\"", cari.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"CariAdres\"", cari.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"CariYetkili\"", cari.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"CariHareket\"", cari.Sql);
    }
}

public class FirmaSubeSyncKarsilastiriciTests
{
    private static readonly Guid G1 = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly Guid G2 = Guid.Parse("11111111-2222-3333-4444-555555555555");
    private static readonly Guid G3 = Guid.Parse("99999999-8888-7777-6666-555555555555");

    [Fact]
    public void Eslesik_durumunda_Eslesik()
    {
        var merkez = new List<(int, Guid)> { (1, G1), (2, G2) };
        var firma = new List<(int, Guid)> { (1, G1), (2, G2) };

        var sonuc = FirmaSubeSyncKarsilastirici.Karsilastir(merkez, firma);

        Assert.Equal(FirmaSubeSyncDurumlari.Eslesik, sonuc.Durum);
        Assert.Empty(sonuc.EksikSubeIdleri);
        Assert.Empty(sonuc.FazlaSubeIdleri);
        Assert.Empty(sonuc.IdUyumsuzluklari);
    }

    [Fact]
    public void Merkezde_var_firmada_yok_eksik()
    {
        var merkez = new List<(int, Guid)> { (1, G1), (2, G2) };
        var firma = new List<(int, Guid)> { (1, G1) };

        var sonuc = FirmaSubeSyncKarsilastirici.Karsilastir(merkez, firma);

        Assert.Equal(FirmaSubeSyncDurumlari.DriftVar, sonuc.Durum);
        Assert.Equal(new[] { 2 }, sonuc.EksikSubeIdleri);
        Assert.Empty(sonuc.FazlaSubeIdleri);
    }

    [Fact]
    public void Firmada_fazla_sube()
    {
        var merkez = new List<(int, Guid)> { (1, G1) };
        var firma = new List<(int, Guid)> { (1, G1), (9, G3) };

        var sonuc = FirmaSubeSyncKarsilastirici.Karsilastir(merkez, firma);

        Assert.Equal(FirmaSubeSyncDurumlari.DriftVar, sonuc.Durum);
        Assert.Equal(new[] { 9 }, sonuc.FazlaSubeIdleri);
    }

    [Fact]
    public void Ayni_id_farkli_guid_uyumsuzluk()
    {
        var merkez = new List<(int, Guid)> { (1, G1) };
        var firma = new List<(int, Guid)> { (1, G2) };

        var sonuc = FirmaSubeSyncKarsilastirici.Karsilastir(merkez, firma);

        Assert.Equal(FirmaSubeSyncDurumlari.DriftVar, sonuc.Durum);
        Assert.Single(sonuc.IdUyumsuzluklari);
        Assert.Equal(1, sonuc.IdUyumsuzluklari[0].SubeId);
        Assert.Equal(G1, sonuc.IdUyumsuzluklari[0].MerkezGuid);
        Assert.Equal(G2, sonuc.IdUyumsuzluklari[0].FirmaGuid);
    }
}
