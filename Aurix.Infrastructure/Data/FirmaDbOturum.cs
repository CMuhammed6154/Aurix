using System.Data;
using System.Data.Common;
using Aurix.Application.Interfaces;
using Dapper;
using Npgsql;

namespace Aurix.Infrastructure.Data;

/// <summary>Dapper tabanlı kısa ömürlü Firma DB oturumu.</summary>
public sealed class FirmaDbOturum : IFirmaDbOturum
{
    private readonly bool _baglantiyiKapat;
    private bool _disposed;

    public DbConnection Baglanti { get; }

    public FirmaDbOturum(NpgsqlConnection baglanti, bool baglantiyiKapat = true)
    {
        Baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
        _baglantiyiKapat = baglantiyiKapat;
    }

    public async Task<IReadOnlyList<T>> SorgulaAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await BaglantiHazirMiAsync(iptalToken);
        var sonuc = await Baglanti.QueryAsync<T>(new CommandDefinition(
            sql,
            parametre,
            cancellationToken: iptalToken));
        return sonuc.AsList();
    }

    public async Task<T?> TekVeyaVarsayilanAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await BaglantiHazirMiAsync(iptalToken);
        return await Baglanti.QuerySingleOrDefaultAsync<T>(new CommandDefinition(
            sql,
            parametre,
            cancellationToken: iptalToken));
    }

    public async Task<T> SkalerAsync<T>(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await BaglantiHazirMiAsync(iptalToken);
        var sonuc = await Baglanti.ExecuteScalarAsync<T>(new CommandDefinition(
            sql,
            parametre,
            cancellationToken: iptalToken));
        return sonuc!;
    }

    public async Task<int> YurutAsync(
        string sql,
        object? parametre = null,
        CancellationToken iptalToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await BaglantiHazirMiAsync(iptalToken);
        return await Baglanti.ExecuteAsync(new CommandDefinition(
            sql,
            parametre,
            cancellationToken: iptalToken));
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_baglantiyiKapat)
        {
            await Baglanti.DisposeAsync();
        }
    }

    private async Task BaglantiHazirMiAsync(CancellationToken iptalToken)
    {
        if (Baglanti.State != ConnectionState.Open)
        {
            await Baglanti.OpenAsync(iptalToken);
        }
    }
}
