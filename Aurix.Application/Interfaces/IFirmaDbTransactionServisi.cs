using System.Data;
using System.Data.Common;
using System.Security.Claims;

namespace Aurix.Application.Interfaces;

public interface IFirmaDbTransactionServisi
{
    Task<T> CalistirAsync<T>(
        string sifreliBaglantiBilgisi,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task CalistirAsync(
        string sifreliBaglantiBilgisi,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task<T> CalistirOturumAsync<T>(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task CalistirOturumAsync(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task<T> CalistirBaglantiAsync<T>(
        DbConnection baglanti,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task<T> CalistirTenantAsync<T>(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task CalistirTenantAsync(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);
}
