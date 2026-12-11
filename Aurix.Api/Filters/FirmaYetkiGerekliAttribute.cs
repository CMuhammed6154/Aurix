using Aurix.Api.Middleware;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// Firma JWT + izin (Yetki) kontrolü + firma lisans modül kontrolü.
/// Firma yöneticisi rolleri (Admin / FirmaYonetici / Yönetici / Firma Sahibi) ROL izin kontrolünü
/// geçer — ancak lisans modül kontrolünü GEÇMEZ: rol yetkisi ve firma lisansı birbirinden
/// bağımsız iki koşuldur, ikisi de ayrı ayrı sağlanmalıdır (C-14).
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

        if (_yetkiKodlari.Length > 0 && !LisansModulKontrolGec(context))
        {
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

    /// <summary>
    /// İstenen yetki kodlarının ait olduğu lisans modülü firmanın aktif paketinde var mı.
    /// Tenant (lisans) bilgisi çözülememişse GÜVENLİ TARAFTA kalınır: erişim reddedilir —
    /// asla "bilemedim, tüm modülleri aç" davranışına düşülmez.
    /// </summary>
    private bool LisansModulKontrolGec(AuthorizationFilterContext context)
    {
        var tenant = context.HttpContext.RequestServices
            .GetRequiredService<ITenantContextAccessor>().Current;

        if (tenant is null)
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context.HttpContext,
                "Firma lisans bağlamı çözülemeden endpointine erişim denendi.");
            context.Result = YetkiYanitYardimcisi.ForbidSonucu(httpContext: context.HttpContext);
            return false;
        }

        var moduller = _yetkiKodlari.Select(YetkiKodlari.ModulAdiAl).Where(m => m is not null);
        var moduleGerekli = moduller.Any();
        if (!moduleGerekli)
        {
            return true;
        }

        if (moduller.Any(m => LisansModulYardimcisi.ModulAktifMi(tenant.LisansModulleri, m)))
        {
            return true;
        }

        YetkiYanitYardimcisi.YetkiReddiLogla(
            context.HttpContext,
            $"Firma lisansında modül yok. Gereken yetkiler: {string.Join(", ", _yetkiKodlari)}");

        var istekId = IstekIdMiddleware.Al(context.HttpContext);
        context.Result = new ObjectResult(ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.LisansModulYok,
            "Bu işlem firmanızın lisans paketinde yer almıyor."))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
        return false;
    }
}

/// <summary>
/// Alt sayfa (örn. Kasa → Masraf) yetki kontrolü. HTTP yöntemine göre
/// <c>GET → Goruntule</c>, <c>POST → Ekle</c>, <c>PUT/PATCH → Guncelle</c>, <c>DELETE → Sil</c>
/// kodunu (<c>Kasa.Masraf.Ekle</c> gibi) arar. Lisans modülü ve firma yöneticisi kuralları
/// <see cref="FirmaYetkiGerekliAttribute"/> ile aynıdır.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class FirmaAltSayfaYetkiAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _modul;
    private readonly string _claimOnEki;

    /// <param name="claimOnEki">Örn. <c>Kasa.Masraf</c>; ilk bölüm lisans modülüdür.</param>
    public FirmaAltSayfaYetkiAttribute(string claimOnEki)
    {
        _claimOnEki = claimOnEki;
        _modul = claimOnEki.Split('.')[0];
    }

    public static string AksiyonAl(string httpYontemi) => httpYontemi.ToUpperInvariant() switch
    {
        "GET" or "HEAD" or "OPTIONS" => "Goruntule",
        "POST" => "Ekle",
        "PUT" or "PATCH" => "Guncelle",
        "DELETE" => "Sil",
        _ => "Guncelle"
    };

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

        var tenant = context.HttpContext.RequestServices
            .GetRequiredService<ITenantContextAccessor>().Current;
        if (tenant is null || !LisansModulYardimcisi.ModulAktifMi(tenant.LisansModulleri, _modul))
        {
            YetkiYanitYardimcisi.YetkiReddiLogla(
                context.HttpContext,
                $"Firma lisansında modül yok veya lisans bağlamı çözülemedi: {_modul}");
            var istekId = IstekIdMiddleware.Al(context.HttpContext);
            context.Result = new ObjectResult(ApiYanitFabrikasi.Hata(
                istekId,
                HataKodlari.LisansModulYok,
                "Bu işlem firmanızın lisans paketinde yer almıyor."))
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        var gereken = $"{_claimOnEki}.{AksiyonAl(context.HttpContext.Request.Method)}";
        if (KimlikYardimcisi.YetkiVarMi(kullanici, gereken) || YetkiSeviyeleri.FirmaYoneticisiMi(kullanici))
        {
            return;
        }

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
