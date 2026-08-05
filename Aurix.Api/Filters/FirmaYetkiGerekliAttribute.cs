using Aurix.Application.Authorization;
using Aurix.Application.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// Firma JWT + izin (Yetki) kontrolü.
/// Firma yöneticisi rolleri (Admin / FirmaYonetici / Yönetici / Firma Sahibi) izin kontrolünü geçer.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class FirmaYetkiGerekliAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _yetkiKodlari;

    public FirmaYetkiGerekliAttribute(params string[] yetkiKodlari)
    {
        _yetkiKodlari = yetkiKodlari;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var kullanici = context.HttpContext.User;
        if (kullanici.Identity?.IsAuthenticated != true)
        {
            context.Result = YetkiYanitYardimcisi.UnauthorizedSonucu(httpContext: context.HttpContext);
            return;
        }

        if (!KimlikYardimcisi.FirmaIdAl(kullanici).HasValue)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context.HttpContext,
                "Firma JWT olmadan firma endpointine erişim denendi.");
            context.Result = YetkiYanitYardimcisi.ForbidSonucu(httpContext: context.HttpContext);
            return;
        }

        if (_yetkiKodlari.Length == 0)
        {
            return;
        }

        if (_yetkiKodlari.Any(kod => KimlikYardimcisi.YetkiVarMi(kullanici, kod)))
        {
            return;
        }

        if (YetkiSeviyeleri.FirmaYoneticisiMi(kullanici))
        {
            return;
        }

        var gereken = string.Join(", ", _yetkiKodlari);
        YetkiYanitYardimcisi.YetkiReddiLogla(
            context.HttpContext,
            $"Kullanıcı yetkisiz işlem denemesi yaptı. Gereken: {gereken}");
        context.Result = YetkiYanitYardimcisi.ForbidSonucu(httpContext: context.HttpContext);
    }
}

/// <summary>Firma yöneticisi seviyesi (Admin / FirmaYonetici / Yönetici / Firma Sahibi) zorunlu.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class FirmaYonetimGerekliAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var kullanici = context.HttpContext.User;
        if (kullanici.Identity?.IsAuthenticated != true)
        {
            context.Result = YetkiYanitYardimcisi.UnauthorizedSonucu(httpContext: context.HttpContext);
            return;
        }

        if (!KimlikYardimcisi.FirmaIdAl(kullanici).HasValue)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context.HttpContext,
                "Firma JWT olmadan yönetim endpointine erişim denendi.");
            context.Result = YetkiYanitYardimcisi.ForbidSonucu(httpContext: context.HttpContext);
            return;
        }

        if (YetkiSeviyeleri.FirmaYoneticisiMi(kullanici))
        {
            return;
        }

        YetkiYanitYardimcisi.YetkiReddiLogla(
            context.HttpContext,
            "Kullanıcı yönetici yetkisi gerektiren işleme erişmeye çalıştı.");
        context.Result = YetkiYanitYardimcisi.ForbidSonucu(
            "Bu işlem için yönetici yetkisi gerekir.",
            context.HttpContext);
    }
}
