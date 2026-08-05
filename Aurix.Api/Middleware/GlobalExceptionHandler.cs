using Aurix.Api.DTOs;
using Aurix.Api.Exceptions;
using Aurix.Api.Helpers;
using Aurix.Api.Models;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Diagnostics;

namespace Aurix.Api.Middleware;

/// <summary>
/// Merkezi exception yakalama: HataLoglari + SistemLog + standart ApiHataCevabi.
/// İstemciye StackTrace gönderilmez.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, kod, kategori, mesaj) = Siniflandir(exception);
        var hataId = Guid.NewGuid();

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var hataLogService = scope.ServiceProvider.GetRequiredService<IHataLogService>();
            var sistemLog = scope.ServiceProvider.GetRequiredService<ISistemLogServisi>();

            var user = httpContext.User;
            var firmaId = KimlikYardimcisi.FirmaIdAl(user);
            var kullaniciId = firmaId.HasValue
                ? KimlikYardimcisi.KullaniciIdAl(user)
                : KimlikYardimcisi.SistemYoneticisiIdAl(user);

            var requestUrl = Truncate(
                $"{httpContext.Request.Path}{httpContext.Request.QueryString}",
                500);

            await hataLogService.KaydetAsync(new HataLog
            {
                Id = hataId,
                FirmaId = firmaId,
                KullaniciId = kullaniciId,
                HataKodu = kod,
                HataMesaji = HataLogService.HassasTemizle(mesaj),
                StackTrace = HataLogService.HassasTemizle(exception.ToString()),
                RequestUrl = requestUrl,
                HttpMethod = httpContext.Request.Method,
                IpAdresi = SistemLogYardimcisi.IpAdresiAl(httpContext),
                OlusturmaTarihi = DateTime.UtcNow,
                Durum = HataLogDurumlari.Yeni
            });

            await sistemLog.EkleAsync(
                kullaniciId,
                "SistemHatasi",
                $"{kategori} [{kod}] HataId={hataId}: {Truncate(mesaj, 300)}",
                firmaId,
                basariliMi: false);
        }
        catch (Exception logEx)
        {
            _logger.LogError(logEx, "Hata loglanırken ikincil hata oluştu. HataId={HataId}", hataId);
        }

        _logger.LogError(
            exception,
            "Yakalanan hata. HataId={HataId} Kod={Kod} Path={Path}",
            hataId,
            kod,
            httpContext.Request.Path);

        var cevap = new ApiHataCevabi
        {
            Basarili = false,
            Mesaj = KullaniciMesaji(status, mesaj),
            Kod = kod,
            Tarih = DateTime.UtcNow,
            HataId = hataId
        };

        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(cevap, cancellationToken);
        return true;
    }

    private static (int Status, string Kod, string Kategori, string Mesaj) Siniflandir(Exception exception)
    {
        if (exception is AurixException aurix)
        {
            return (aurix.StatusCode, aurix.Kod, aurix.Kategori, aurix.Message);
        }

        if (exception is UnauthorizedAccessException)
        {
            return (
                StatusCodes.Status401Unauthorized,
                HataKodlari.Unauthorized,
                HataKategorileri.Authorization,
                "Oturum gerekli veya geçersiz.");
        }

        if (exception is KeyNotFoundException)
        {
            return (
                StatusCodes.Status404NotFound,
                HataKodlari.NotFound,
                HataKategorileri.NotFound,
                string.IsNullOrWhiteSpace(exception.Message)
                    ? "Kayıt bulunamadı."
                    : exception.Message);
        }

        if (exception is ArgumentException or ArgumentNullException or FormatException)
        {
            return (
                StatusCodes.Status400BadRequest,
                HataKodlari.Validation,
                HataKategorileri.Validation,
                string.IsNullOrWhiteSpace(exception.Message)
                    ? "Geçersiz istek."
                    : exception.Message);
        }

        if (exception is BadHttpRequestException badHttp)
        {
            return (
                badHttp.StatusCode,
                HataKodlari.Validation,
                HataKategorileri.Validation,
                "Geçersiz HTTP isteği.");
        }

        return (
            StatusCodes.Status500InternalServerError,
            HataKodlari.System,
            HataKategorileri.System,
            "Beklenmeyen bir hata oluştu.");
    }

    /// <summary>500'de genel mesaj; bilinen hatalarda güvenli mesaj.</summary>
    private static string KullaniciMesaji(int status, string mesaj)
    {
        if (status >= 500)
        {
            return "Beklenmeyen bir hata oluştu.";
        }

        return string.IsNullOrWhiteSpace(mesaj) ? "İşlem tamamlanamadı." : Truncate(mesaj, 400);
    }

    private static string Truncate(string? deger, int max)
    {
        var t = deger ?? string.Empty;
        return t.Length <= max ? t : t[..max];
    }
}
