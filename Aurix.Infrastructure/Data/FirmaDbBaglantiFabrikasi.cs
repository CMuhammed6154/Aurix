using System.Data.Common;
using System.Security.Claims;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Tenant;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Npgsql;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB bağlantı fabrikası (FirmaDbConnectionFactory).
/// AcTenantAsync: yalnızca doğrulanmış TenantContext.ConnectionString (client CS yok).
/// </summary>
public sealed class FirmaDbBaglantiFabrikasi : IFirmaDbBaglantiFabrikasi
{
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IFirmaDatabaseBaglantiServisi _sifreliBaglanti;
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public FirmaDbBaglantiFabrikasi(
        ITenantContextAccessor tenantAccessor,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IFirmaDatabaseBaglantiServisi sifreliBaglanti,
        IHttpContextAccessor? httpContextAccessor = null)
    {
        _tenantAccessor = tenantAccessor;
        _oturumBaglanti = oturumBaglanti;
        _sifreliBaglanti = sifreliBaglanti;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<DbConnection> AcTenantAsync(CancellationToken iptalToken = default)
    {
        // Defense-in-depth: TenantContext zorunlu + alan bütünlüğü + CS/DB eşleşmesi + JWT uyumu
        var kullanici = _httpContextAccessor?.HttpContext?.User;
        var tenant = TenantBaglantiGuvenligi.BaglantiIcinDogrula(_tenantAccessor.Current, kullanici);
        return await AcDuzAsync(tenant.ConnectionString, iptalToken);
    }

    public Task<DbConnection> AcOturumAsync(
        ClaimsPrincipal kullanici,
        CancellationToken iptalToken = default)
    {
        // TenantContext zorunlu; JWT yalnızca uyum kontrolü (FirmaOturumBaglantiServisi).
        _ = iptalToken;
        return AcOturumNpgsqlAsync(kullanici);
    }

    public Task<DbConnection> AcSifreliAsync(
        string sifreliBaglantiBilgisi,
        CancellationToken iptalToken = default)
    {
        // Admin / migration / arka plan — TenantContext gerektirmez (bilinçli).
        _ = iptalToken;
        return AcSifreliNpgsqlAsync(sifreliBaglantiBilgisi);
    }

    public async Task<DbConnection> AcDuzAsync(
        string baglantiDizesi,
        CancellationToken iptalToken = default)
    {
        if (string.IsNullOrWhiteSpace(baglantiDizesi))
        {
            throw new InvalidOperationException("Firma bağlantı dizesi boş.");
        }

        var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync(iptalToken);
        return baglanti;
    }

    public async Task<IFirmaDbOturum> OturumAcTenantAsync(CancellationToken iptalToken = default)
    {
        var baglanti = await AcTenantAsync(iptalToken);
        return new FirmaDbOturum(NpgsqlOlarak(baglanti), baglantiyiKapat: true);
    }

    public async Task<IFirmaDbOturum> OturumAcAsync(
        ClaimsPrincipal kullanici,
        CancellationToken iptalToken = default)
    {
        var baglanti = await AcOturumAsync(kullanici, iptalToken);
        return new FirmaDbOturum(NpgsqlOlarak(baglanti), baglantiyiKapat: true);
    }

    private async Task<DbConnection> AcOturumNpgsqlAsync(ClaimsPrincipal kullanici) =>
        await _oturumBaglanti.AcAsync(kullanici);

    private async Task<DbConnection> AcSifreliNpgsqlAsync(string sifreli) =>
        await _sifreliBaglanti.AcAsync(sifreli);

    internal static NpgsqlConnection NpgsqlOlarak(DbConnection baglanti) =>
        baglanti as NpgsqlConnection
        ?? throw new InvalidOperationException("Firma DB yalnızca PostgreSQL bağlantısı destekler.");
}
