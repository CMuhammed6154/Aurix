using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Aurix.Api.Options;
using Aurix.Api.Repositories;
using Microsoft.Extensions.Options;

namespace Aurix.Api.Services;

/// <summary>Zamanı gelen otomatik yedekleri çalıştırır.</summary>
public class YedeklemeZamanlayiciServisi : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<YedeklemeZamanlayiciServisi> _logger;
    private readonly YedeklemeAyarlari _ayarlar;
    private static readonly TimeSpan Dongu = TimeSpan.FromMinutes(1);

    public YedeklemeZamanlayiciServisi(
        IServiceScopeFactory scopeFactory,
        ILogger<YedeklemeZamanlayiciServisi> logger,
        IOptions<YedeklemeAyarlari> ayarlar)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _ayarlar = ayarlar.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_ayarlar.ZamanlayiciAktifMi)
        {
            _logger.LogInformation("Yedekleme zamanlayıcısı ayarda kapalı.");
            return;
        }

        _logger.LogInformation("Yedekleme zamanlayıcısı başlatıldı.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DonguCalistirAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Tablo henüz yoksa veya geçici DB hatalarında döngüyü bozma
                _logger.LogError(ex, "Yedekleme zamanlayıcısı döngü hatası.");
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
        var ayarService = scope.ServiceProvider.GetRequiredService<IYedeklemeAyarService>();
        var yedekleme = scope.ServiceProvider.GetRequiredService<IYedeklemeService>();
        var kayitRepo = scope.ServiceProvider.GetRequiredService<IYedekKayitRepository>();
        var bildirim = scope.ServiceProvider.GetRequiredService<IBildirimService>();
        var log = scope.ServiceProvider.GetRequiredService<ISistemLogServisi>();

        var simdi = DateTime.UtcNow;
        var due = await ayarService.ZamaniGelenleriGetirAsync(simdi);
        if (due.Count == 0) return;

        foreach (var ayar in due)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                await TekAyarCalistirAsync(ayar, ayarService, yedekleme, kayitRepo, bildirim, log, simdi);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Otomatik yedek başarısız. AyarId={AyarId}, FirmaId={FirmaId}",
                    ayar.Id,
                    ayar.FirmaId);

                try
                {
                    await log.EkleAsync(
                        null,
                        "YedeklemeOtomatikHata",
                        $"Otomatik yedek hatası. AyarId={ayar.Id}, FirmaId={ayar.FirmaId}, Hata={ex.Message}",
                        ayar.FirmaId,
                        basariliMi: false);

                    await bildirim.OlusturAsync(new BildirimOlusturDto
                    {
                        FirmaId = null,
                        Baslik = "Otomatik yedekleme hatası",
                        Mesaj = ayar.FirmaId.HasValue
                            ? $"FirmaId={ayar.FirmaId} için otomatik yedek alınamadı."
                            : "Merkez veritabanı otomatik yedeği alınamadı.",
                        BildirimTuru = BildirimTurleri.Hata
                    });
                }
                catch (Exception logEx)
                {
                    _logger.LogWarning(logEx, "Otomatik yedek hata bildirimi yazılamadı.");
                }

                // Bir sonraki turda tekrar denemesin diye damgayı ilerlet
                try
                {
                    await ayarService.ZamanDamgasiGuncelleAsync(ayar, DateTime.UtcNow);
                }
                catch
                {
                    /* yok say */
                }
            }
        }
    }

    private async Task TekAyarCalistirAsync(
        YedeklemeAyar ayar,
        IYedeklemeAyarService ayarService,
        IYedeklemeService yedekleme,
        IYedekKayitRepository kayitRepo,
        IBildirimService bildirim,
        ISistemLogServisi log,
        DateTime simdi)
    {
        _logger.LogInformation(
            "Otomatik yedek başlıyor. AyarId={AyarId}, FirmaId={FirmaId}",
            ayar.Id,
            ayar.FirmaId);

        var (kayit, hata) = await yedekleme.YedekAlAsync(
            new YedekAlDto
            {
                FirmaId = ayar.FirmaId,
                YedekTuru = YedekTurleri.Otomatik
            },
            olusturanKullaniciId: null);

        await ayarService.ZamanDamgasiGuncelleAsync(ayar, DateTime.UtcNow);

        var basarili = kayit is not null && kayit.Durum == YedekDurumlari.Tamamlandi && hata is null;
        var hedef = ayar.FirmaId.HasValue ? $"FirmaId={ayar.FirmaId}" : "Merkez";

        await log.EkleAsync(
            null,
            basarili ? "YedeklemeOtomatik" : "YedeklemeOtomatikHata",
            basarili
                ? $"Otomatik yedek tamamlandı. {hedef}, YedekId={kayit!.Id}"
                : $"Otomatik yedek başarısız. {hedef}, Hata={hata ?? kayit?.HataMesaji}",
            ayar.FirmaId,
            basariliMi: basarili);

        await bildirim.OlusturAsync(new BildirimOlusturDto
        {
            FirmaId = null,
            Baslik = basarili ? "Otomatik yedek alındı" : "Otomatik yedekleme hatası",
            Mesaj = basarili
                ? $"{hedef} için otomatik yedek oluşturuldu."
                : $"{hedef} için otomatik yedek alınamadı: {hata ?? kayit?.HataMesaji ?? "bilinmeyen hata"}",
            BildirimTuru = basarili ? BildirimTurleri.Basari : BildirimTurleri.Hata
        });

        if (basarili && ayar.SaklamaGunSayisi > 0)
        {
            await EskiYedekleriTemizleAsync(kayitRepo, yedekleme, ayar, simdi);
        }
    }

    private async Task EskiYedekleriTemizleAsync(
        IYedekKayitRepository kayitRepo,
        IYedeklemeService yedekleme,
        YedeklemeAyar ayar,
        DateTime simdi)
    {
        var esik = simdi.AddDays(-ayar.SaklamaGunSayisi);
        var liste = await kayitRepo.ListeleAsync(new YedekFiltreDto
        {
            FirmaId = ayar.FirmaId,
            MerkezYedekleriMi = !ayar.FirmaId.HasValue,
            Adet = 500
        });

        foreach (var eski in liste.Where(y =>
                     y.YedekTuru == YedekTurleri.Otomatik &&
                     y.OlusturmaTarihi < esik))
        {
            try
            {
                await yedekleme.SilAsync(eski.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Eski yedek silinemedi. Id={Id}", eski.Id);
            }
        }
    }
}
