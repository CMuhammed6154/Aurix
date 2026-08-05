using System.Data;
using System.Security.Claims;
using Aurix.Api.Services;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Aurix.Api.FirmaDatabase.Transaction;

public interface IFirmaDbTransactionServisi
{
    /// <summary>
    /// Şifreli bağlantı ile transaction başlatır, işi çalıştırır, Commit veya Rollback yapar.
    /// Varsayılan isolation: ReadCommitted (PostgreSQL default). Bağlantı scope sonunda kapanır.
    /// </summary>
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

    /// <summary>JWT firma oturumu üzerinden aynı standardı uygular.</summary>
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

    /// <summary>
    /// Açık bağlantı üzerinde transaction.
    /// Bağlantıyı kapatmaz; yalnızca transaction Commit/Rollback + Dispose eder.
    /// </summary>
    Task<T> CalistirBaglantiAsync<T>(
        NpgsqlConnection baglanti,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Firma DB transaction standardı.
/// Hata → Rollback + log → exception fırlat → GlobalExceptionHandler → HataLog + ApiYanit.
/// </summary>
public sealed class FirmaDbTransactionServisi : IFirmaDbTransactionServisi
{
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly ILogger<FirmaDbTransactionServisi> _logger;

    public FirmaDbTransactionServisi(
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        ILogger<FirmaDbTransactionServisi> logger)
    {
        _baglantiServisi = baglantiServisi;
        _oturumBaglanti = oturumBaglanti;
        _logger = logger;
    }

    public Task<T> CalistirAsync<T>(
        string sifreliBaglantiBilgisi,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        FirmaDbTransactionYurutucu.CalistirAsync(
            async ct =>
            {
                var baglanti = await _baglantiServisi.AcAsync(sifreliBaglantiBilgisi);
                return await FirmaDbIslemKapsami.BaslatAsync(
                    baglanti, isolationLevel, baglantiyiKapat: true, ct);
            },
            async (kapsam, ct) => await islem((IFirmaDbIslemKapsami)kapsam, ct),
            islemAdi,
            _logger,
            cancellationToken);

    public Task CalistirAsync(
        string sifreliBaglantiBilgisi,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        CalistirAsync<object?>(
            sifreliBaglantiBilgisi,
            islemAdi,
            async (k, ct) =>
            {
                await islem(k, ct);
                return null;
            },
            isolationLevel,
            cancellationToken);

    public Task<T> CalistirOturumAsync<T>(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        FirmaDbTransactionYurutucu.CalistirAsync(
            async ct =>
            {
                var baglanti = await _oturumBaglanti.AcAsync(kullanici);
                return await FirmaDbIslemKapsami.BaslatAsync(
                    baglanti, isolationLevel, baglantiyiKapat: true, ct);
            },
            async (kapsam, ct) => await islem((IFirmaDbIslemKapsami)kapsam, ct),
            islemAdi,
            _logger,
            cancellationToken);

    public Task CalistirOturumAsync(
        ClaimsPrincipal kullanici,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        CalistirOturumAsync<object?>(
            kullanici,
            islemAdi,
            async (k, ct) =>
            {
                await islem(k, ct);
                return null;
            },
            isolationLevel,
            cancellationToken);

    public Task<T> CalistirBaglantiAsync<T>(
        NpgsqlConnection baglanti,
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        FirmaDbTransactionYurutucu.CalistirAsync(
            async ct => await FirmaDbIslemKapsami.BaslatAsync(
                baglanti, isolationLevel, baglantiyiKapat: false, ct),
            async (kapsam, ct) => await islem((IFirmaDbIslemKapsami)kapsam, ct),
            islemAdi,
            _logger,
            cancellationToken);
}
