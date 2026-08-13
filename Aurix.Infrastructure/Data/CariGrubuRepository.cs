using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class CariGrubuRepository : FirmaDbRepositoryTemeli, ICariGrubuRepository
{
    public CariGrubuRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<IReadOnlyList<CariGrubu>> ListeleAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<CariGrubu>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "CariGrubu"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    public async Task<CariGrubu?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0)
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<CariGrubu>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "CariGrubu"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<bool> KodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var k = (kod ?? string.Empty).Trim();
        if (k.Length == 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "CariGrubu"
            WHERE "FirmaId" = @firmaId
              AND LOWER(TRIM("Kod")) = LOWER(@kod)
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, kod = k, haricId },
            iptalToken);
        return adet > 0;
    }

    public async Task<bool> AdVarMiAsync(
        int firmaId,
        string ad,
        int? haricId = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var a = (ad ?? string.Empty).Trim();
        if (a.Length == 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "CariGrubu"
            WHERE "FirmaId" = @firmaId
              AND LOWER(TRIM("Ad")) = LOWER(@ad)
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, ad = a, haricId },
            iptalToken);
        return adet > 0;
    }

    public Task<int> EkleAsync(CariGrubu kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        return CalistirIslemAsync(
            "CariGrubuEkle",
            async (kapsam, ct) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariGrubu" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                    VALUES (@FirmaId, @Kod, @Ad, @AktifMi, @OlusturmaTarihi)
                    RETURNING "Id"
                    """,
                    kayit,
                    ct);
                kayit.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(CariGrubu kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        return CalistirIslemAsync(
            "CariGrubuGuncelle",
            async (kapsam, ct) =>
            {
                var n = await kapsam.YurutAsync(
                    """
                    UPDATE "CariGrubu"
                    SET "Kod" = @Kod, "Ad" = @Ad, "AktifMi" = @AktifMi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    kayit,
                    ct);
                return n > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> KullanimVarMiAsync(
        int firmaId,
        int cariGrubuId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (cariGrubuId <= 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Cari"
            WHERE "FirmaId" = @firmaId AND "CariGrubuId" = @cariGrubuId
            """,
            new { firmaId, cariGrubuId },
            iptalToken);
        return adet > 0;
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firmaId), "FirmaId geçersiz.");
        }
    }
}
