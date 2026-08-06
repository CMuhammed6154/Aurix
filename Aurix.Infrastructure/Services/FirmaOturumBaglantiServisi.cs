using Aurix.Infrastructure.Data;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Tenant;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaOturumBaglantiServisi
{
    Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici);
    Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici);
}

/// <summary>
/// Firma DB bağlantısı. TenantContext zorunlu (subdomain / X-AltAlanAdi).
/// JWT yalnızca kimlik ve çapraz tenant uyum kontrolü için kullanılır.
/// </summary>
public class FirmaOturumBaglantiServisi : IFirmaOturumBaglantiServisi
{
    private readonly ITenantContextAccessor _tenantAccessor;

    public FirmaOturumBaglantiServisi(ITenantContextAccessor tenantAccessor)
    {
        _tenantAccessor = tenantAccessor;
    }

    public Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici)
    {
        var tenant = TenantAl(kullanici);
        return Task.FromResult(tenant.FirmaId);
    }

    public async Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici)
    {
        var tenant = TenantAl(kullanici);
        var baglanti = new NpgsqlConnection(tenant.ConnectionString);
        await baglanti.OpenAsync();
        return baglanti;
    }

    private TenantContext TenantAl(ClaimsPrincipal kullanici)
    {
        var tenant = _tenantAccessor.Current;
        if (tenant is null)
        {
            throw new UnauthorizedAccessException(
                "Tenant bağlamı yok. İstek subdomain veya X-AltAlanAdi ile firmaya çözümlenemedi.");
        }

        JwtTenantUyumuDogrula(kullanici, tenant.FirmaId);
        return tenant;
    }

    private static void JwtTenantUyumuDogrula(ClaimsPrincipal kullanici, int tenantFirmaId)
    {
        var jwtFirmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        if (jwtFirmaId.HasValue && jwtFirmaId.Value != tenantFirmaId)
        {
            throw new UnauthorizedAccessException(
                "Oturum firması ile istek tenant'ı uyuşmuyor.");
        }
    }
}
