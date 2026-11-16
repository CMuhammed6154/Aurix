using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Aurix.Api.Tests;

/// <summary>C-19: Admin refresh token — rotation + reuse detection (Firma ile aynı güvenlik standardı).</summary>
public class AdminRefreshTokenServisiTests
{
    private static (AurixMerkezDbContext Db, SistemYoneticisiRefreshTokenServisi Servis) OlusturBaglamli(
        string? gunAyari = null)
    {
        var opsiyonlar = new DbContextOptionsBuilder<AurixMerkezDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AurixMerkezDbContext(opsiyonlar);

        var ayarlar = new Dictionary<string, string?>();
        if (gunAyari is not null)
        {
            ayarlar["Jwt:AdminRefreshTokenSuresiGun"] = gunAyari;
        }

        var config = new ConfigurationBuilder().AddInMemoryCollection(ayarlar).Build();
        return (db, new SistemYoneticisiRefreshTokenServisi(db, config));
    }

    [Fact]
    public async Task Olustur_duz_token_doner_dbde_sadece_hash_var()
    {
        var (db, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(1);

        Assert.False(string.IsNullOrWhiteSpace(duzToken));
        var kayit = await db.SistemYoneticisiRefreshToken.SingleAsync();
        Assert.NotEqual(duzToken, kayit.TokenHash);
        Assert.DoesNotContain(duzToken, kayit.TokenHash, StringComparison.OrdinalIgnoreCase);
        Assert.False(kayit.KullanildiMi);
        Assert.False(kayit.IptalEdildiMi);
    }

    [Fact]
    public async Task Varsayilan_sure_14_gundur()
    {
        var (db, servis) = OlusturBaglamli();
        var once = DateTime.UtcNow;
        await servis.OlusturAsync(1);
        var kayit = await db.SistemYoneticisiRefreshToken.SingleAsync();

        Assert.True(kayit.BitisTarihi > once.AddDays(13));
        Assert.True(kayit.BitisTarihi < once.AddDays(15));
    }

    [Fact]
    public async Task Dogrula_gecerli_token_Gecerli_doner()
    {
        var (_, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(5);

        var sonuc = await servis.DogrulaAsync(duzToken);
        Assert.Equal(AdminRefreshTokenDurum.Gecerli, sonuc.Durum);
        Assert.Equal(5, sonuc.SistemYoneticisiId);
    }

    [Fact]
    public async Task Dogrula_bulunamayan_token_Bulunamadi_doner()
    {
        var (_, servis) = OlusturBaglamli();
        var sonuc = await servis.DogrulaAsync("olmayan-token-degeri");
        Assert.Equal(AdminRefreshTokenDurum.Bulunamadi, sonuc.Durum);
    }

    [Fact]
    public async Task Dogrula_bos_token_Bulunamadi_doner()
    {
        var (_, servis) = OlusturBaglamli();
        var sonuc = await servis.DogrulaAsync("");
        Assert.Equal(AdminRefreshTokenDurum.Bulunamadi, sonuc.Durum);
    }

    [Fact]
    public async Task Dogrula_suresi_dolmus_token_SuresiDolmus_doner()
    {
        var (db, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(3);
        var kayit = await db.SistemYoneticisiRefreshToken.SingleAsync();
        kayit.BitisTarihi = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();

        var sonuc = await servis.DogrulaAsync(duzToken);
        Assert.Equal(AdminRefreshTokenDurum.SuresiDolmus, sonuc.Durum);
    }

    [Fact]
    public async Task Rotation_eski_token_kullanildi_olarak_isaretlenir()
    {
        var (db, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(7);
        var dogrulama = await servis.DogrulaAsync(duzToken);

        await servis.KullanildiIsaretleAsync(dogrulama.Id);

        var kayit = await db.SistemYoneticisiRefreshToken.SingleAsync();
        Assert.True(kayit.KullanildiMi);
        Assert.True(kayit.IptalEdildiMi);
    }

    [Fact]
    public async Task Rotation_sonrasi_eski_token_tekrar_dogrulanirsa_Kullanilmis_doner()
    {
        var (_, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(7);
        var ilkDogrulama = await servis.DogrulaAsync(duzToken);
        await servis.KullanildiIsaretleAsync(ilkDogrulama.Id);

        var tekrarDogrulama = await servis.DogrulaAsync(duzToken);
        Assert.Equal(AdminRefreshTokenDurum.Kullanilmis, tekrarDogrulama.Durum);
    }

    [Fact]
    public async Task Tumunu_iptal_et_kullanicinin_tum_aktif_tokenlarini_iptal_eder()
    {
        var (db, servis) = OlusturBaglamli();
        var t1 = await servis.OlusturAsync(9);
        var t2 = await servis.OlusturAsync(9);
        await servis.OlusturAsync(10); // başka kullanıcı, etkilenmemeli

        await servis.TumunuIptalEtAsync(9);

        var k1 = (await servis.DogrulaAsync(t1)).Durum;
        var k2 = (await servis.DogrulaAsync(t2)).Durum;
        Assert.Equal(AdminRefreshTokenDurum.IptalEdilmis, k1);
        Assert.Equal(AdminRefreshTokenDurum.IptalEdilmis, k2);

        var digerKullanici = await db.SistemYoneticisiRefreshToken
            .Where(t => t.SistemYoneticisiId == 10)
            .SingleAsync();
        Assert.False(digerKullanici.IptalEdildiMi);
    }

    [Fact]
    public async Task Reuse_detection_senaryosu_tum_aileyi_iptal_eder()
    {
        var (_, servis) = OlusturBaglamli();
        // Kullanıcı 1 giriş yapar, token A üretilir.
        var tokenA = await servis.OlusturAsync(1);

        // Normal rotation: A doğrulanır, kullanıldı işaretlenir, token B üretilir.
        var dogrulamaA = await servis.DogrulaAsync(tokenA);
        await servis.KullanildiIsaretleAsync(dogrulamaA.Id);
        var tokenB = await servis.OlusturAsync(1);

        // Saldırgan çalınan A'yı tekrar kullanmaya çalışır — Kullanilmis algılanır.
        var tekrarA = await servis.DogrulaAsync(tokenA);
        Assert.Equal(AdminRefreshTokenDurum.Kullanilmis, tekrarA.Durum);

        // Güvenlik tepkisi: kullanıcının tüm token'ları (B dahil) iptal edilmeli.
        await servis.TumunuIptalEtAsync(tekrarA.SistemYoneticisiId);
        var tokenBDurum = (await servis.DogrulaAsync(tokenB)).Durum;
        Assert.Equal(AdminRefreshTokenDurum.IptalEdilmis, tokenBDurum);
    }

    [Fact]
    public async Task Iptal_edilmis_token_tekrar_dogrulanamaz()
    {
        var (_, servis) = OlusturBaglamli();
        var duzToken = await servis.OlusturAsync(2);
        await servis.TumunuIptalEtAsync(2);

        var sonuc = await servis.DogrulaAsync(duzToken);
        Assert.Equal(AdminRefreshTokenDurum.IptalEdilmis, sonuc.Durum);
    }

    [Fact]
    public async Task Ozel_sure_ayari_okunur()
    {
        var (db, servis) = OlusturBaglamli(gunAyari: "30");
        var once = DateTime.UtcNow;
        await servis.OlusturAsync(1);
        var kayit = await db.SistemYoneticisiRefreshToken.SingleAsync();

        Assert.True(kayit.BitisTarihi > once.AddDays(29));
        Assert.True(kayit.BitisTarihi < once.AddDays(31));
    }
}

/// <summary>C-19: Merkez migration 2'nin yapısını ve V001'in değişmediğini doğrular.</summary>
public class AdminRefreshTokenMigrationTests
{
    [Fact]
    public void Gomulu_002_SistemYoneticisiRefreshToken_tabloyu_icerir()
    {
        var tanim = Aurix.Infrastructure.Database.Migrasyon.MerkezMigrasyonKayitDefteri.Gomulu
            .Single(m => m.Versiyon == 2);
        Assert.Equal("002_SistemYoneticisiRefreshToken.sql", tanim.DosyaAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"SistemYoneticisiRefreshToken\"", tanim.Sql);
        Assert.Contains("\"TokenHash\" TEXT NOT NULL", tanim.Sql);
        Assert.Contains("REFERENCES \"SistemYoneticisi\" (\"Id\") ON DELETE CASCADE", tanim.Sql);
        Assert.Contains("IX_SistemYoneticisiRefreshToken_TokenHash", tanim.Sql);
    }

    [Fact]
    public void Gomulu_V001_degismedi()
    {
        var tanim = Aurix.Infrastructure.Database.Migrasyon.MerkezMigrasyonKayitDefteri.Gomulu
            .Single(m => m.Versiyon == 1);
        Assert.Equal("001_BildirimDuyuruVeGirisGuvenlik.sql", tanim.DosyaAdi);
        Assert.Contains("\"AdminKaynakliMi\" BOOLEAN NOT NULL DEFAULT FALSE", tanim.Sql);
        Assert.DoesNotContain("SistemYoneticisiRefreshToken", tanim.Sql);
    }
}
