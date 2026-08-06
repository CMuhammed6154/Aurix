using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB Cari / CariAdres / CariYetkili / CariHareket Dapper repository.
/// Cari: FirmaId | Hareket: FirmaId (+ isteğe bağlı SubeId).
/// </summary>
public sealed class CariRepository : FirmaDbRepositoryTemeli, ICariRepository
{
    private const string IslemCariEkle = "CariEkle";
    private const string IslemCariGuncelle = "CariGuncelle";
    private const string IslemCariSil = "CariSil";
    private const string IslemAdresEkle = "CariAdresEkle";
    private const string IslemAdresGuncelle = "CariAdresGuncelle";
    private const string IslemAdresSil = "CariAdresSil";
    private const string IslemYetkiliEkle = "CariYetkiliEkle";
    private const string IslemYetkiliGuncelle = "CariYetkiliGuncelle";
    private const string IslemYetkiliSil = "CariYetkiliSil";

    public CariRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    // —— Cari kart ——

    public async Task<(IReadOnlyList<Cari> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var tip = string.IsNullOrWhiteSpace(cariTipi) ? null : cariTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE c."FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR c."AktifMi" = @aktifMi)
              AND (@cariTipi IS NULL OR c."CariTipi" = @cariTipi)
              AND (
                    @arama IS NULL
                    OR c."CariKodu" ILIKE @arama
                    OR c."Unvan" ILIKE @arama
                    OR c."VergiNumarasi" ILIKE @arama
                    OR c."Telefon" ILIKE @arama
                  )
            """;

        var parametre = new
        {
            firmaId,
            aktifMi,
            cariTipi = tip,
            arama = aramaMetin,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "Cari" c {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<Cari>(
            """
            SELECT c."Id", c."FirmaId", c."CariKodu", c."Unvan", c."CariTipi",
                   c."VergiDairesi", c."VergiNumarasi", c."Telefon", c."Email", c."Aciklama",
                   c."AktifMi", c."OlusturanKullaniciId", c."OlusturmaTarihi",
                   c."GuncelleyenKullaniciId", c."GuncellemeTarihi"
            FROM "Cari" c
            WHERE c."FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR c."AktifMi" = @aktifMi)
              AND (@cariTipi IS NULL OR c."CariTipi" = @cariTipi)
              AND (
                    @arama IS NULL
                    OR c."CariKodu" ILIKE @arama
                    OR c."Unvan" ILIKE @arama
                    OR c."VergiNumarasi" ILIKE @arama
                    OR c."Telefon" ILIKE @arama
                  )
            ORDER BY c."Unvan", c."Id"
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<Cari?> GetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<Cari>(
            """
            SELECT "Id", "FirmaId", "CariKodu", "Unvan", "CariTipi",
                   "VergiDairesi", "VergiNumarasi", "Telefon", "Email", "Aciklama",
                   "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Cari"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public Task<int> EkleAsync(Cari cari, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cari);
        FirmaIdDogrula(cari.FirmaId);
        if (cari.OlusturanKullaniciId <= 0)
        {
            throw new ArgumentException("OlusturanKullaniciId geçersiz.", nameof(cari));
        }

        return CalistirIslemAsync(
            IslemCariEkle,
            async (kapsam, ct) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Cari"
                    (
                        "FirmaId", "CariKodu", "Unvan", "CariTipi",
                        "VergiDairesi", "VergiNumarasi", "Telefon", "Email", "Aciklama",
                        "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @CariKodu, @Unvan, @CariTipi,
                        @VergiDairesi, @VergiNumarasi, @Telefon, @Email, @Aciklama,
                        @AktifMi, @OlusturanKullaniciId, COALESCE(@OlusturmaTarihi, NOW())
                    )
                    RETURNING "Id"
                    """,
                    new
                    {
                        cari.FirmaId,
                        cari.CariKodu,
                        cari.Unvan,
                        cari.CariTipi,
                        cari.VergiDairesi,
                        cari.VergiNumarasi,
                        cari.Telefon,
                        cari.Email,
                        cari.Aciklama,
                        cari.AktifMi,
                        cari.OlusturanKullaniciId,
                        cari.OlusturmaTarihi
                    },
                    ct);

                cari.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Cari cari, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cari);
        FirmaIdDogrula(cari.FirmaId);
        if (cari.Id <= 0)
        {
            throw new ArgumentException("Cari Id geçersiz.", nameof(cari));
        }

        return CalistirIslemAsync(
            IslemCariGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Cari"
                    SET "CariKodu" = @CariKodu,
                        "Unvan" = @Unvan,
                        "CariTipi" = @CariTipi,
                        "VergiDairesi" = @VergiDairesi,
                        "VergiNumarasi" = @VergiNumarasi,
                        "Telefon" = @Telefon,
                        "Email" = @Email,
                        "Aciklama" = @Aciklama,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = COALESCE(@GuncellemeTarihi, NOW())
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    new
                    {
                        cari.Id,
                        cari.FirmaId,
                        cari.CariKodu,
                        cari.Unvan,
                        cari.CariTipi,
                        cari.VergiDairesi,
                        cari.VergiNumarasi,
                        cari.Telefon,
                        cari.Email,
                        cari.Aciklama,
                        cari.AktifMi,
                        cari.GuncelleyenKullaniciId,
                        cari.GuncellemeTarihi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> SilAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemCariSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "Cari"
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { id, firmaId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— CariAdres ——

    public async Task<IReadOnlyList<CariAdres>> AdresleriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<CariAdres>(
            """
            SELECT a."Id", a."CariId", a."AdresTipi", a."Adres", a."Il", a."Ilce", a."VarsayilanMi"
            FROM "CariAdres" a
            INNER JOIN "Cari" c ON c."Id" = a."CariId"
            WHERE a."CariId" = @cariId AND c."FirmaId" = @firmaId
            ORDER BY a."VarsayilanMi" DESC, a."Id"
            """,
            new { firmaId, cariId },
            iptalToken);
    }

    public Task<int> AdresEkleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(adres);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(adres.CariId);

        return CalistirIslemAsync(
            IslemAdresEkle,
            async (kapsam, ct) =>
            {
                await CariFirmaAidiyetiDogrulaAsync(kapsam, firmaId, adres.CariId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariAdres"
                        ("CariId", "AdresTipi", "Adres", "Il", "Ilce", "VarsayilanMi")
                    VALUES
                        (@CariId, @AdresTipi, @Adres, @Il, @Ilce, @VarsayilanMi)
                    RETURNING "Id"
                    """,
                    new
                    {
                        adres.CariId,
                        adres.AdresTipi,
                        adres.Adres,
                        adres.Il,
                        adres.Ilce,
                        adres.VarsayilanMi
                    },
                    ct);

                adres.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> AdresGuncelleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(adres);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(adres.CariId);
        if (adres.Id <= 0)
        {
            throw new ArgumentException("Adres Id geçersiz.", nameof(adres));
        }

        return CalistirIslemAsync(
            IslemAdresGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "CariAdres" a
                    SET "AdresTipi" = @AdresTipi,
                        "Adres" = @Adres,
                        "Il" = @Il,
                        "Ilce" = @Ilce,
                        "VarsayilanMi" = @VarsayilanMi
                    FROM "Cari" c
                    WHERE a."Id" = @Id
                      AND a."CariId" = @CariId
                      AND c."Id" = a."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new
                    {
                        adres.Id,
                        adres.CariId,
                        firmaId,
                        adres.AdresTipi,
                        adres.Adres,
                        adres.Il,
                        adres.Ilce,
                        adres.VarsayilanMi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> AdresSilAsync(
        int firmaId,
        int cariId,
        int adresId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);
        if (adresId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemAdresSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "CariAdres" a
                    USING "Cari" c
                    WHERE a."Id" = @adresId
                      AND a."CariId" = @cariId
                      AND c."Id" = a."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new { firmaId, cariId, adresId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— CariYetkili ——

    public async Task<IReadOnlyList<CariYetkili>> YetkilileriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<CariYetkili>(
            """
            SELECT y."Id", y."CariId", y."AdSoyad", y."Telefon", y."Email", y."Aciklama"
            FROM "CariYetkili" y
            INNER JOIN "Cari" c ON c."Id" = y."CariId"
            WHERE y."CariId" = @cariId AND c."FirmaId" = @firmaId
            ORDER BY y."AdSoyad", y."Id"
            """,
            new { firmaId, cariId },
            iptalToken);
    }

    public Task<int> YetkiliEkleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(yetkili);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(yetkili.CariId);

        return CalistirIslemAsync(
            IslemYetkiliEkle,
            async (kapsam, ct) =>
            {
                await CariFirmaAidiyetiDogrulaAsync(kapsam, firmaId, yetkili.CariId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariYetkili"
                        ("CariId", "AdSoyad", "Telefon", "Email", "Aciklama")
                    VALUES
                        (@CariId, @AdSoyad, @Telefon, @Email, @Aciklama)
                    RETURNING "Id"
                    """,
                    new
                    {
                        yetkili.CariId,
                        yetkili.AdSoyad,
                        yetkili.Telefon,
                        yetkili.Email,
                        yetkili.Aciklama
                    },
                    ct);

                yetkili.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> YetkiliGuncelleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(yetkili);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(yetkili.CariId);
        if (yetkili.Id <= 0)
        {
            throw new ArgumentException("Yetkili Id geçersiz.", nameof(yetkili));
        }

        return CalistirIslemAsync(
            IslemYetkiliGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "CariYetkili" y
                    SET "AdSoyad" = @AdSoyad,
                        "Telefon" = @Telefon,
                        "Email" = @Email,
                        "Aciklama" = @Aciklama
                    FROM "Cari" c
                    WHERE y."Id" = @Id
                      AND y."CariId" = @CariId
                      AND c."Id" = y."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new
                    {
                        yetkili.Id,
                        yetkili.CariId,
                        firmaId,
                        yetkili.AdSoyad,
                        yetkili.Telefon,
                        yetkili.Email,
                        yetkili.Aciklama
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> YetkiliSilAsync(
        int firmaId,
        int cariId,
        int yetkiliId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);
        if (yetkiliId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemYetkiliSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "CariYetkili" y
                    USING "Cari" c
                    WHERE y."Id" = @yetkiliId
                      AND y."CariId" = @cariId
                      AND c."Id" = y."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new { firmaId, cariId, yetkiliId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— CariHareket ——

    public async Task<(IReadOnlyList<CariHareket> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        int? cariId = null,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (cariId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cariId));
        }

        if (subeId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subeId));
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE h."FirmaId" = @firmaId
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@baslangicTarihi IS NULL OR h."HareketTarihi" >= @baslangicTarihi)
              AND (@bitisTarihi IS NULL OR h."HareketTarihi" < @bitisTarihi)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            """;

        var parametre = new
        {
            firmaId,
            cariId,
            subeId,
            baslangicTarihi,
            bitisTarihi,
            hareketTipi = tip,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "CariHareket" h {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<CariHareket>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", h."CariId", h."HareketTarihi", h."HareketTipi",
                   h."Aciklama", h."Borc", h."Alacak", h."KaynakTipi", h."KaynakId",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi"
            FROM "CariHareket" h
            WHERE h."FirmaId" = @firmaId
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@baslangicTarihi IS NULL OR h."HareketTarihi" >= @baslangicTarihi)
              AND (@bitisTarihi IS NULL OR h."HareketTarihi" < @bitisTarihi)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    // —— yardımcılar ——

    private static async Task CariFirmaAidiyetiDogrulaAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int cariId,
        CancellationToken iptalToken)
    {
        var sayi = await kapsam.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Cari"
            WHERE "Id" = @cariId AND "FirmaId" = @firmaId
            """,
            new { cariId, firmaId },
            iptalToken);

        if (sayi == 0)
        {
            throw new InvalidOperationException(
                "Cari kartı bulunamadı veya firmaya ait değil.");
        }
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firmaId), "FirmaId geçersiz.");
        }
    }

    private static void CariIdDogrula(int cariId)
    {
        if (cariId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cariId), "CariId geçersiz.");
        }
    }

    private static (int Limit, int Offset) LimitOffsetNormalize(int limit, int offset)
    {
        var lim = limit < 1
            ? SayfalamaYardimcisi.VarsayilanSayfaBoyutu
            : Math.Min(limit, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    private static string? NormalizeArama(string? arama)
    {
        if (string.IsNullOrWhiteSpace(arama))
        {
            return null;
        }

        return "%" + arama.Trim() + "%";
    }
}
