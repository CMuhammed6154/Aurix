using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Diagnostics;

namespace Aurix.Api.Middleware;

/// <summary>
/// Merkezi exception yakalama: HataLoglari + SistemLog + standart ApiHataYanit.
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
        var istekId = IstekIdMiddleware.Al(httpContext);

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

            // Önce hassas query parametreleri maskelenir, ardından kırpılır — aksi halde kırpma
            // bir token'ı yarıda kesip maskelemeden önce sızdırabilir.
            var requestUrl = HassasVeriTemizleyici.Truncate(
                HassasVeriTemizleyici.UrlTemizle($"{httpContext.Request.Path}{httpContext.Request.QueryString}"),
                500);

            await hataLogService.KaydetAsync(new HataLog
            {
                Id = hataId,
                FirmaId = firmaId,
                KullaniciId = kullaniciId,
                HataKodu = kod,
                HataMesaji = HassasVeriTemizleyici.Temizle(mesaj),
                StackTrace = HassasVeriTemizleyici.Temizle(exception.ToString()),
                RequestUrl = requestUrl,
                HttpMethod = httpContext.Request.Method,
                IpAdresi = SistemLogYardimcisi.IpAdresiAl(httpContext),
                OlusturmaTarihi = DateTime.UtcNow,
                Durum = HataLogDurumlari.Yeni
            });

            await sistemLog.EkleAsync(
                kullaniciId,
                "SistemHatasi",
                $"{kategori} [{kod}] IstekId={istekId} HataId={hataId}: {HassasVeriTemizleyici.Truncate(HassasVeriTemizleyici.Temizle(mesaj), 300)}",
                firmaId,
                basariliMi: false);
        }
        catch (Exception logEx)
        {
            _logger.LogError(logEx, "Hata loglanırken ikincil hata oluştu. HataId={HataId}", hataId);
        }

        _logger.LogError(
            exception,
            "Yakalanan hata. IstekId={IstekId} HataId={HataId} Kod={Kod} Path={Path}",
            istekId,
            hataId,
            kod,
            httpContext.Request.Path);

        var cevap = ApiYanitFabrikasi.Hata(
            istekId,
            kod,
            KullaniciMesaji(status, mesaj),
            hataId: hataId);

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
                "Kayıt bulunamadı.");
        }

        if (exception is ArgumentException or ArgumentNullException or FormatException)
        {
            return (
                StatusCodes.Status422UnprocessableEntity,
                HataKodlari.Validation,
                HataKategorileri.Validation,
                "Geçersiz istek.");
        }

        if (exception is BadHttpRequestException badHttp)
        {
            return (
                badHttp.StatusCode >= 400 ? badHttp.StatusCode : StatusCodes.Status400BadRequest,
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

    private static string KullaniciMesaji(int status, string mesaj)
    {
        // Yalnızca gerçek/sınıflandırılamayan 500 (System fallback) genel mesaja düşürülür.
        // Diğer 5xx'ler (örn. 502 dış servis hatası) zaten AurixException ile yazar tarafından
        // güvenli şekilde yazılmış mesajlar taşır — stack trace/SQL/bağlantı bilgisi içermez.
        if (status == StatusCodes.Status500InternalServerError)
        {
            return "Beklenmeyen bir hata oluştu.";
        }

        var temiz = HassasVeriTemizleyici.Temizle(mesaj);
        return string.IsNullOrWhiteSpace(temiz)
            ? "İşlem tamamlanamadı."
            : HassasVeriTemizleyici.Truncate(temiz, 400);
    }
}
