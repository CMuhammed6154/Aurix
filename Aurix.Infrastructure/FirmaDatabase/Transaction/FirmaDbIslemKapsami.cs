using System.Data;
using System.Data.Common;
using Aurix.Application.Interfaces;
using Npgsql;

namespace Aurix.Infrastructure.FirmaDatabase.Transaction;

/// <summary>Npgsql bağlantısı üzerinde açık transaction kapsamı.</summary>
public sealed class FirmaDbIslemKapsami : IFirmaDbIslemKapsami
{
    private readonly bool _baglantiyiKapat;
    private readonly NpgsqlConnection _npgsqlBaglanti;
    private readonly NpgsqlTransaction _npgsqlTransaction;
    private bool _disposed;

    public DbConnection Baglanti => _npgsqlBaglanti;
    public DbTransaction Transaction => _npgsqlTransaction;
    public IsolationLevel IsolationLevel { get; }
    public bool CommitEdildiMi { get; private set; }
    public bool RollbackEdildiMi { get; private set; }
    public bool TamamlandiMi => CommitEdildiMi || RollbackEdildiMi;

    private FirmaDbIslemKapsami(
        NpgsqlConnection baglanti,
        NpgsqlTransaction transaction,
        IsolationLevel isolationLevel,
        bool baglantiyiKapat)
    {
        _npgsqlBaglanti = baglanti;
        _npgsqlTransaction = transaction;
        IsolationLevel = isolationLevel;
        _baglantiyiKapat = baglantiyiKapat;
    }

    public static async Task<FirmaDbIslemKapsami> BaslatAsync(
        DbConnection baglanti,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        bool baglantiyiKapat = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(baglanti);
        var npgsql = baglanti as NpgsqlConnection
            ?? throw new InvalidOperationException("Firma DB yalnızca PostgreSQL bağlantısı destekler.");

        if (npgsql.State != ConnectionState.Open)
        {
            await npgsql.OpenAsync(cancellationToken);
        }

        var tx = await npgsql.BeginTransactionAsync(isolationLevel, cancellationToken);
        return new FirmaDbIslemKapsami(npgsql, tx, isolationLevel, baglantiyiKapat);
    }

    public DbCommand KomutOlustur(string sql)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (TamamlandiMi)
        {
            throw new InvalidOperationException("Transaction tamamlandı; yeni komut açılamaz.");
        }

        return new NpgsqlCommand(sql, _npgsqlBaglanti, _npgsqlTransaction);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (TamamlandiMi)
        {
            throw new InvalidOperationException("Transaction zaten tamamlandı.");
        }

        await _npgsqlTransaction.CommitAsync(cancellationToken);
        CommitEdildiMi = true;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (CommitEdildiMi)
        {
            throw new InvalidOperationException("Commit edilmiş transaction geri alınamaz.");
        }

        if (RollbackEdildiMi)
        {
            return;
        }

        await _npgsqlTransaction.RollbackAsync(cancellationToken);
        RollbackEdildiMi = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (!TamamlandiMi)
        {
            try
            {
                await _npgsqlTransaction.RollbackAsync();
                RollbackEdildiMi = true;
            }
            catch
            {
                // Bağlantı kopmuş olabilir; yut.
            }
        }

        await _npgsqlTransaction.DisposeAsync();
        if (_baglantiyiKapat)
        {
            await _npgsqlBaglanti.DisposeAsync();
        }
    }
}
