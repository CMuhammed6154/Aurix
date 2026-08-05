using Aurix.Application.Interfaces;
using System.Data;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Application.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aurix.Api.Tests;

/// <summary>DB'siz transaction kapsamı — Commit/Rollback ve çoklu tablo bütünlüğü testleri.</summary>
internal sealed class SahteFirmaDbKapsami : IFirmaDbTransactionKapsami
{
    private readonly List<(string Tablo, string Deger)> _bekleyen = new();
    private readonly Dictionary<string, List<string>> _kalici;

    public IsolationLevel IsolationLevel { get; }
    public bool CommitEdildiMi { get; private set; }
    public bool RollbackEdildiMi { get; private set; }

    public SahteFirmaDbKapsami(
        Dictionary<string, List<string>> kaliciDepo,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        _kalici = kaliciDepo;
        IsolationLevel = isolationLevel;
    }

    public void Yaz(string tablo, string deger)
    {
        if (CommitEdildiMi || RollbackEdildiMi)
        {
            throw new InvalidOperationException("Transaction tamamlandı.");
        }

        _bekleyen.Add((tablo, deger));
    }

    public Task CommitAsync(CancellationToken cancellationToken = default)
    {
        foreach (var (tablo, deger) in _bekleyen)
        {
            if (!_kalici.TryGetValue(tablo, out var liste))
            {
                liste = new List<string>();
                _kalici[tablo] = liste;
            }

            liste.Add(deger);
        }

        _bekleyen.Clear();
        CommitEdildiMi = true;
        return Task.CompletedTask;
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        _bekleyen.Clear();
        RollbackEdildiMi = true;
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        if (!CommitEdildiMi && !RollbackEdildiMi)
        {
            _bekleyen.Clear();
            RollbackEdildiMi = true;
        }

        return ValueTask.CompletedTask;
    }
}

public class FirmaDbTransactionYurutucuTests
{
    [Fact]
    public async Task Basarili_transaction_commit_eder()
    {
        var depo = new Dictionary<string, List<string>>();
        SahteFirmaDbKapsami? kapsamRef = null;

        var sonuc = await FirmaDbTransactionYurutucu.CalistirAsync(
            _ =>
            {
                kapsamRef = new SahteFirmaDbKapsami(depo);
                return Task.FromResult<IFirmaDbTransactionKapsami>(kapsamRef);
            },
            (kapsam, _) =>
            {
                ((SahteFirmaDbKapsami)kapsam).Yaz("CariHareket", "H1");
                return Task.FromResult(42);
            },
            FirmaDbKritikIslemler.CariHareket,
            NullLogger.Instance);

        Assert.Equal(42, sonuc);
        Assert.True(kapsamRef!.CommitEdildiMi);
        Assert.False(kapsamRef.RollbackEdildiMi);
        Assert.Equal(new[] { "H1" }, depo["CariHareket"]);
    }

    [Fact]
    public async Task Hata_sonrasi_rollback_ve_exception_firlatir()
    {
        var depo = new Dictionary<string, List<string>>();
        SahteFirmaDbKapsami? kapsamRef = null;

        var ex = await Assert.ThrowsAsync<AurixBusinessException>(() =>
            FirmaDbTransactionYurutucu.CalistirAsync(
                _ =>
                {
                    kapsamRef = new SahteFirmaDbKapsami(depo);
                    return Task.FromResult<IFirmaDbTransactionKapsami>(kapsamRef);
                },
                (kapsam, _) =>
                {
                    ((SahteFirmaDbKapsami)kapsam).Yaz("StokHareket", "S1");
                    throw new AurixBusinessException("Stok yetersiz.");
                },
                FirmaDbKritikIslemler.StokHareket,
                NullLogger.Instance));

        Assert.Equal("Stok yetersiz.", ex.Message);
        Assert.True(kapsamRef!.RollbackEdildiMi);
        Assert.False(kapsamRef.CommitEdildiMi);
        Assert.False(depo.ContainsKey("StokHareket"));
    }

    [Fact]
    public async Task Coklu_tabloda_hata_butunlugu_korur()
    {
        var depo = new Dictionary<string, List<string>>();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            FirmaDbTransactionYurutucu.CalistirAsync(
                _ => Task.FromResult<IFirmaDbTransactionKapsami>(new SahteFirmaDbKapsami(depo)),
                (kapsam, _) =>
                {
                    var k = (SahteFirmaDbKapsami)kapsam;
                    k.Yaz("Satis", "Fatura-1");
                    k.Yaz("StokHareket", "Cikis-1");
                    k.Yaz("Kasa", "Tahsilat-1");
                    throw new InvalidOperationException("Kasa bağlantı hatası");
                },
                FirmaDbKritikIslemler.Satis,
                NullLogger.Instance));

        Assert.Empty(depo);
        Assert.False(depo.ContainsKey("Satis"));
        Assert.False(depo.ContainsKey("StokHareket"));
        Assert.False(depo.ContainsKey("Kasa"));
    }

    [Fact]
    public async Task Coklu_tabloda_basarili_commit_hepsini_yazar()
    {
        var depo = new Dictionary<string, List<string>>();

        await FirmaDbTransactionYurutucu.CalistirAsync(
            _ => Task.FromResult<IFirmaDbTransactionKapsami>(new SahteFirmaDbKapsami(depo)),
            (kapsam, _) =>
            {
                var k = (SahteFirmaDbKapsami)kapsam;
                k.Yaz("Alis", "AF-1");
                k.Yaz("StokHareket", "Giris-1");
                k.Yaz("CariHareket", "Borc-1");
                return Task.CompletedTask;
            },
            FirmaDbKritikIslemler.Alis,
            NullLogger.Instance);

        Assert.Equal(new[] { "AF-1" }, depo["Alis"]);
        Assert.Equal(new[] { "Giris-1" }, depo["StokHareket"]);
        Assert.Equal(new[] { "Borc-1" }, depo["CariHareket"]);
    }
}
