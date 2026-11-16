using System.Diagnostics;
using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Services;

namespace Aurix.Api.Middleware;

/// <summary>Eşik üstü istek sürelerini sistem loguna yazar (performans izleme).</summary>
public sealed class YavasIstekMiddleware
{
    public const int EsikMs = 1000;

    private readonly RequestDelegate _next;
    private readonly ILogger<YavasIstekMiddleware> _logger;

    public YavasIstekMiddleware(RequestDelegate next, ILogger<YavasIstekMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();
            if (sw.ElapsedMilliseconds >= EsikMs)
            {
                var path = $"{context.Request.Method} " +
                    HassasVeriTemizleyici.UrlTemizle($"{context.Request.Path}{context.Request.QueryString}");
                var istekId = IstekIdMiddleware.Al(context);
                _logger.LogWarning(
                    "Yavaş istek. SureMs={SureMs} IstekId={IstekId} Path={Path} Status={Status}",
                    sw.ElapsedMilliseconds,
                    istekId,
                    path,
                    context.Response.StatusCode);

                try
                {
                    var log = context.RequestServices.GetService<ISistemLogServisi>();
                    if (log is not null)
                    {
                        await log.EkleAsync(
                            null,
                            "YavasIstek",
                            $"SureMs={sw.ElapsedMilliseconds} Status={context.Response.StatusCode} IstekId={istekId} {path}",
                            null,
                            basariliMi: true);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "Yavaş istek log yazılamadı.");
                }
            }
        }
    }
}
