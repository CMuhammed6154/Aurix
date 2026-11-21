using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB FiyatListesi / FiyatListesiUrun Dapper repository (C7).</summary>
public sealed class FiyatListesiRepository : FirmaDbRepositoryTemeli, IFiyatListesiRepository
{
    public FiyatListesiRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<IReadOnlyList<FiyatListesi>> ListeleAsync(
        int firmaId, bool? aktifMi = null, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var liste = await oturum.SorgulaAsync<FiyatListesi>(
            """
            SELECT "Id", "FirmaId", "Ad", "Aciklama", "ParaBirimi", "BaslangicTarihi", "BitisTarihi",
                   "AktifMi", "VarsayilanMi", "FiyatlandirmaYontemi", "FiyatlandirmaDegeri", "OlusturmaTarihi"
            FROM "FiyatListesi"
            WHERE "FirmaId" = @firmaId AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad"
            """,
            new { firmaId, aktifMi },
            ct);
        return liste.ToList();
    }

    public async Task<FiyatListesi?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<FiyatListesi>(
            """
            SELECT "Id", "FirmaId", "Ad", "Aciklama", "ParaBirimi", "BaslangicTarihi", "BitisTarihi",
                   "AktifMi", "VarsayilanMi", "FiyatlandirmaYontemi", "FiyatlandirmaDegeri", "OlusturmaTarihi"
            FROM "FiyatListesi"
            WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id },
            ct);
    }

    public async Task<FiyatListesi?> VarsayilanGetirAsync(int firmaId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<FiyatListesi>(
            """
            SELECT "Id", "FirmaId", "Ad", "Aciklama", "ParaBirimi", "BaslangicTarihi", "BitisTarihi",
                   "AktifMi", "VarsayilanMi", "FiyatlandirmaYontemi", "FiyatlandirmaDegeri", "OlusturmaTarihi"
            FROM "FiyatListesi"
            WHERE "FirmaId" = @firmaId AND "VarsayilanMi" = TRUE
            LIMIT 1
            """,
            new { firmaId },
            ct);
    }

    public async Task<int?> SubeFiyatListesiIdGetirAsync(int firmaId, int subeId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeId <= 0) return null;
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<int?>(
            """SELECT "VarsayilanFiyatListesiId" FROM "Subeler" WHERE "Id" = @subeId""",
            new { subeId },
            ct);
    }

    public async Task<bool> AdVarMiAsync(
        int firmaId, string ad, int? haricId = null, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "FiyatListesi"
                WHERE "FirmaId" = @firmaId AND LOWER("Ad") = LOWER(@ad)
                  AND (@haricId IS NULL OR "Id" <> @haricId)
            )
            """,
            new { firmaId, ad, haricId },
            ct);
    }

    public async Task<int> OlusturAsync(FiyatListesi fiyatListesi, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(fiyatListesi);
        FirmaIdDogrula(fiyatListesi.FirmaId);

        return await CalistirIslemAsync(
            "FiyatListesiOlustur",
            async (kapsam, c) =>
            {
                if (fiyatListesi.VarsayilanMi)
                {
                    await VarsayilaniTemizleAsync(kapsam, fiyatListesi.FirmaId, haricId: null, c);
                }

                return await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "FiyatListesi"
                    ("FirmaId", "Ad", "Aciklama", "ParaBirimi", "BaslangicTarihi", "BitisTarihi",
                     "AktifMi", "VarsayilanMi", "FiyatlandirmaYontemi", "FiyatlandirmaDegeri", "OlusturmaTarihi")
                    VALUES
                    (@FirmaId, @Ad, @Aciklama, @ParaBirimi, @BaslangicTarihi, @BitisTarihi,
                     @AktifMi, @VarsayilanMi, @FiyatlandirmaYontemi, @FiyatlandirmaDegeri, @OlusturmaTarihi)
                    RETURNING "Id"
                    """,
                    fiyatListesi,
                    c);
            },
            iptalToken: ct);
    }

    public async Task<bool> GuncelleAsync(FiyatListesi fiyatListesi, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(fiyatListesi);
        FirmaIdDogrula(fiyatListesi.FirmaId);

        return await CalistirIslemAsync(
            "FiyatListesiGuncelle",
            async (kapsam, c) =>
            {
                if (fiyatListesi.VarsayilanMi)
                {
                    await VarsayilaniTemizleAsync(kapsam, fiyatListesi.FirmaId, haricId: fiyatListesi.Id, c);
                }

                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "FiyatListesi"
                    SET "Ad" = @Ad, "Aciklama" = @Aciklama, "ParaBirimi" = @ParaBirimi,
                        "BaslangicTarihi" = @BaslangicTarihi, "BitisTarihi" = @BitisTarihi,
                        "AktifMi" = @AktifMi, "VarsayilanMi" = @VarsayilanMi,
                        "FiyatlandirmaYontemi" = @FiyatlandirmaYontemi, "FiyatlandirmaDegeri" = @FiyatlandirmaDegeri
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    fiyatListesi,
                    c);
                return etkilenen > 0;
            },
            iptalToken: ct);
    }

    private static Task VarsayilaniTemizleAsync(
        IFirmaDbIslemKapsami kapsam, int firmaId, int? haricId, CancellationToken ct) =>
        kapsam.YurutAsync(
            """
            UPDATE "FiyatListesi" SET "VarsayilanMi" = FALSE
            WHERE "FirmaId" = @firmaId AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, haricId },
            ct);

    // —— Fiyat listesi ürün özel fiyatı ——

    public async Task<IReadOnlyList<FiyatListesiUrun>> UrunleriGetirAsync(
        int firmaId, int fiyatListesiId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var liste = await oturum.SorgulaAsync<FiyatListesiUrun>(
            """
            SELECT "Id", "FirmaId", "FiyatListesiId", "UrunId", "SabitSatisFiyati", "KarOrani", "KarTutari",
                   "IscilikTutari", "BaslangicTarihi", "BitisTarihi", "AktifMi", "OlusturmaTarihi"
            FROM "FiyatListesiUrun"
            WHERE "FirmaId" = @firmaId AND "FiyatListesiId" = @fiyatListesiId
            ORDER BY "Id"
            """,
            new { firmaId, fiyatListesiId },
            ct);
        return liste.ToList();
    }

    public async Task<FiyatListesiUrun?> UrunOzelGetirAsync(
        int firmaId, int fiyatListesiId, int urunId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<FiyatListesiUrun>(
            """
            SELECT "Id", "FirmaId", "FiyatListesiId", "UrunId", "SabitSatisFiyati", "KarOrani", "KarTutari",
                   "IscilikTutari", "BaslangicTarihi", "BitisTarihi", "AktifMi", "OlusturmaTarihi"
            FROM "FiyatListesiUrun"
            WHERE "FirmaId" = @firmaId AND "FiyatListesiId" = @fiyatListesiId AND "UrunId" = @urunId
            """,
            new { firmaId, fiyatListesiId, urunId },
            ct);
    }

    public async Task<FiyatListesiUrun?> GetirUrunKaydiAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<FiyatListesiUrun>(
            """
            SELECT "Id", "FirmaId", "FiyatListesiId", "UrunId", "SabitSatisFiyati", "KarOrani", "KarTutari",
                   "IscilikTutari", "BaslangicTarihi", "BitisTarihi", "AktifMi", "OlusturmaTarihi"
            FROM "FiyatListesiUrun"
            WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id },
            ct);
    }

    public async Task<bool> UrunKaydiVarMiAsync(
        int firmaId, int fiyatListesiId, int urunId, int? haricId = null, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "FiyatListesiUrun"
                WHERE "FirmaId" = @firmaId AND "FiyatListesiId" = @fiyatListesiId AND "UrunId" = @urunId
                  AND (@haricId IS NULL OR "Id" <> @haricId)
            )
            """,
            new { firmaId, fiyatListesiId, urunId, haricId },
            ct);
    }

    public async Task<int> UrunOlusturAsync(FiyatListesiUrun kayit, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);

        return await CalistirIslemAsync(
            "FiyatListesiUrunOlustur",
            (kapsam, c) => kapsam.SkalerAsync<int>(
                """
                INSERT INTO "FiyatListesiUrun"
                ("FirmaId", "FiyatListesiId", "UrunId", "SabitSatisFiyati", "KarOrani", "KarTutari",
                 "IscilikTutari", "BaslangicTarihi", "BitisTarihi", "AktifMi", "OlusturmaTarihi")
                VALUES
                (@FirmaId, @FiyatListesiId, @UrunId, @SabitSatisFiyati, @KarOrani, @KarTutari,
                 @IscilikTutari, @BaslangicTarihi, @BitisTarihi, @AktifMi, @OlusturmaTarihi)
                RETURNING "Id"
                """,
                kayit,
                c),
            iptalToken: ct);
    }

    public async Task<bool> UrunGuncelleAsync(FiyatListesiUrun kayit, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);

        return await CalistirIslemAsync(
            "FiyatListesiUrunGuncelle",
            async (kapsam, c) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "FiyatListesiUrun"
                    SET "SabitSatisFiyati" = @SabitSatisFiyati, "KarOrani" = @KarOrani, "KarTutari" = @KarTutari,
                        "IscilikTutari" = @IscilikTutari, "BaslangicTarihi" = @BaslangicTarihi,
                        "BitisTarihi" = @BitisTarihi, "AktifMi" = @AktifMi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    kayit,
                    c);
                return etkilenen > 0;
            },
            iptalToken: ct);
    }
}
