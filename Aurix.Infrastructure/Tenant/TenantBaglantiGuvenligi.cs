using System.Security.Claims;
using Aurix.Application.Helpers;
using Npgsql;

namespace Aurix.Infrastructure.Tenant;

/// <summary>
/// Firma DB bağlantısı açmadan önce TenantContext defense-in-depth doğrulaması.
/// Tenant çözümleme kaynağı değildir; yalnızca çözümlenmiş bağlamı sertleştirir.
/// Connection string / DB adı client'tan alınmaz — yalnızca TenantContext.
/// </summary>
public static class TenantBaglantiGuvenligi
{
    public const string TenantYokMesaji = "Tenant bilgisi bulunamadı.";
    public const string BaglantiUyusmazlikMesaji = "Tenant bağlantı bilgisi geçersiz.";
    public const string JwtUyusmazlikMesaji = "Oturum firması ile istek tenant'ı uyuşmuyor.";

    /// <summary>
    /// Bağlantı açmadan önce: TenantContext zorunlu + alan bütünlüğü +
    /// CS Database ≡ VeritabaniAdi + (varsa) JWT FirmaId uyumu.
    /// </summary>
    public static TenantContext BaglantiIcinDogrula(
        TenantContext? tenant,
        ClaimsPrincipal? kullanici = null)
    {
        if (tenant is null)
        {
            throw new UnauthorizedAccessException(TenantYokMesaji);
        }

        if (tenant.FirmaId <= 0 ||
            string.IsNullOrWhiteSpace(tenant.AltAlanAdi) ||
            string.IsNullOrWhiteSpace(tenant.VeritabaniAdi) ||
            string.IsNullOrWhiteSpace(tenant.ConnectionString))
        {
            throw new UnauthorizedAccessException(TenantYokMesaji);
        }

        ConnectionStringTenantIleUyumluMu(tenant);
        JwtTenantUyumuDogrula(kullanici, tenant.FirmaId);
        return tenant;
    }

    /// <summary>
    /// TenantContext.ConnectionString içindeki Database, VeritabaniAdi ile eşleşmeli.
    /// Farklı kaynaklardan CS birleştirmeyi engeller.
    /// </summary>
    public static void ConnectionStringTenantIleUyumluMu(TenantContext tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);

        try
        {
            var builder = new NpgsqlConnectionStringBuilder(tenant.ConnectionString);
            if (string.IsNullOrWhiteSpace(builder.Database) ||
                !string.Equals(
                    builder.Database.Trim(),
                    tenant.VeritabaniAdi.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(BaglantiUyusmazlikMesaji);
            }
        }
        catch (ArgumentException)
        {
            throw new UnauthorizedAccessException(BaglantiUyusmazlikMesaji);
        }
    }

    /// <summary>
    /// JWT FirmaId claim varsa TenantContext.FirmaId ile aynı olmalı.
    /// Claim yoksa (anon / henüz auth) atlanır — JWT tenant çözümlemez.
    /// </summary>
    public static void JwtTenantUyumuDogrula(ClaimsPrincipal? kullanici, int tenantFirmaId)
    {
        if (tenantFirmaId <= 0)
        {
            throw new UnauthorizedAccessException(TenantYokMesaji);
        }

        var jwtFirmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        if (jwtFirmaId.HasValue && jwtFirmaId.Value != tenantFirmaId)
        {
            throw new UnauthorizedAccessException(JwtUyusmazlikMesaji);
        }
    }

    /// <summary>
    /// Soft kontrol: bağlantı açılabilir mi? (exception yok).
    /// </summary>
    public static bool BaglantiIcinGecerliMi(
        TenantContext? tenant,
        ClaimsPrincipal? kullanici = null)
    {
        try
        {
            BaglantiIcinDogrula(tenant, kullanici);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}
