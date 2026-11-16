using System.Security.Claims;
using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Aurix.Api.Tests;

/// <summary>
/// C-14: FirmaYetkiGerekliAttribute artık rol yetkisinin yanında firma lisans modülünü de
/// ayrı bir koşul olarak denetler — ikisi de bağımsız sağlanmalı. Gerçek DB gerektirmez;
/// ITenantContextAccessor sahte (fake) bir TenantContext ile DI'a kaydedilir.
/// </summary>
public class FirmaYetkiGerekliAttributeTests
{
    private static ClaimsPrincipal FirmaKullanici(
        int firmaId = 1,
        string[]? roller = null,
        string[]? yetkiler = null)
    {
        var claims = new List<Claim> { new("FirmaId", firmaId.ToString()) };
        foreach (var r in roller ?? [])
        {
            claims.Add(new Claim("Rol", r));
        }

        foreach (var y in yetkiler ?? [])
        {
            claims.Add(new Claim("Yetki", y));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }

    private static TenantContext Tenant(IReadOnlyList<string>? moduller = null, bool lisansGecerliMi = true) => new()
    {
        FirmaId = 1,
        AltAlanAdi = "demo",
        VeritabaniAdi = "aurix_demo",
        ConnectionString = "fake",
        LisansGecerliMi = lisansGecerliMi,
        LisansModulleri = moduller ?? []
    };

    private static AuthorizationFilterContext ContextOlustur(ClaimsPrincipal kullanici, TenantContext? tenant)
    {
        var servisler = new ServiceCollection();
        servisler.AddSingleton<ITenantContextAccessor>(new TenantContextAccessor { Current = tenant });

        var httpContext = new DefaultHttpContext
        {
            RequestServices = servisler.BuildServiceProvider(),
            User = kullanici
        };

        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        return new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());
    }

    [Fact]
    public void Rol_yetkisi_ve_lisans_modulu_varsa_erisim_serbest()
    {
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(yetkiler: [YetkiKodlari.Kur.Goruntule]);
        var ctx = ContextOlustur(kullanici, Tenant(["Kur"]));

        attr.OnAuthorization(ctx);

        Assert.Null(ctx.Result);
    }

    [Fact]
    public void Rol_yetkisi_var_ama_lisans_modulu_yoksa_reddedilir()
    {
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(yetkiler: [YetkiKodlari.Kur.Goruntule]);
        // Lisans paketinde sadece Cari var — Kur yok.
        var ctx = ContextOlustur(kullanici, Tenant(["Cari"]));

        attr.OnAuthorization(ctx);

        Assert.NotNull(ctx.Result);
        var sonuc = Assert.IsType<ObjectResult>(ctx.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, sonuc.StatusCode);
    }

    [Fact]
    public void Firma_yoneticisi_rol_kontrolunu_gecer_ama_lisans_modulu_yoksa_yine_reddedilir()
    {
        // Yönetici rolü, ROL yetkisi kontrolünü atlar — ama lisans modül kontrolünü atlamamalı.
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(roller: ["Yönetici"]);
        var ctx = ContextOlustur(kullanici, Tenant(["Cari"]));

        attr.OnAuthorization(ctx);

        Assert.NotNull(ctx.Result);
        var sonuc = Assert.IsType<ObjectResult>(ctx.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, sonuc.StatusCode);
    }

    [Fact]
    public void Firma_yoneticisi_lisans_modulu_varsa_erisim_serbest()
    {
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(roller: ["Yönetici"]);
        var ctx = ContextOlustur(kullanici, Tenant(["Kur"]));

        attr.OnAuthorization(ctx);

        Assert.Null(ctx.Result);
    }

    [Fact]
    public void Bos_modul_listesi_kisit_yok_sayilir()
    {
        // LisansPaketi.ModulListesi boşsa (kısıt yok) — mevcut iş kuralı korunur.
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(yetkiler: [YetkiKodlari.Kur.Goruntule]);
        var ctx = ContextOlustur(kullanici, Tenant([]));

        attr.OnAuthorization(ctx);

        Assert.Null(ctx.Result);
    }

    [Fact]
    public void Tenant_cozulmemisse_fail_closed_reddedilir()
    {
        // Lisans/tenant bilgisi yoksa "bilemedim, tüm modülleri aç" yapılmaz — reddedilir.
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Goruntule);
        var kullanici = FirmaKullanici(yetkiler: [YetkiKodlari.Kur.Goruntule]);
        var ctx = ContextOlustur(kullanici, tenant: null);

        attr.OnAuthorization(ctx);

        Assert.NotNull(ctx.Result);
    }

    [Fact]
    public void Yetki_kodu_olmayan_endpointte_lisans_kontrolu_atlanir()
    {
        // _yetkiKodlari boşsa (herhangi bir firma kullanıcısı erişebilir) modül eşlemesi yok.
        var attr = new FirmaYetkiGerekliAttribute();
        var kullanici = FirmaKullanici();
        var ctx = ContextOlustur(kullanici, Tenant(["Cari"]));

        attr.OnAuthorization(ctx);

        Assert.Null(ctx.Result);
    }

    [Fact]
    public void Lisans_modulu_var_ama_rol_yetkisi_yoksa_reddedilir()
    {
        var attr = new FirmaYetkiGerekliAttribute(YetkiKodlari.Kur.Guncelle);
        // Kullanıcı sadece görüntüleme yetkisine sahip, güncelleme yetkisi yok, yönetici de değil.
        var kullanici = FirmaKullanici(yetkiler: [YetkiKodlari.Kur.Goruntule]);
        var ctx = ContextOlustur(kullanici, Tenant(["Kur"]));

        attr.OnAuthorization(ctx);

        Assert.NotNull(ctx.Result);
    }
}
