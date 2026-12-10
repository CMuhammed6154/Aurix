using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class UyariRepository : FirmaDbRepositoryTemeli, IUyariRepository
{
    public UyariRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    public async Task<int> TukenenStokSayisiAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return 0;
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Stok" s
            JOIN "Urun" u ON u."Id" = s."UrunId" AND u."AktifMi" = TRUE
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@subeler)
              AND s."AktifMi" = TRUE AND s."Miktar" <= 0
            """,
            new { firmaId, subeler = subeIdleri.ToArray() }, ct);
    }

    public async Task<int> KritikStokSayisiAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return 0;
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Stok" s
            JOIN "Urun" u ON u."Id" = s."UrunId" AND u."AktifMi" = TRUE
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@subeler)
              AND s."AktifMi" = TRUE
              AND u."KritikStokMiktari" IS NOT NULL
              AND s."Miktar" > 0 AND s."Miktar" <= u."KritikStokMiktari"
            """,
            new { firmaId, subeler = subeIdleri.ToArray() }, ct);
    }

    public async Task<(int Geciken, int Yaklasan)> CekVadeOzetiAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (0, 0);
        await using var oturum = await OturumAcAsync(ct);
        var geciken = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "CekSenet"
            WHERE "FirmaId" = @firmaId AND "SubeId" = ANY(@subeler)
              AND "Durum" = 'Beklemede' AND "VadeTarihi" < CURRENT_DATE
            """,
            new { firmaId, subeler = subeIdleri.ToArray() }, ct);
        var yaklasan = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "CekSenet"
            WHERE "FirmaId" = @firmaId AND "SubeId" = ANY(@subeler)
              AND "Durum" = 'Beklemede'
              AND "VadeTarihi" BETWEEN CURRENT_DATE AND CURRENT_DATE + 7
            """,
            new { firmaId, subeler = subeIdleri.ToArray() }, ct);
        return (geciken, yaklasan);
    }
}
