using System.Text.Json;
using Aurix.Application.DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Aurix.Api.Authorization;

public static class JwtYetkiOlaylari
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void Yapilandir(JwtBearerOptions options)
    {
        options.Events ??= new JwtBearerEvents();

        options.Events.OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(
                    YetkiYanitYardimcisi.OturumHatasi(context.HttpContext),
                    JsonOptions));
        };

        options.Events.OnForbidden = async context =>
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context.HttpContext,
                "Policy / JWT forbid: yetkisiz erişim denemesi.");
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(
                    YetkiYanitYardimcisi.YetkiHatasi(context.HttpContext),
                    JsonOptions));
        };
    }
}
