using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Api.Middleware;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Authorization;

public static class YetkiYanitYardimcisi
{
    public const string VarsayilanMesaj = "Bu işlem için yetkiniz bulunmamaktadır.";

    public static ApiHataYanit YetkiHatasi(HttpContext? httpContext = null, string? mesaj = null) =>
        ApiYanitFabrikasi.Hata(
            httpContext is null ? Guid.Empty : IstekIdMiddleware.Al(httpContext),
            HataKodlari.Yetki,
            string.IsNullOrWhiteSpace(mesaj) ? VarsayilanMesaj : mesaj.Trim());

    public static ApiHataYanit OturumHatasi(HttpContext? httpContext = null, string? mesaj = null) =>
        ApiYanitFabrikasi.Hata(
            httpContext is null ? Guid.Empty : IstekIdMiddleware.Al(httpContext),
            HataKodlari.Unauthorized,
            string.IsNullOrWhiteSpace(mesaj) ? "Oturum gerekli veya geçersiz." : mesaj.Trim());

    public static ObjectResult ForbidSonucu(string? mesaj = null, HttpContext? httpContext = null) =>
        new(YetkiHatasi(httpContext, mesaj))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };

    public static ObjectResult UnauthorizedSonucu(string? mesaj = null, HttpContext? httpContext = null) =>
        new(OturumHatasi(httpContext, mesaj))
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };

    /// <summary>Yetki reddini bloklamadan (async fire-and-forget) loglar.</summary>
    public static void YetkiReddiLogla(HttpContext httpContext, string aciklama)
    {
        try
        {
            var log = httpContext.RequestServices.GetService<ISistemLogServisi>();
            if (log is null)
            {
                return;
            }

            var user = httpContext.User;
            var kullaniciId = KimlikYardimcisi.KullaniciIdAl(user)
                ?? KimlikYardimcisi.SistemYoneticisiIdAl(user);
            var firmaId = KimlikYardimcisi.FirmaIdAl(user);
            var istekId = IstekIdMiddleware.Al(httpContext);
            var path = $"{httpContext.Request.Method} {httpContext.Request.Path}";
            var mesaj = string.IsNullOrWhiteSpace(aciklama)
                ? $"Yetkisiz erişim denemesi: {path} IstekId={istekId}"
                : $"{aciklama.Trim()} ({path}) IstekId={istekId}";

            _ = LoglaGuvenliAsync(log, kullaniciId, firmaId, mesaj);
        }
        catch
        {
            // Log hatası yetki cevabını engellemez.
        }
    }

    private static async Task LoglaGuvenliAsync(
        ISistemLogServisi log,
        int? kullaniciId,
        int? firmaId,
        string mesaj)
    {
        try
        {
            await log.EkleAsync(kullaniciId, "YetkiReddi", mesaj, firmaId, basariliMi: false);
        }
        catch
        {
            // yutulur
        }
    }
}
