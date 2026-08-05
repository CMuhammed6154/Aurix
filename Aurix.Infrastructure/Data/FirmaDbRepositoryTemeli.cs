using System.Data;
using System.Security.Claims;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Dapper;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB repository tabanı.
/// Yeni ERP modülleri (Cari, Stok, Alış, Satış, Kasa) bu sınıftan türer.
/// Mevcut yönetim servisleri bilinçli olarak buraya taşınmadı.
/// </summary>
public abstract class FirmaDbRepositoryTemeli : IFirmaDbRepositoryTemeli
{
    protected FirmaDbRepositoryTemeli(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
    {
        BaglantiFabrikasi = baglantiFabrikasi;
        TransactionServisi = transactionServisi;
    }

    public IFirmaDbBaglantiFabrikasi BaglantiFabrikasi { get; }
    public IFirmaDbTransactionServisi TransactionServisi { get; }

    /// <summary>Tenant okuma oturumu (Dapper).</summary>
    protected Task<IFirmaDbOturum> OturumAcAsync(CancellationToken iptalToken = default) =>
        BaglantiFabrikasi.OturumAcTenantAsync(iptalToken);

    /// <summary>Firma kullanıcı oturumu okuma.</summary>
    protected Task<IFirmaDbOturum> OturumAcAsync(
        ClaimsPrincipal kullanici,
        CancellationToken iptalToken = default) =>
        BaglantiFabrikasi.OturumAcAsync(kullanici, iptalToken);

    /// <summary>Tenant + transaction (çoklu yazma / ERP kritik işlem).</summary>
    protected Task<T> CalistirIslemAsync<T>(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken iptalToken = default) =>
        TransactionServisi.CalistirTenantAsync(islemAdi, islem, isolationLevel, iptalToken);

    protected Task CalistirIslemAsync(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken iptalToken = default) =>
        TransactionServisi.CalistirTenantAsync(islemAdi, islem, isolationLevel, iptalToken);

    /// <summary>JWT oturumu + transaction (geçiş / mevcut pattern).</summary>
    protected Task<T> CalistirOturumIslemiAsync<T>(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken iptalToken = default) =>
        TransactionServisi.CalistirOturumAsync(kullanici, islemAdi, islem, isolationLevel, iptalToken);
}

/// <summary>IFirmaDbIslemKapsami üzerinde Dapper yardımcıları.</summary>
public static class FirmaDbIslemKapsamiDapperUzantilari
{
    public static Task<IEnumerable<T>> SorgulaAsync<T>(
        this IFirmaDbIslemKapsami kapsam,
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default) =>
        kapsam.Baglanti.QueryAsync<T>(new CommandDefinition(
            sql,
            parametre,
            kapsam.Transaction,
            cancellationToken: iptalToken));

    public static async Task<T?> TekVeyaVarsayilanAsync<T>(
        this IFirmaDbIslemKapsami kapsam,
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        return await kapsam.Baglanti.QuerySingleOrDefaultAsync<T>(new CommandDefinition(
            sql,
            parametre,
            kapsam.Transaction,
            cancellationToken: iptalToken));
    }

    public static Task<int> YurutAsync(
        this IFirmaDbIslemKapsami kapsam,
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default) =>
        kapsam.Baglanti.ExecuteAsync(new CommandDefinition(
            sql,
            parametre,
            kapsam.Transaction,
            cancellationToken: iptalToken));

    public static async Task<T> SkalerAsync<T>(
        this IFirmaDbIslemKapsami kapsam,
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        var sonuc = await kapsam.Baglanti.ExecuteScalarAsync<T>(new CommandDefinition(
            sql,
            parametre,
            kapsam.Transaction,
            cancellationToken: iptalToken));
        return sonuc!;
    }
}
