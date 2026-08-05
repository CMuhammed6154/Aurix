using System.Data;
using Microsoft.Extensions.Logging;

namespace Aurix.Infrastructure.FirmaDatabase.Transaction;

/// <summary>
/// Commit / Rollback kararını yönetir (DB bağımsız — birim test edilebilir).
/// Hata: Rollback → log → exception yeniden fırlat (GlobalExceptionHandler → ApiYanit).
/// </summary>
public static class FirmaDbTransactionYurutucu
{
    public static async Task<T> CalistirAsync<T>(
        Func<CancellationToken, Task<IFirmaDbTransactionKapsami>> kapsamAc,
        Func<IFirmaDbTransactionKapsami, CancellationToken, Task<T>> islem,
        string islemAdi,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(kapsamAc);
        ArgumentNullException.ThrowIfNull(islem);

        await using var kapsam = await kapsamAc(cancellationToken);
        try
        {
            var sonuc = await islem(kapsam, cancellationToken);
            await kapsam.CommitAsync(cancellationToken);
            logger?.LogDebug(
                "Firma DB transaction commit. Islem={Islem} Isolation={Isolation}",
                islemAdi,
                kapsam.IsolationLevel);
            return sonuc;
        }
        catch (Exception ex)
        {
            await GuvenliRollbackAsync(kapsam, islemAdi, logger, ex, cancellationToken);
            throw;
        }
    }

    public static Task CalistirAsync(
        Func<CancellationToken, Task<IFirmaDbTransactionKapsami>> kapsamAc,
        Func<IFirmaDbTransactionKapsami, CancellationToken, Task> islem,
        string islemAdi,
        ILogger? logger = null,
        CancellationToken cancellationToken = default) =>
        CalistirAsync<object?>(
            kapsamAc,
            async (k, ct) =>
            {
                await islem(k, ct);
                return null;
            },
            islemAdi,
            logger,
            cancellationToken);

    private static async Task GuvenliRollbackAsync(
        IFirmaDbTransactionKapsami kapsam,
        string islemAdi,
        ILogger? logger,
        Exception orijinal,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!kapsam.TamamlandiMi)
            {
                await kapsam.RollbackAsync(cancellationToken);
            }

            logger?.LogError(
                orijinal,
                "Firma DB transaction rollback. Islem={Islem} Isolation={Isolation}",
                islemAdi,
                kapsam.IsolationLevel);
        }
        catch (Exception rollbackEx)
        {
            logger?.LogError(
                rollbackEx,
                "Firma DB rollback başarısız. Islem={Islem} Orijinal={Orijinal}",
                islemAdi,
                orijinal.Message);
        }
    }
}
