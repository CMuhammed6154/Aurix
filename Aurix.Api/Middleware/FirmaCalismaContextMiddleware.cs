using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.SubeContext;
using Aurix.Domain.Rules;
using Aurix.Infrastructure.Tenant;

namespace Aurix.Api.Middleware;

/// <summary>
/// Tenant + SubeContext birleşiminden FirmaCalismaContext üretir.
/// ERP modülleri IFirmaCalismaContextAccessor kullanır.
/// </summary>
public sealed class FirmaCalismaContextMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<FirmaCalismaContextMiddleware> _logger;

    public FirmaCalismaContextMiddleware(
        RequestDelegate next,
        ILogger<FirmaCalismaContextMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantContextAccessor tenantAccessor,
        ISubeContextAccessor subeAccessor,
        IFirmaCalismaContextAccessor calismaAccessor)
    {
        calismaAccessor.Current = null;

        var tenant = tenantAccessor.Current;
        var sube = subeAccessor.Current;

        if (tenant is not null && sube is not null)
        {
            if (!FirmaCalismaKurallari.FirmaSubeUyumuVarMi(tenant.FirmaId, sube.FirmaId))
            {
                _logger.LogWarning(
                    "FirmaCalismaContext reddedildi: tenant/şube firma uyumsuz. Tenant={Tenant} SubeFirma={SubeFirma}",
                    tenant.FirmaId,
                    sube.FirmaId);

                var istekId = IstekIdMiddleware.Al(context);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(ApiYanitFabrikasi.Hata(
                    istekId,
                    HataKodlari.TenantUyusmazlik,
                    "Oturum firması ile şube tenant'ı uyuşmuyor."));
                return;
            }

            calismaAccessor.Current = FirmaCalismaContextKurucu.Olustur(
                tenant.FirmaId,
                sube.SubeId,
                sube.KullaniciId,
                sube.SubeGuid);
        }

        await _next(context);
    }
}
