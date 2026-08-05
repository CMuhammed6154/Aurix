using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Aurix.Api.Authorization;

/// <summary>Policy 401/403 cevaplarını standart ApiHataCevabi biçimine çevirir.</summary>
public sealed class AurixAuthorizationSonucHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _varsayilan = new();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Challenged)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(YetkiYanitYardimcisi.OturumHatasi(context), JsonOptions));
            return;
        }

        if (authorizeResult.Forbidden)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context,
                "Policy reddi: yetkisiz erişim denemesi.");
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(YetkiYanitYardimcisi.YetkiHatasi(context), JsonOptions));
            return;
        }

        await _varsayilan.HandleAsync(next, context, policy, authorizeResult);
    }
}
