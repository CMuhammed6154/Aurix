using System.Data;
using Npgsql;

namespace Aurix.Api.FirmaDatabase.Transaction;

/// <summary>Transaction yaşam döngüsü (Begin sonrası Commit / Rollback).</summary>
public interface IFirmaDbTransactionKapsami : IAsyncDisposable
{
    IsolationLevel IsolationLevel { get; }
    bool CommitEdildiMi { get; }
    bool RollbackEdildiMi { get; }
    bool TamamlandiMi => CommitEdildiMi || RollbackEdildiMi;

    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}

/// <summary>Firma DB üzerinde SQL çalıştırmak için açık bağlantı + transaction.</summary>
public interface IFirmaDbIslemKapsami : IFirmaDbTransactionKapsami
{
    NpgsqlConnection Baglanti { get; }
    NpgsqlTransaction Transaction { get; }

    /// <summary>Bağlantı ve transaction'a bağlı komut üretir.</summary>
    NpgsqlCommand KomutOlustur(string sql);
}

/// <summary>
/// V1 kritik işlem adları (Cari/Stok/Alış/Satış/Kasa).
/// ERP iş kuralları burada değil; yalnızca isimlendirme standardı.
/// </summary>
public static class FirmaDbKritikIslemler
{
    public const string CariHareket = "CariHareket";
    public const string StokHareket = "StokHareket";
    public const string Alis = "Alis";
    public const string Satis = "Satis";
    public const string Kasa = "Kasa";
}
