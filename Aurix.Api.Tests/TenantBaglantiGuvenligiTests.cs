using System.Security.Claims;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Services;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Http;
using Npgsql;

namespace Aurix.Api.Tests;

/// <summary>
/// Düzeltme 08: AcTenantAsync defense-in-depth.
/// </summary>
public class TenantBaglantiGuvenligiTests
{
    [Fact]
    public async Task TenantContext_olmadan_AcTenantAsync_basarisiz()
    {
        var accessor = new TenantContextAccessor();
        var fabrika = new FirmaDbBaglantiFabrikasi(
            accessor, new SahteOturum(), new SahteSifreli());

        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => fabrika.AcTenantAsync());
        Assert.Equal(TenantBaglantiGuvenligi.TenantYokMesaji, ex.Message);
    }

    [Fact]
    public void TenantContext_olmadan_BaglantiIcinDogrula_basarisiz()
    {
        var ex = Assert.Throws<UnauthorizedAccessException>(
            () => TenantBaglantiGuvenligi.BaglantiIcinDogrula(null));
        Assert.Equal(TenantBaglantiGuvenligi.TenantYokMesaji, ex.Message);
    }

    [Fact]
    public void Gecerli_TenantContext_ile_dogrulama_basarili()
    {
        var tenant = GecerliTenant(firmaId: 10, db: "aurix_firma_10");
        var sonuc = TenantBaglantiGuvenligi.BaglantiIcinDogrula(tenant);
        Assert.Same(tenant, sonuc);
        Assert.Equal(10, sonuc.FirmaId);
    }

    [Fact]
    public void TenantContext_FirmaId_gecerli_firma_ile_eslesir()
    {
        var tenant = GecerliTenant(firmaId: 42, db: "db_42");
        Assert.True(TenantBaglantiGuvenligi.BaglantiIcinGecerliMi(tenant));
        Assert.Equal(42, tenant.FirmaId);
    }

    [Fact]
    public void Yanlis_FirmaId_sifir_veya_negatif_red()
    {
        var tenant = GecerliTenant(firmaId: 0, db: "db_x");
        Assert.Throws<UnauthorizedAccessException>(
            () => TenantBaglantiGuvenligi.BaglantiIcinDogrula(tenant));
    }

    [Fact]
    public void Jwt_FirmaId_Tenant_uyusmazsa_red()
    {
        var tenant = GecerliTenant(firmaId: 10, db: "db_10");
        var jwt = Principal(firmaId: 99);
        var ex = Assert.Throws<UnauthorizedAccessException>(
            () => TenantBaglantiGuvenligi.BaglantiIcinDogrula(tenant, jwt));
        Assert.Equal(TenantBaglantiGuvenligi.JwtUyusmazlikMesaji, ex.Message);
    }

    [Fact]
    public void Jwt_FirmaId_Tenant_uyumlu_basarili()
    {
        var tenant = GecerliTenant(firmaId: 10, db: "db_10");
        TenantBaglantiGuvenligi.BaglantiIcinDogrula(tenant, Principal(10));
    }

    [Fact]
    public void Host_Subdomain_tenant_cozumleme_ayiklama_calisiyor()
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString("firmaa.aurix.com");
        Assert.Equal("firmaa", TenantCozumlemeServisi.AltAlanAdiAyikla(ctx));
    }

    [Fact]
    public void X_AltAlanAdi_header_calismaya_devam_ediyor()
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = "kuyumcu_b";
        ctx.Request.Host = new HostString("api.aurix.com");
        Assert.Equal("kuyumcu_b", TenantCozumlemeServisi.AltAlanAdiAyikla(ctx));
    }

    [Fact]
    public void Client_FirmaId_query_tenant_secimini_degistiremez()
    {
        // Tenant yalnızca header/host; query/body FirmaId yok sayılır
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString("firmaa.aurix.com");
        ctx.Request.QueryString = new QueryString("?FirmaId=999");
        Assert.Equal("firmaa", TenantCozumlemeServisi.AltAlanAdiAyikla(ctx));
        Assert.Null(ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi].FirstOrDefault());
    }

    [Fact]
    public void Client_connection_bilgisi_TenantContext_disinda_kullanilamaz()
    {
        // AcTenantAsync parametre almaz; CS yalnızca doğrulanmış TenantContext'ten
        var accessor = new TenantContextAccessor
        {
            Current = GecerliTenant(10, "db_10")
        };
        // Zehirlenmiş: VeritabaniAdi ≠ CS Database → red (client CS enjekte edilemez)
        accessor.Current = new TenantContext
        {
            FirmaId = 10,
            AltAlanAdi = "firmaa",
            VeritabaniAdi = "db_10",
            ConnectionString = "Host=localhost;Database=db_HACKED;Username=u;Password=p",
            AktifMi = true
        };
        var ex = Assert.Throws<UnauthorizedAccessException>(
            () => TenantBaglantiGuvenligi.BaglantiIcinDogrula(accessor.Current));
        Assert.Equal(TenantBaglantiGuvenligi.BaglantiUyusmazlikMesaji, ex.Message);
    }

    [Fact]
    public void FirmaA_kullanicisi_FirmaB_DB_erisemez()
    {
        var tenantB = GecerliTenant(firmaId: 20, db: "db_firma_b");
        var jwtA = Principal(firmaId: 10);
        var ex = Assert.Throws<UnauthorizedAccessException>(
            () => TenantBaglantiGuvenligi.BaglantiIcinDogrula(tenantB, jwtA));
        Assert.Equal(TenantBaglantiGuvenligi.JwtUyusmazlikMesaji, ex.Message);
    }

    [Fact]
    public void Tenant_DB_yalnizca_cozumlenmis_tenant_uzerinden()
    {
        Assert.False(TenantBaglantiGuvenligi.BaglantiIcinGecerliMi(null));
        Assert.True(TenantBaglantiGuvenligi.BaglantiIcinGecerliMi(
            GecerliTenant(1, "db_1"), Principal(1)));
    }

    [Fact]
    public void Eksik_AltAlanAdi_veya_VeritabaniAdi_red()
    {
        Assert.Throws<UnauthorizedAccessException>(() =>
            TenantBaglantiGuvenligi.BaglantiIcinDogrula(new TenantContext
            {
                FirmaId = 1,
                AltAlanAdi = "",
                VeritabaniAdi = "db",
                ConnectionString = "Host=h;Database=db;Username=u;Password=p",
                AktifMi = true
            }));
    }

    [Fact]
    public async Task AcTenantAsync_HttpContext_Jwt_uyumsuz_red()
    {
        var accessor = new TenantContextAccessor
        {
            Current = GecerliTenant(10, "db_10")
        };
        var http = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = Principal(99)
            }
        };
        var fabrika = new FirmaDbBaglantiFabrikasi(
            accessor, new SahteOturum(), new SahteSifreli(), http);

        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => fabrika.AcTenantAsync());
        Assert.Equal(TenantBaglantiGuvenligi.JwtUyusmazlikMesaji, ex.Message);
    }

    [Fact]
    public void TenantContextAccessor_Gerekli_tam_dogrulama()
    {
        var accessor = new TenantContextAccessor();
        var ex = Assert.Throws<UnauthorizedAccessException>(() => accessor.Gerekli());
        Assert.Equal(TenantBaglantiGuvenligi.TenantYokMesaji, ex.Message);

        accessor.Current = GecerliTenant(3, "db_3");
        Assert.Equal(3, accessor.Gerekli().FirmaId);
    }

    private static TenantContext GecerliTenant(int firmaId, string db) => new()
    {
        FirmaId = firmaId,
        AltAlanAdi = $"firma{firmaId}",
        VeritabaniAdi = db,
        ConnectionString = $"Host=127.0.0.1;Database={db};Username=u;Password=p",
        FirmaGuid = Guid.NewGuid(),
        FirmaAdi = "Test",
        AktifMi = true
    };

    private static ClaimsPrincipal Principal(int firmaId)
    {
        var claims = new[]
        {
            new Claim("FirmaId", firmaId.ToString()),
            new Claim("KullaniciId", "1")
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }

    private sealed class SahteOturum : IFirmaOturumBaglantiServisi
    {
        public Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici) =>
            throw new NotSupportedException();

        public Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici) => Task.FromResult(1);
    }

    private sealed class SahteSifreli : IFirmaDatabaseBaglantiServisi
    {
        public Task<NpgsqlConnection> AcAsync(string sifreliBaglantiBilgisi) =>
            throw new NotSupportedException();
    }
}
