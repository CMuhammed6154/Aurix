using System.Text.Json;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Aurix.Api.Authorization;

public static class JwtYetkiOlaylari
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void Yapilandir(JwtBearerOptions options) =>
        Yapilandir(options, firmaGuvenlikKontrolu: false);

    /// <summary>
    /// FirmaBearer: YetkiSurumu + AktifMi DB doğrulaması (stale JWT engeli).
    /// </summary>
    public static void YapilandirFirma(JwtBearerOptions options) =>
        Yapilandir(options, firmaGuvenlikKontrolu: true);

    private static void Yapilandir(JwtBearerOptions options, bool firmaGuvenlikKontrolu)
    {
        options.Events ??= new JwtBearerEvents();

        if (firmaGuvenlikKontrolu)
        {
            options.Events.OnTokenValidated = async context =>
            {
                var kullaniciId = KimlikYardimcisi.KullaniciIdAl(context.Principal);
                if (kullaniciId is null or <= 0)
                {
                    context.Fail("Firma oturumu geçersiz.");
                    return;
                }

                var jwtSurum = KimlikYardimcisi.YetkiSurumuAl(context.Principal);
                try
                {
                    var guvenlik = context.HttpContext.RequestServices
                        .GetRequiredService<IFirmaJwtGuvenlikServisi>();

                    var durum = await guvenlik.GuvenlikDurumuGetirAsync(
                        kullaniciId.Value,
                        context.HttpContext.RequestAborted);

                    if (durum is null
                        || !FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(
                            jwtSurum,
                            durum.Value.AktifMi,
                            durum.Value.YetkiSurumu))
                    {
                        context.Fail(
                            "Oturum yetkileri değişti veya hesap pasif. Lütfen yeniden giriş yapın.");
                    }
                }
                catch (Exception)
                {
                    context.Fail("Oturum güvenlik doğrulaması yapılamadı.");
                }
            };
        }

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
