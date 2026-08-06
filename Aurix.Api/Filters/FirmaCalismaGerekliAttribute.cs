using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Api.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// ERP endpoint'leri için FirmaCalismaContext zorunlu (tenant + aktif şube).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class FirmaCalismaGerekliAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var accessor = context.HttpContext.RequestServices.GetRequiredService<IFirmaCalismaContextAccessor>();
        if (accessor.Current is not null)
        {
            await next();
            return;
        }

        var istekId = IstekIdMiddleware.Al(context.HttpContext);
        context.Result = new ObjectResult(ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.SubeRequired,
            "ERP işlemi için firma çalışma bağlamı zorunludur (X-AltAlanAdi + X-Sube-Id)."))
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
    }
}
