using System.Data;
using System.Data.Common;

namespace Aurix.Application.Interfaces;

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

/// <summary>
/// Firma DB üzerinde SQL çalıştırmak için açık bağlantı + transaction.
/// Tipler ADO.NET (Db*) — sağlayıcı detayı Infrastructure'dadır.
/// </summary>
public interface IFirmaDbIslemKapsami : IFirmaDbTransactionKapsami
{
    DbConnection Baglanti { get; }
    DbTransaction Transaction { get; }

    /// <summary>Bağlantı ve transaction'a bağlı komut üretir.</summary>
    DbCommand KomutOlustur(string sql);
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
