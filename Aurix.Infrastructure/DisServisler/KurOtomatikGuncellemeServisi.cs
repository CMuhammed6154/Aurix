using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Aurix.Infrastructure.DisServisler;

/// <summary>
/// Canlı kur servisinden (TCMB) periyodik olarak çekip her aktif firmanın kendi Kur geçmişine
/// yazar (C2 — "Otomatik kur güncelleme mekanizmasını tamamla"). Aynı gün için zaten kayıt
/// varsa (AyniGunTekrarOlmali) o kalem sessizce atlanır — idempotenttir, geçmişi bozmaz.
/// Canlı kaynağa erişilemezse döngü hiçbir şey yazmadan geçer; mevcut en güncel kayıt
/// (GuncelGetirAsync'in son satırı) otomatik olarak "son geçerli kur" işlevini görür.
/// </summary>
public sealed class KurOtomatikGuncellemeServisi : BackgroundService
{
    private static readonly TimeSpan Dongu = TimeSpan.FromMinutes(30);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<KurOtomatikGuncellemeServisi> _logger;

    public KurOtomatikGuncellemeServisi(
        IServiceScopeFactory scopeFactory, ILogger<KurOtomatikGuncellemeServisi> logger)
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
                _logger.LogError(ex, "Kur otomatik güncelleme döngü hatası.");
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
        using var disServisScope = _scopeFactory.CreateScope();
        var canliServisi = disServisScope.ServiceProvider.GetRequiredService<IKurCanliServisi>();

        var canli = await GuvenliCanliGetirAsync(canliServisi, _logger, ct);
        if (canli is null)
        {
            return;
        }

        var adaylar = KalemAdaylariOlustur(canli);
        if (adaylar.Count == 0)
        {
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AurixMerkezDbContext>();
        var baglantiServisi = scope.ServiceProvider.GetRequiredService<IFirmaDatabaseBaglantiServisi>();

        var firmalar = await db.Firma.AsNoTracking()
            .Where(f => f.AktifMi && !string.IsNullOrWhiteSpace(f.SifreliBaglantiBilgisi))
            .Select(f => new { f.Id, f.SifreliBaglantiBilgisi })
            .ToListAsync(ct);

        foreach (var firma in firmalar)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                await FirmaIcinGuncelleAsync(firma.Id, firma.SifreliBaglantiBilgisi!, adaylar, baglantiServisi, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Firma kur güncellemesi başarısız. FirmaId={FirmaId}", firma.Id);
            }
        }
    }

    /// <summary>
    /// Canlı kaynağa erişilemezse (ağ hatası, timeout, geçersiz veri) null döner ve hiçbir şey
    /// fırlatmaz — çağıran taraf bu döngüyü sessizce atlar, mevcut en güncel Kur kaydı
    /// (DB'de zaten var olan) "son geçerli kur" işlevini görmeye devam eder.
    /// Dış dünyaya yan etkisiz, test edilebilir saf fonksiyon olarak public tutulur.
    /// </summary>
    public static async Task<KurCanliSonucDto?> GuvenliCanliGetirAsync(
        IKurCanliServisi canli, ILogger logger, CancellationToken ct)
    {
        try
        {
            return await canli.CanliGetirAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Canlı kur alınamadı; bu döngüde güncelleme atlanıyor (son geçerli kur korunur).");
            return null;
        }
    }

    public sealed record KurAday(string KurTuru, string Kod, string Ad, decimal Alis, decimal Satis, string ParaBirimi);

    /// <summary>
    /// Canlı sonuçtan geçerli kalemleri çıkarır. Alış/satışın HER İKİSİ de yoksa kalem atlanır;
    /// altın kalemlerinde satış yayınlanmamışsa (örn. TCMB reeskont yalnızca alış verir) sıfır
    /// spread kabul edilip alış değeri satış için de kullanılır — asla sıfır/negatif yazılmaz.
    /// Dış dünyaya yan etkisiz, test edilebilir saf fonksiyon olarak public tutulur.
    /// </summary>
    public static List<KurAday> KalemAdaylariOlustur(KurCanliSonucDto canli)
    {
        var liste = new List<KurAday>();

        foreach (var d in canli.Dovizler)
        {
            if (d.Alis is > 0 && d.Satis is > 0)
            {
                liste.Add(new KurAday(KurTurleri.Doviz, d.Kod, d.Ad, d.Alis.Value, d.Satis.Value, d.ParaBirimi));
            }
        }

        foreach (var a in canli.Altinlar)
        {
            if (a.Alis is not > 0)
            {
                continue;
            }

            var satis = a.Satis is > 0 ? a.Satis.Value : a.Alis.Value;
            liste.Add(new KurAday(KurTurleri.Altin, a.Kod, a.Ad, a.Alis.Value, satis, a.ParaBirimi));
        }

        return liste;
    }

    private async Task FirmaIcinGuncelleAsync(
        int firmaId,
        string sifreliBaglanti,
        List<KurAday> adaylar,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        CancellationToken ct)
    {
        await using var baglanti = await baglantiServisi.AcAsync(sifreliBaglanti);

        int kullaniciId;
        try
        {
            await using var kullaniciKomut = new NpgsqlCommand(
                """SELECT "Id" FROM "Kullanici" WHERE "AktifMi" = TRUE ORDER BY "Id" LIMIT 1""", baglanti);
            var sonuc = await kullaniciKomut.ExecuteScalarAsync(ct);
            if (sonuc is null)
            {
                return;
            }

            kullaniciId = (int)sonuc;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return;
        }

        var bugun = DateTime.UtcNow.Date;
        foreach (var aday in adaylar)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                var varMi = await AyniGunVarMiAsync(baglanti, firmaId, aday.KurTuru, aday.Kod, bugun, ct);
                if (varMi)
                {
                    continue;
                }

                var kayit = Kur.Olustur(
                    firmaId, aday.KurTuru, aday.Kod, aday.Ad, aday.Alis, aday.Satis,
                    aday.ParaBirimi, bugun, kullaniciId, KurKaynaklari.Api);

                await EkleAsync(baglanti, kayit, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(
                    ex, "Otomatik kur kaydı reddedildi. FirmaId={FirmaId}, Kod={Kod}", firmaId, aday.Kod);
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return;
            }
        }
    }

    private static async Task<bool> AyniGunVarMiAsync(
        NpgsqlConnection baglanti, int firmaId, string kurTuru, string kod, DateTime tarih, CancellationToken ct)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM "Kur"
            WHERE "FirmaId" = @firmaId AND "KurTuru" = @kurTuru AND "Kod" = @kod AND "Tarih" = @tarih
            """, baglanti);
        komut.Parameters.AddWithValue("firmaId", firmaId);
        komut.Parameters.AddWithValue("kurTuru", kurTuru);
        komut.Parameters.AddWithValue("kod", kod);
        komut.Parameters.AddWithValue("tarih", tarih);
        var sayim = await komut.ExecuteScalarAsync(ct);
        return Convert.ToInt64(sayim) > 0;
    }

    private static async Task EkleAsync(NpgsqlConnection baglanti, Kur kayit, CancellationToken ct)
    {
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "Kur"
                ("FirmaId", "KurTuru", "Kod", "Ad", "Alis", "Satis", "ParaBirimi", "Tarih",
                 "Kaynak", "AyarId", "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi")
            VALUES
                (@FirmaId, @KurTuru, @Kod, @Ad, @Alis, @Satis, @ParaBirimi, @Tarih,
                 @Kaynak, @AyarId, @AktifMi, @OlusturanKullaniciId, @OlusturmaTarihi)
            """, baglanti);
        komut.Parameters.AddWithValue("FirmaId", kayit.FirmaId);
        komut.Parameters.AddWithValue("KurTuru", kayit.KurTuru);
        komut.Parameters.AddWithValue("Kod", kayit.Kod);
        komut.Parameters.AddWithValue("Ad", kayit.Ad);
        komut.Parameters.AddWithValue("Alis", kayit.Alis);
        komut.Parameters.AddWithValue("Satis", kayit.Satis);
        komut.Parameters.AddWithValue("ParaBirimi", kayit.ParaBirimi);
        komut.Parameters.AddWithValue("Tarih", kayit.Tarih);
        komut.Parameters.AddWithValue("Kaynak", kayit.Kaynak);
        komut.Parameters.AddWithValue("AyarId", (object?)kayit.AyarId ?? DBNull.Value);
        komut.Parameters.AddWithValue("AktifMi", kayit.AktifMi);
        komut.Parameters.AddWithValue("OlusturanKullaniciId", kayit.OlusturanKullaniciId);
        komut.Parameters.AddWithValue("OlusturmaTarihi", kayit.OlusturmaTarihi);
        await komut.ExecuteNonQueryAsync(ct);
    }
}
