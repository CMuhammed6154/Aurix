using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Infrastructure.Data;

namespace Aurix.Infrastructure.Data.Ornekler;

/// <summary>
/// Eski şablon. Gerçek implementasyon: <see cref="CariRepository"/> / <see cref="ICariRepository"/>.
/// DI'ya kayıtlı değildir.
/// </summary>
public interface IOrnekCariRepository : IFirmaDbRepository<OrnekCariSatir>
{
    Task<IReadOnlyList<OrnekCariSatir>> ListeleAsync(CancellationToken iptalToken = default);
    Task<int> HareketEkleAsync(OrnekCariSatir satir, CancellationToken iptalToken = default);
}

public sealed class OrnekCariSatir
{
    public int Id { get; init; }
    public string Unvan { get; init; } = string.Empty;
    public decimal Tutar { get; init; }
}

/// <summary>Şablon — kullanılmayın; CariRepository tercih edin.</summary>
public sealed class OrnekCariRepository : FirmaDbRepositoryTemeli, IOrnekCariRepository
{
    public OrnekCariRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<IReadOnlyList<OrnekCariSatir>> ListeleAsync(
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<OrnekCariSatir>(
            """SELECT 0 AS "Id", '' AS "Unvan", 0::numeric AS "Tutar" WHERE FALSE""",
            iptalToken: iptalToken);
    }

    public Task<int> HareketEkleAsync(
        OrnekCariSatir satir,
        CancellationToken iptalToken = default) =>
        CalistirIslemAsync(
            FirmaDbKritikIslemler.CariHareket,
            async (kapsam, ct) =>
            {
                _ = satir;
                return await kapsam.YurutAsync(
                    """SELECT 1 WHERE FALSE""",
                    iptalToken: ct);
            },
            iptalToken: iptalToken);
}
