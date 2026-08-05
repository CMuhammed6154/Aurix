using Aurix.Infrastructure.Data;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Tenant;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaOturumBaglantiServisi
{
    Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici);
    Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici);
}

/// <summary>
/// Firma DB bağlantısı. Öncelik: TenantContext (subdomain);
/// yoksa geçiş dönemi için JWT FirmaId (eski davranış).
/// </summary>
public class FirmaOturumBaglantiServisi : IFirmaOturumBaglantiServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly ITenantContextAccessor _tenantAccessor;

    public FirmaOturumBaglantiServisi(
        AurixMerkezDbContext db,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        ITenantContextAccessor tenantAccessor)
    {
        _db = db;
        _baglantiServisi = baglantiServisi;
        _tenantAccessor = tenantAccessor;
    }

    public Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici)
    {
        var tenant = _tenantAccessor.Current;
        if (tenant is not null)
        {
            JwtTenantUyumuDogrula(kullanici, tenant.FirmaId);
            return Task.FromResult(tenant.FirmaId);
        }

        // Geçiş: TenantContext yoksa JWT FirmaId (kaldırılmaya hazır — tercih edilmez).
        var firmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        if (!firmaId.HasValue)
        {
            throw new UnauthorizedAccessException("Firma oturumu bulunamadı.");
        }

        return Task.FromResult(firmaId.Value);
    }

    public async Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici)
    {
        var tenant = _tenantAccessor.Current;
        if (tenant is not null)
        {
            JwtTenantUyumuDogrula(kullanici, tenant.FirmaId);
            var baglanti = new NpgsqlConnection(tenant.ConnectionString);
            await baglanti.OpenAsync();
            return baglanti;
        }

        var firmaId = await FirmaIdAlAsync(kullanici);
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is null || !firma.AktifMi)
        {
            throw new UnauthorizedAccessException("Firma hesabı aktif değil.");
        }

        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            throw new InvalidOperationException("Firma veritabanı bağlantısı bulunamadı.");
        }

        return await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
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
