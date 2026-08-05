using Aurix.Api.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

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
            context.Result = new UnauthorizedResult();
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

        // Ayarlar yönetimi: Admin / Yönetici (eski: Firma Sahibi)
        if (KimlikYardimcisi.RolVarMi(kullanici, "Admin", "Yönetici", "Firma Sahibi"))
        {
            return;
        }

        context.Result = new ObjectResult(new { Mesaj = "Bu işlem için yetkiniz yok." })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class FirmaYonetimGerekliAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var kullanici = context.HttpContext.User;
        if (kullanici.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!KimlikYardimcisi.RolVarMi(kullanici, "Admin", "Yönetici", "Firma Sahibi"))
        {
            context.Result = new ObjectResult(new { Mesaj = "Bu işlem için yönetici yetkisi gerekir." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
