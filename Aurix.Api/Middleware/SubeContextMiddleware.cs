using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.SubeContext;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Authentication;

namespace Aurix.Api.Middleware;

/// <summary>
/// Firma JWT isteklerinde X-Sube-Id varsa doğrular ve ISubeContextAccessor'a yazar.
/// FirmaId TenantContext'ten çözülür; header yoksa bağlam boş kalır (opsiyonel).
/// Zorunluluk: [SubeContextGerekli] veya [FirmaCalismaGerekli].
/// </summary>
public sealed class SubeContextMiddleware
{
    public const string FirmaBearerScheme = "FirmaBearer";

    private readonly RequestDelegate _next;
    private readonly ILogger<SubeContextMiddleware> _logger;

    public SubeContextMiddleware(RequestDelegate next, ILogger<SubeContextMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ISubeContextAccessor accessor,
        ISubeContextDogrulayici dogrulayici,
        ITenantContextAccessor tenantAccessor)
    {
        accessor.Current = null;

        // Firma istemcisi: tenant veya Firma JWT claim
        var tenantVar = tenantAccessor.Current is not null;
        var firmaJwt = KimlikYardimcisi.FirmaIdAl(context.User);
        if (!tenantVar && (firmaJwt is null or <= 0))
        {
            await _next(context);
            return;
        }

        context.Request.Headers.TryGetValue(SubeContextKurucu.HeaderAdi, out var headerValues);
        var header = headerValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(header))
        {
            await _next(context);
            return;
        }

        // UseAuthentication yalnızca varsayılan (Admin) şemasını doğrular.
        // FirmaBearer Authorization aşamasında seçilir; şube middleware'i daha önce çalıştığı için
        // ERP isteklerinde KullaniciId claim'i burada açıkça yüklenmelidir.
        await FirmaBearerKimliginiYukleAsync(context);

        var sonuc = await dogrulayici.DogrulaHeaderAsync(context.User, header, context.RequestAborted);

        if (sonuc is null)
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
        await _next(context);
    }

    private static async Task FirmaBearerKimliginiYukleAsync(HttpContext context)
    {
        if (KimlikYardimcisi.KullaniciIdAl(context.User) is > 0)
        {
            return;
        }

        var auth = await context.AuthenticateAsync(FirmaBearerScheme);
        if (auth.Succeeded && auth.Principal is not null)
        {
            context.User = auth.Principal;
        }
    }

    private async Task HataYazAsync(HttpContext context, SubeContextDogrulamaSonucu sonuc)
    {
        var kod = sonuc.HataKodu ?? HataKodlari.SubeYetki;
        var mesaj = sonuc.Mesaj ?? "Şube bağlamı geçersiz.";
        var status = sonuc.StatusCode;

        _logger.LogWarning(
            "Şube bağlamı reddedildi. Kod={Kod} Path={Path}",
            kod,
            context.Request.Path);

        if (kod is HataKodlari.SubeYetki or HataKodlari.SubePasif)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(context, $"SubeContext:{kod} {mesaj}");
        }

        var istekId = IstekIdMiddleware.Al(context);
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiYanitFabrikasi.Hata(istekId, kod, mesaj));
    }
}
