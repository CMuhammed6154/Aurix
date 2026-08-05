using Aurix.Application.DTOs;
using Aurix.Api.Middleware;
using Aurix.Application.SubeContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// Endpoint şube bağlamı gerektirir. X-Sube-Id yoksa ERR_SUBE_REQUIRED.
/// Middleware geçerli header ile bağlamı doldurmuş olmalıdır.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SubeContextGerekliAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var accessor = context.HttpContext.RequestServices.GetRequiredService<ISubeContextAccessor>();
        if (accessor.Current is not null)
        {
            await next();
            return;
        }

        var istekId = IstekIdMiddleware.Al(context.HttpContext);
        context.Result = new ObjectResult(ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.SubeRequired,
            "Aktif şube bilgisi zorunludur. X-Sube-Id header gönderin."))
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
    }
}
