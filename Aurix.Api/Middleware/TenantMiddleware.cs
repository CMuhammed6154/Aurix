using Aurix.Application.DTOs;
using Aurix.Infrastructure.Tenant;

namespace Aurix.Api.Middleware;

/// <summary>
/// Her API isteğinde tenant çözümler ve ITenantContextAccessor'a yazar.
/// Alt alan yoksa (Admin paneli vb.) sessizce geçer — mevcut akışı bozmaz.
/// Alt alan varsa ama firma çözülemezse isteği reddeder.
/// </summary>
public sealed class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantMiddleware> _logger;

    public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantContextAccessor accessor,
        ITenantCozumlemeServisi cozumleyici)
    {
        accessor.Current = null;

        var sonuc = await cozumleyici.CozumleAsync(context, context.RequestAborted);

        if (!sonuc.AltAlanVarMi)
        {
            await _next(context);
            return;
        }

        if (!sonuc.Basarili || sonuc.Context is null)
        {
            await HataYazAsync(context, sonuc);
            return;
        }

        accessor.Current = sonuc.Context;
        context.Items["TenantFirmaId"] = sonuc.Context.FirmaId;
        context.Items["TenantAltAlanAdi"] = sonuc.Context.AltAlanAdi;

        await _next(context);
    }

    private async Task HataYazAsync(HttpContext context, TenantCozumlemeSonucu sonuc)
    {
        var kod = sonuc.HataKodu ?? HataKodlari.TenantNotFound;
        var mesaj = sonuc.Mesaj ?? "Tenant çözümlenemedi.";
        var status = sonuc.StatusCode > 0 ? sonuc.StatusCode : StatusCodes.Status404NotFound;

        _logger.LogWarning(
            "Tenant middleware reddi. Kod={Kod} Path={Path}",
            kod,
            context.Request.Path);

        var istekId = IstekIdMiddleware.Al(context);
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiYanitFabrikasi.Hata(istekId, kod, mesaj));
    }
}
