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
        Assert.Equal(18, eksikler.Count);
        Assert.Equal(2, eksikler[0].Versiyon);
        Assert.Equal("002_RefreshTokenHash", eksikler[0].MigrationAdi);
        Assert.Equal(3, eksikler[1].Versiyon);
        Assert.Equal("003_KullaniciGirisGuvenlik", eksikler[1].MigrationAdi);
        Assert.Equal(10, eksikler[2].Versiyon);
        Assert.Equal("010_Cari", eksikler[2].MigrationAdi);
        Assert.Equal(11, eksikler[3].Versiyon);
        Assert.Equal("011_CariMusteriTedarikci", eksikler[3].MigrationAdi);
        Assert.Equal(20, eksikler[4].Versiyon);
        Assert.Equal("020_Urun", eksikler[4].MigrationAdi);
        Assert.Equal(21, eksikler[5].Versiyon);
        Assert.Equal("021_UrunSertifika", eksikler[5].MigrationAdi);
        Assert.Equal(30, eksikler[6].Versiyon);
        Assert.Equal("030_Tamir", eksikler[6].MigrationAdi);
        Assert.Equal(40, eksikler[7].Versiyon);
        Assert.Equal("040_Stok", eksikler[7].MigrationAdi);
        Assert.Equal(41, eksikler[8].Versiyon);
        Assert.Equal("041_StokHareket", eksikler[8].MigrationAdi);
        Assert.Equal(42, eksikler[9].Versiyon);
        Assert.Equal("042_StokHareketGenisletme", eksikler[9].MigrationAdi);
        Assert.Equal(50, eksikler[10].Versiyon);
        Assert.Equal("050_Kasa", eksikler[10].MigrationAdi);
        Assert.Equal(60, eksikler[11].Versiyon);
        Assert.Equal("060_Satis", eksikler[11].MigrationAdi);
        Assert.Equal(70, eksikler[12].Versiyon);
        Assert.Equal("070_Alis", eksikler[12].MigrationAdi);
        Assert.Equal(80, eksikler[13].Versiyon);
        Assert.Equal("080_Kur", eksikler[13].MigrationAdi);
        Assert.Equal(81, eksikler[14].Versiyon);
        Assert.Equal("081_KurUnique", eksikler[14].MigrationAdi);
        Assert.Equal(82, eksikler[15].Versiyon);
        Assert.Equal("082_KullaniciYetkiSurumu", eksikler[15].MigrationAdi);
        Assert.Equal(83, eksikler[16].Versiyon);
        Assert.Equal("083_CariGrubu", eksikler[16].MigrationAdi);
        Assert.Equal(84, eksikler[17].Versiyon);
        Assert.Equal("084_MarkaUrunGrubuUnique", eksikler[17].MigrationAdi);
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
        Assert.Equal(84, FirmaMigrasyonKayitDefteri.HedefVersiyon());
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

    [Fact]
    public void Gomulu_020_Urun_tablolari_icerir()
    {
        var urun = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 20);
        Assert.Equal("020_Urun", urun.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Urun\"", urun.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"UrunBarkod\"", urun.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"UrunTas\"", urun.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Maden\"", urun.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Ayar\"", urun.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Birim\"", urun.Sql);
        Assert.DoesNotContain("\"SubeId\"", urun.Sql);
    }

    [Fact]
    public void Gomulu_021_UrunSertifika_tablolari_icerir()
    {
        var s = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 21);
        Assert.Equal("021_UrunSertifika", s.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"UrunSertifika\"", s.Sql);
        Assert.Contains("\"DosyaId\"", s.Sql);
        Assert.DoesNotContain("\"SubeId\"", s.Sql);
    }

    [Fact]
    public void Gomulu_030_Tamir_tablolari_icerir()
    {
        var t = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 30);
        Assert.Equal("030_Tamir", t.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Tamir\"", t.Sql);
        Assert.Contains("\"SubeId\"", t.Sql);
        Assert.Contains("\"CariId\"", t.Sql);
        Assert.Contains("\"UrunId\"", t.Sql);
        Assert.Contains("\"MusteriFiyati\"", t.Sql);
        Assert.Contains("'TAMIR'", t.Sql);
    }

    [Fact]
    public void Gomulu_040_Stok_tablolari_icerir()
    {
        var s = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 40);
        Assert.Equal("040_Stok", s.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Stok\"", s.Sql);
        Assert.Contains("\"SubeId\"", s.Sql);
        Assert.Contains("\"UrunId\"", s.Sql);
        Assert.Contains("\"Miktar\"", s.Sql);
        Assert.Contains("IX_Stok_FirmaId_SubeId_UrunId", s.Sql);
    }

    [Fact]
    public void Gomulu_041_StokHareket_tablolari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 41);
        Assert.Equal("041_StokHareket", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"StokHareket\"", h.Sql);
        Assert.Contains("\"HareketTipi\"", h.Sql);
        Assert.Contains("\"KaynakTipi\"", h.Sql);
        Assert.Contains("\"KaynakId\"", h.Sql);
    }

    [Fact]
    public void Gomulu_042_StokHareketGenisletme_kolonlari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 42);
        Assert.Equal("042_StokHareketGenisletme", h.MigrationAdi);
        Assert.Contains("OncekiStok", h.Sql);
        Assert.Contains("SonrakiStok", h.Sql);
        Assert.Contains("IlgiliHareketId", h.Sql);
        Assert.Contains("AyarId", h.Sql);
    }

    [Fact]
    public void Gomulu_050_Kasa_tablolari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 50);
        Assert.Equal("050_Kasa", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Kasa\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"KasaHareket\"", h.Sql);
        Assert.Contains("\"OncekiBakiye\"", h.Sql);
        Assert.Contains("\"SonrakiBakiye\"", h.Sql);
        Assert.Contains("\"IlgiliHareketId\"", h.Sql);
        Assert.Contains("\"CariId\"", h.Sql);
    }

    [Fact]
    public void Gomulu_060_Satis_tablolari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 60);
        Assert.Equal("060_Satis", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Satis\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"SatisKalem\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"SatisOdeme\"", h.Sql);
        Assert.Contains("\"SatisNo\"", h.Sql);
        Assert.Contains("\"GenelToplam\"", h.Sql);
    }

    [Fact]
    public void Gomulu_070_Alis_tablolari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 70);
        Assert.Equal("070_Alis", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Alis\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"AlisKalem\"", h.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"AlisOdeme\"", h.Sql);
        Assert.Contains("\"AlisNo\"", h.Sql);
        Assert.Contains("\"GenelToplam\"", h.Sql);
        Assert.Contains("'ALIS'", h.Sql);
    }

    [Fact]
    public void Gomulu_080_Kur_tablolari_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 80);
        Assert.Equal("080_Kur", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Kur\"", h.Sql);
        Assert.Contains("\"Alis\"", h.Sql);
        Assert.Contains("\"Satis\"", h.Sql);
        Assert.Contains("\"Kaynak\"", h.Sql);
        Assert.Contains("'KUR'", h.Sql);
    }

    [Fact]
    public void Gomulu_081_KurUnique_index_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 81);
        Assert.Equal("081_KurUnique", h.MigrationAdi);
        Assert.Contains("UX_Kur_Firma_Tur_Kod_Tarih", h.Sql);
        Assert.Contains("\"FirmaId\"", h.Sql);
        Assert.Contains("\"KurTuru\"", h.Sql);
        Assert.Contains("\"Kod\"", h.Sql);
        Assert.Contains("\"Tarih\"", h.Sql);
    }

    [Fact]
    public void Gomulu_082_KullaniciYetkiSurumu_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 82);
        Assert.Equal("082_KullaniciYetkiSurumu", h.MigrationAdi);
        Assert.Contains("YetkiSurumu", h.Sql);
        Assert.Contains("ADD COLUMN IF NOT EXISTS", h.Sql);
    }

    [Fact]
    public void Gomulu_083_CariGrubu_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 83);
        Assert.Equal("083_CariGrubu", h.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"CariGrubu\"", h.Sql);
        Assert.Contains("CariGrubuId", h.Sql);
        Assert.Contains("UX_CariGrubu_FirmaId_Kod", h.Sql);
        Assert.Contains("FK_Cari_CariGrubu", h.Sql);
        Assert.Contains("ON DELETE SET NULL", h.Sql);
    }

    [Fact]
    public void Gomulu_084_MarkaUrunGrubuUnique_icerir()
    {
        var h = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 84);
        Assert.Equal("084_MarkaUrunGrubuUnique", h.MigrationAdi);
        Assert.Contains("UX_Marka_FirmaId_Kod", h.Sql);
        Assert.Contains("UX_UrunGrubu_FirmaId_Kod", h.Sql);
        Assert.Contains("LOWER(TRIM(\"Kod\"))", h.Sql);
        Assert.Contains("WHERE TRIM(\"Kod\") <> ''", h.Sql);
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
