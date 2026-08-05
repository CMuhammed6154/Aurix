using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Data.Ornekler;
using Aurix.Infrastructure.Tenant;
using Aurix.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Aurix.Api.Tests;

public class FirmaDbVeriErisimAltyapisiTests
{
    [Fact]
    public void FirmaDbBaglantiFabrikasi_DiKaydi_Cozumlenir()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ITenantContextAccessor, TenantContextAccessor>();
        services.AddSingleton<IFirmaOturumBaglantiServisi>(new SahteOturumBaglanti());
        services.AddSingleton<IFirmaDatabaseBaglantiServisi>(new SahteSifreliBaglanti());
        services.AddScoped<IFirmaDbBaglantiFabrikasi, FirmaDbBaglantiFabrikasi>();

        using var sp = services.BuildServiceProvider();
        Assert.NotNull(sp.GetRequiredService<IFirmaDbBaglantiFabrikasi>());
    }

    [Fact]
    public void OrnekCariRepository_TabanBagimliliklari_Doludur()
    {
        var fabrika = new FirmaDbBaglantiFabrikasi(
            new TenantContextAccessor(),
            new SahteOturumBaglanti(),
            new SahteSifreliBaglanti());
        var tx = new FirmaDbTransactionServisi(
            new SahteSifreliBaglanti(),
            new SahteOturumBaglanti(),
            fabrika,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<FirmaDbTransactionServisi>.Instance);

        var repo = new OrnekCariRepository(fabrika, tx);
        Assert.Same(fabrika, repo.BaglantiFabrikasi);
        Assert.Same(tx, repo.TransactionServisi);
    }

    [Fact]
    public async Task FirmaDbOturum_Disposed_Sonrasi_Hata()
    {
        await using var baglanti = new NpgsqlConnection();
        var oturum = new FirmaDbOturum(baglanti, baglantiyiKapat: false);
        await oturum.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => oturum.YurutAsync("SELECT 1"));
    }

    private sealed class SahteOturumBaglanti : IFirmaOturumBaglantiServisi
    {
        public Task<NpgsqlConnection> AcAsync(System.Security.Claims.ClaimsPrincipal kullanici) =>
            throw new NotSupportedException();

        public Task<int> FirmaIdAlAsync(System.Security.Claims.ClaimsPrincipal kullanici) =>
            Task.FromResult(1);
    }

    private sealed class SahteSifreliBaglanti : IFirmaDatabaseBaglantiServisi
    {
        public Task<NpgsqlConnection> AcAsync(string sifreliBaglantiBilgisi) =>
            throw new NotSupportedException();
    }
}
