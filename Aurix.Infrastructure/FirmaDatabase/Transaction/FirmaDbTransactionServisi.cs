using System.Data;
using System.Data.Common;
using System.Security.Claims;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Services;
using Microsoft.Extensions.Logging;

namespace Aurix.Infrastructure.FirmaDatabase.Transaction;

/// <summary>
/// Firma DB transaction standardı.
/// Hata → Rollback + log → exception fırlat → GlobalExceptionHandler → HataLog + ApiYanit.
/// </summary>
public sealed class FirmaDbTransactionServisi : IFirmaDbTransactionServisi
{
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IFirmaDbBaglantiFabrikasi _baglantiFabrikasi;
    private readonly ILogger<FirmaDbTransactionServisi> _logger;

    public FirmaDbTransactionServisi(
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        ILogger<FirmaDbTransactionServisi> logger)
    {
        _baglantiServisi = baglantiServisi;
        _oturumBaglanti = oturumBaglanti;
        _baglantiFabrikasi = baglantiFabrikasi;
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
        DbConnection baglanti,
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

    public Task<T> CalistirTenantAsync<T>(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task<T>> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        FirmaDbTransactionYurutucu.CalistirAsync(
            async ct =>
            {
                var baglanti = await _baglantiFabrikasi.AcTenantAsync(ct);
                return await FirmaDbIslemKapsami.BaslatAsync(
                    baglanti, isolationLevel, baglantiyiKapat: true, ct);
            },
            async (kapsam, ct) => await islem((IFirmaDbIslemKapsami)kapsam, ct),
            islemAdi,
            _logger,
            cancellationToken);

    public Task CalistirTenantAsync(
        string islemAdi,
        Func<IFirmaDbIslemKapsami, CancellationToken, Task> islem,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default) =>
        CalistirTenantAsync<object?>(
            islemAdi,
            async (k, ct) =>
            {
                await islem(k, ct);
                return null;
            },
            isolationLevel,
            cancellationToken);
}
