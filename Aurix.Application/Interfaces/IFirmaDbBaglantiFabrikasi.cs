using System.Security.Claims;
using Npgsql;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma (tenant) DB bağlantı fabrikası.
/// TenantContext / oturum / şifreli bağlantı üzerinden açık NpgsqlConnection üretir.
/// </summary>
public interface IFirmaDbBaglantiFabrikasi
{
    /// <summary>Aktif TenantContext üzerinden bağlantı açar (zorunlu tenant).</summary>
    Task<NpgsqlConnection> AcTenantAsync(CancellationToken iptalToken = default);

    /// <summary>Firma kullanıcı oturumu: TenantContext zorunlu + JWT tenant uyum kontrolü.</summary>
    Task<NpgsqlConnection> AcOturumAsync(
        ClaimsPrincipal kullanici,
        CancellationToken iptalToken = default);

    /// <summary>Merkezdeki şifreli bağlantı bilgisi ile açar (admin / arka plan).</summary>
    Task<NpgsqlConnection> AcSifreliAsync(
        string sifreliBaglantiBilgisi,
        CancellationToken iptalToken = default);

    /// <summary>Düz connection string ile açar.</summary>
    Task<NpgsqlConnection> AcDuzAsync(
        string baglantiDizesi,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Tenant üzerinden okuma oturumu. Dispose bağlantıyı kapatır.
    /// Yeni ERP repository'leri için tercih edilen giriş.
    /// </summary>
    Task<IFirmaDbOturum> OturumAcTenantAsync(CancellationToken iptalToken = default);

    /// <summary>Firma kullanıcı oturumu üzerinden okuma oturumu.</summary>
    Task<IFirmaDbOturum> OturumAcAsync(
        ClaimsPrincipal kullanici,
        CancellationToken iptalToken = default);
}

/// <summary>
/// Kısa ömürlü Firma DB oturumu (okuma / tek komut).
/// Transaction için IFirmaDbTransactionServisi kullanın.
/// </summary>
public interface IFirmaDbOturum : IAsyncDisposable
{
    NpgsqlConnection Baglanti { get; }

    Task<IReadOnlyList<T>> SorgulaAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default);

    Task<T?> TekVeyaVarsayilanAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default);

    Task<T> SkalerAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default);

    Task<int> YurutAsync(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default);
}
