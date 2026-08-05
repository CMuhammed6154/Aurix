using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Infrastructure.Data;

namespace Aurix.Infrastructure.Data.Ornekler;

/// <summary>
/// ERP repository kullanım örneği (Cari tablosu yok — şablon).
/// Gerçek Cari/Stok modülü eklendiğinde bu deseni kopyalayın; bu sınıf DI'ya kayıtlı değildir.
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

/// <summary>Şablon implementasyon — SQL tablo adları V1 Cari ile değiştirilecek.</summary>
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
        // Gerçek modül: SELECT ... FROM "Cari"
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
                // Gerçek modül: INSERT INTO "CariHareket" ...
                _ = satir;
                return await kapsam.YurutAsync(
                    """SELECT 1 WHERE FALSE""",
                    iptalToken: ct);
            },
            iptalToken: iptalToken);
}
