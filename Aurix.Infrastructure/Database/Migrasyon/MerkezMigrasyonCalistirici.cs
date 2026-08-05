using Aurix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Aurix.Infrastructure.Database.Migrasyon;

/// <summary>
/// Merkez DB (aurix_merkez) versiyonlu migration çalıştırıcısı.
/// Firma DB migration mantığı ile uyumlu: sıralı uygula, versiyon kaydet.
/// </summary>
public sealed class MerkezMigrasyonCalistirici : IMerkezMigrasyonCalistirici
{
    private readonly AurixMerkezDbContext _db;
    private readonly IMerkezMigrasyonDosyaOkuyucu _dosyaOkuyucu;
    private readonly ILogger<MerkezMigrasyonCalistirici> _logger;

    public MerkezMigrasyonCalistirici(
        AurixMerkezDbContext db,
        IMerkezMigrasyonDosyaOkuyucu dosyaOkuyucu,
        ILogger<MerkezMigrasyonCalistirici> logger)
    {
        _db = db;
        _dosyaOkuyucu = dosyaOkuyucu;
        _logger = logger;
    }

    public async Task<MerkezMigrasyonSonuc> UygulaEksikleriAsync(CancellationToken iptalToken = default)
    {
        var baglanti = (NpgsqlConnection)_db.Database.GetDbConnection();
        var kapat = baglanti.State != System.Data.ConnectionState.Open;
        if (kapat)
        {
            await baglanti.OpenAsync(iptalToken);
        }

        try
        {
            await SistemVersiyonlariTablosunuGarantiEtAsync(baglanti, iptalToken);
            var onceki = await MevcutVersiyonAlAsync(baglanti, iptalToken);
            var tum = _dosyaOkuyucu.Oku();
            var eksikler = tum.Where(m => m.Versiyon > onceki).OrderBy(m => m.Versiyon).ToList();
            var uygulananlar = new List<string>();

            foreach (var migration in eksikler)
            {
                await using var tx = await baglanti.BeginTransactionAsync(iptalToken);
                try
                {
                    await using (var komut = new NpgsqlCommand(migration.Sql, baglanti, tx))
                    {
                        komut.CommandTimeout = 120;
                        await komut.ExecuteNonQueryAsync(iptalToken);
                    }

                    await using (var kayit = new NpgsqlCommand(
                        """
                        INSERT INTO "SistemVersiyonlari" ("Versiyon", "Aciklama", "UygulamaTarihi")
                        VALUES (@versiyon, @aciklama, NOW())
                        """, baglanti, tx))
                    {
                        kayit.Parameters.AddWithValue("versiyon", migration.Versiyon);
                        kayit.Parameters.AddWithValue(
                            "aciklama",
                            $"{migration.DosyaAdi}: {migration.Aciklama}");
                        await kayit.ExecuteNonQueryAsync(iptalToken);
                    }

                    await tx.CommitAsync(iptalToken);
                    uygulananlar.Add($"{migration.Versiyon}:{migration.DosyaAdi}");
                    _logger.LogInformation(
                        "Merkez migration uygulandı. Versiyon={Versiyon} Dosya={Dosya}",
                        migration.Versiyon,
                        migration.DosyaAdi);
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync(iptalToken);
                    _logger.LogError(
                        ex,
                        "Merkez migration başarısız. Versiyon={Versiyon} Dosya={Dosya}",
                        migration.Versiyon,
                        migration.DosyaAdi);
                    throw;
                }
            }

            var yeni = await MevcutVersiyonAlAsync(baglanti, iptalToken);
            return new MerkezMigrasyonSonuc
            {
                OncekiVersiyon = onceki,
                YeniVersiyon = yeni,
                Uygulananlar = uygulananlar
            };
        }
        finally
        {
            if (kapat)
            {
                await baglanti.CloseAsync();
            }
        }
    }

    private static async Task SistemVersiyonlariTablosunuGarantiEtAsync(
        NpgsqlConnection baglanti,
        CancellationToken iptalToken)
    {
        await using var komut = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS "SistemVersiyonlari"
            (
                "Id" SERIAL PRIMARY KEY,
                "Versiyon" INTEGER NOT NULL,
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "UygulamaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyonlari_Versiyon"
                ON "SistemVersiyonlari" ("Versiyon");

            CREATE INDEX IF NOT EXISTS "IX_SistemVersiyonlari_UygulamaTarihi"
                ON "SistemVersiyonlari" ("UygulamaTarihi" DESC);
            """, baglanti);
        await komut.ExecuteNonQueryAsync(iptalToken);
    }

    private static async Task<int> MevcutVersiyonAlAsync(
        NpgsqlConnection baglanti,
        CancellationToken iptalToken)
    {
        await using var komut = new NpgsqlCommand(
            """SELECT COALESCE(MAX("Versiyon"), 0) FROM "SistemVersiyonlari" """,
            baglanti);
        var sonuc = await komut.ExecuteScalarAsync(iptalToken);
        return sonuc is int i ? i : Convert.ToInt32(sonuc);
    }
}
