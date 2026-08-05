using System.Data;
using Npgsql;

namespace Aurix.Infrastructure.FirmaDatabase.Transaction;

/// <summary>Npgsql bağlantısı üzerinde açık transaction kapsamı.</summary>
public sealed class FirmaDbIslemKapsami : IFirmaDbIslemKapsami
{
    private readonly bool _baglantiyiKapat;
    private bool _disposed;

    public NpgsqlConnection Baglanti { get; }
    public NpgsqlTransaction Transaction { get; }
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
        Baglanti = baglanti;
        Transaction = transaction;
        IsolationLevel = isolationLevel;
        _baglantiyiKapat = baglantiyiKapat;
    }

    public static async Task<FirmaDbIslemKapsami> BaslatAsync(
        NpgsqlConnection baglanti,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        bool baglantiyiKapat = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(baglanti);
        if (baglanti.State != ConnectionState.Open)
        {
            await baglanti.OpenAsync(cancellationToken);
        }

        var tx = await baglanti.BeginTransactionAsync(isolationLevel, cancellationToken);
        return new FirmaDbIslemKapsami(baglanti, tx, isolationLevel, baglantiyiKapat);
    }

    public NpgsqlCommand KomutOlustur(string sql)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (TamamlandiMi)
        {
            throw new InvalidOperationException("Transaction tamamlandı; yeni komut açılamaz.");
        }

        return new NpgsqlCommand(sql, Baglanti, Transaction);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (TamamlandiMi)
        {
            throw new InvalidOperationException("Transaction zaten tamamlandı.");
        }

        await Transaction.CommitAsync(cancellationToken);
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

        await Transaction.RollbackAsync(cancellationToken);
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
                await Transaction.RollbackAsync();
                RollbackEdildiMi = true;
            }
            catch
            {
                // Bağlantı kopmuş olabilir; yut.
            }
        }

        await Transaction.DisposeAsync();
        if (_baglantiyiKapat)
        {
            await Baglanti.DisposeAsync();
        }
    }
}
