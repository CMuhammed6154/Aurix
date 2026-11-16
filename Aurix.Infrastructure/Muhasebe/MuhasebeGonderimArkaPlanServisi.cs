using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Her firma DB'sinde "Beklemede" muhasebe gönderim kayıtlarını otomatik gönderir.
/// Entegrasyon ayarı AktifMi/OtomatikGonderimMi değilse veya tablo henüz migrate
/// edilmemişse o firma sessizce atlanır — hiçbir firma için satış/alış akışını etkilemez.
/// </summary>
public sealed class MuhasebeGonderimArkaPlanServisi : BackgroundService
{
    private static readonly TimeSpan Dongu = TimeSpan.FromMinutes(5);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MuhasebeGonderimArkaPlanServisi> _logger;

    public MuhasebeGonderimArkaPlanServisi(
        IServiceScopeFactory scopeFactory, ILogger<MuhasebeGonderimArkaPlanServisi> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DonguCalistirAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Muhasebe gönderim döngü hatası.");
            }

            try
            {
                await Task.Delay(Dongu, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task DonguCalistirAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AurixMerkezDbContext>();
        var baglantiServisi = scope.ServiceProvider.GetRequiredService<IFirmaDatabaseBaglantiServisi>();
        var adaptorFabrikasi = scope.ServiceProvider.GetRequiredService<IMuhasebeSaglayiciAdaptoruFabrikasi>();

        var firmalar = await db.Firma.AsNoTracking()
            .Where(f => f.AktifMi && !string.IsNullOrWhiteSpace(f.SifreliBaglantiBilgisi))
            .Select(f => new { f.Id, f.SifreliBaglantiBilgisi })
            .ToListAsync(ct);

        foreach (var firma in firmalar)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                await FirmaKuyruguIsleAsync(firma.Id, firma.SifreliBaglantiBilgisi!, baglantiServisi, adaptorFabrikasi, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Muhasebe gönderim kuyruğu işlenemedi. FirmaId={FirmaId}", firma.Id);
            }
        }
    }

    private async Task FirmaKuyruguIsleAsync(
        int firmaId,
        string sifreliBaglanti,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IMuhasebeSaglayiciAdaptoruFabrikasi adaptorFabrikasi,
        CancellationToken ct)
    {
        await using var baglanti = await baglantiServisi.AcAsync(sifreliBaglanti);

        string? saglayici = null;
        bool aktifMi = false, otomatikMi = false;
        try
        {
            await using var ayarKomut = new NpgsqlCommand(
                """
                SELECT "Saglayici", "AktifMi", "OtomatikGonderimMi"
                FROM "MuhasebeEntegrasyonAyari" ORDER BY "Id" LIMIT 1
                """, baglanti);
            await using var okuyucu = await ayarKomut.ExecuteReaderAsync(ct);
            if (await okuyucu.ReadAsync(ct))
            {
                saglayici = okuyucu.GetString(0);
                aktifMi = okuyucu.GetBoolean(1);
                otomatikMi = okuyucu.GetBoolean(2);
            }
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return;
        }

        if (saglayici is null || saglayici == MuhasebeSaglayicilari.Yok || !aktifMi || !otomatikMi)
        {
            return;
        }

        var bekleyenler = new List<(int Id, string HareketTipi, int HareketId)>();
        await using var listeKomut = new NpgsqlCommand(
            """
            SELECT "Id", "HareketTipi", "HareketId" FROM "MuhasebeGonderimKaydi"
            WHERE "FirmaId" = @firmaId AND "Durum" = 'Beklemede'
            ORDER BY "OlusturmaTarihi" LIMIT 25
            """, baglanti);
        listeKomut.Parameters.AddWithValue("firmaId", firmaId);
        await using (var okuyucu = await listeKomut.ExecuteReaderAsync(ct))
        {
            while (await okuyucu.ReadAsync(ct))
            {
                bekleyenler.Add((okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetInt32(2)));
            }
        }

        if (bekleyenler.Count == 0)
        {
            return;
        }

        var ayarCozulmus = await AyarCozulmusAlAsync(baglanti, saglayici);
        var adaptor = adaptorFabrikasi.Al(saglayici);

        foreach (var kayit in bekleyenler)
        {
            if (ct.IsCancellationRequested) break;

            var veri = await MuhasebeEntegrasyonYonetimServisi.HareketVerisiOkuAsync(
                baglanti, firmaId, kayit.HareketTipi, kayit.HareketId);
            if (veri is null)
            {
                continue;
            }

            var sonuc = await adaptor.GonderAsync(ayarCozulmus, veri, ct);

            await using var guncelleKomut = new NpgsqlCommand(
                """
                UPDATE "MuhasebeGonderimKaydi"
                SET "Durum" = @durum, "HataMesaji" = @hataMesaji, "DisKayitId" = @disKayitId,
                    "DenemeSayisi" = "DenemeSayisi" + 1, "SonDenemeTarihi" = @sonDenemeTarihi
                WHERE "Id" = @id
                """, baglanti);
            guncelleKomut.Parameters.AddWithValue("id", kayit.Id);
            guncelleKomut.Parameters.AddWithValue("durum", sonuc.Durum);
            guncelleKomut.Parameters.AddWithValue("hataMesaji", sonuc.HataMesaji ?? string.Empty);
            guncelleKomut.Parameters.AddWithValue("disKayitId", (object?)sonuc.DisKayitId ?? DBNull.Value);
            guncelleKomut.Parameters.AddWithValue("sonDenemeTarihi", DateTime.UtcNow);
            await guncelleKomut.ExecuteNonQueryAsync(ct);
        }
    }

    private static async Task<MuhasebeEntegrasyonAyarCozulmus> AyarCozulmusAlAsync(
        NpgsqlConnection baglanti, string saglayici)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "ApiUrl", "KullaniciAdi", "Sifre", "ApiAnahtari", "FirmaKodu", "EkBilgi"
            FROM "MuhasebeEntegrasyonAyari" ORDER BY "Id" LIMIT 1
            """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        await okuyucu.ReadAsync();

        return new MuhasebeEntegrasyonAyarCozulmus
        {
            Saglayici = saglayici,
            ApiUrl = okuyucu.GetString(0),
            KullaniciAdi = okuyucu.GetString(1),
            Sifre = CozGuvenli(okuyucu.GetString(2)),
            ApiAnahtari = CozGuvenli(okuyucu.GetString(3)),
            FirmaKodu = okuyucu.GetString(4),
            EkBilgi = okuyucu.GetString(5)
        };
    }

    private static string CozGuvenli(string deger) =>
        string.IsNullOrWhiteSpace(deger) ? string.Empty : BaglantiSifrelemeYardimcisi.Coz(deger);
}
