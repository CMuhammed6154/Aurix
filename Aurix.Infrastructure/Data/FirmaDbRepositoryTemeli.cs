using System.Data;
using System.Security.Claims;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Dapper;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB repository tabanı.
/// Yeni ERP modülleri (Cari, Stok, Alış, Satış, Kasa) ve yönetim repository'leri bu sınıftan türer.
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

    /// <summary>Firma kullanıcı oturumu + transaction (TenantContext zorunlu).</summary>
    protected Task<T> CalistirOturumIslemiAsync<T>(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken iptalToken = default) =>
        TransactionServisi.CalistirOturumAsync(kullanici, islemAdi, islem, isolationLevel, iptalToken);

    /// <summary>FirmaId pozitif olmalı; tüm repository metotlarında tekrarlanan temel doğrulama.</summary>
    protected static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firmaId));
        }
    }

    /// <summary>
    /// Sayfalama limit/offset normalize eder. Her repository kendi varsayılan/maksimum sayfa
    /// boyutunu geçebilir (geçilmezse mevcut ERP repository'lerinin çoğunluğunda kullanılan
    /// 50/200 değerleri uygulanır) — bu, hiçbir repository'nin mevcut sayfalama davranışını
    /// değiştirmeden ortak clamp mantığını merkezileştirir.
    /// </summary>
    protected static (int Limit, int Offset) LimitOffsetNormalize(
        int limit, int offset, int varsayilanLimit = 50, int maksimumLimit = 200)
    {
        var lim = limit <= 0 ? varsayilanLimit : Math.Min(limit, maksimumLimit);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    /// <summary>Arama metnini LIKE deseni için normalize eder (boş/whitespace ise null döner).</summary>
    protected static string? NormalizeArama(string? arama)
    {
        if (string.IsNullOrWhiteSpace(arama))
        {
            return null;
        }

        return $"%{arama.Trim()}%";
    }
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
