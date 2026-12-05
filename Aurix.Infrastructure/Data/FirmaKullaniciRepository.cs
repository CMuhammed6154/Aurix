using System.Security.Claims;
using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Npgsql;

namespace Aurix.Infrastructure.Data;

public sealed class FirmaKullaniciRepository : FirmaDbRepositoryTemeli, IFirmaKullaniciRepository
{
    private const string IslemOlustur = "KullaniciOlustur";
    private const string IslemGuncelle = "KullaniciGuncelle";

    public FirmaKullaniciRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<FirmaKullaniciDto> Liste, int Toplam)> ListeleAsync(
        ClaimsPrincipal kullanici,
        int limit,
        int offset,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var toplam = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Kullanici" """,
            iptalToken: iptalToken);

        var liste = (await oturum.SorgulaAsync<FirmaKullaniciDto>(
            """
            SELECT "Id", "AdSoyad", "Email", "AktifMi", "OlusturmaTarihi"
            FROM "Kullanici"
            ORDER BY "AdSoyad"
            LIMIT @limit OFFSET @offset
            """,
            new { limit, offset },
            iptalToken)).ToList();

        if (liste.Count > 0)
        {
            await RolleriDoldurOturumAsync(oturum, liste, iptalToken);
        }

        return (liste, toplam);
    }

    public async Task<FirmaKullaniciDto?> GetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var kayit = await oturum.TekVeyaVarsayilanAsync<FirmaKullaniciDto>(
            """
            SELECT "Id", "AdSoyad", "Email", "AktifMi", "OlusturmaTarihi"
            FROM "Kullanici" WHERE "Id" = @id
            """,
            new { id },
            iptalToken);

        if (kayit is null)
        {
            return null;
        }

        await RolleriDoldurOturumAsync(oturum, [kayit], iptalToken);
        return kayit;
    }

    public async Task RolleriDoldurAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<FirmaKullaniciDto> liste,
        CancellationToken iptalToken = default)
    {
        if (liste.Count == 0)
        {
            return;
        }

        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        await RolleriDoldurOturumAsync(oturum, liste, iptalToken);
    }

    public async Task<IReadOnlyList<(int KullaniciId, int SubeId)>> KullaniciSubeIliskileriniGetirAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> kullaniciIdleri,
        CancellationToken iptalToken = default)
    {
        if (kullaniciIdleri.Count == 0)
        {
            return Array.Empty<(int, int)>();
        }

        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var satirlar = await oturum.SorgulaAsync<KullaniciSubeSatir>(
            """
            SELECT "KullaniciId", "SubeId"
            FROM "KullaniciSube"
            WHERE "KullaniciId" = ANY(@ids)
            """,
            new { ids = kullaniciIdleri.ToArray() },
            iptalToken);

        return satirlar.Select(s => (s.KullaniciId, s.SubeId)).ToList();
    }

    public async Task<IReadOnlyDictionary<int, string>?> SubeAdlariniDeneAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default)
    {
        if (subeIdleri.Count == 0)
        {
            return new Dictionary<int, string>();
        }

        try
        {
            await using var oturum = await OturumAcAsync(kullanici, iptalToken);
            var satirlar = await oturum.SorgulaAsync<SubeAdSatir>(
                """
                SELECT "Id", "SubeAdi"
                FROM "Subeler"
                WHERE "Id" = ANY(@ids)
                """,
                new { ids = subeIdleri.ToArray() },
                iptalToken);

            return satirlar.ToDictionary(s => s.Id, s => s.SubeAdi);
        }
        catch (PostgresException)
        {
            return null;
        }
    }

    public async Task<bool> EmailVarMiAsync(
        ClaimsPrincipal kullanici,
        string email,
        int? haricId,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        if (haricId.HasValue)
        {
            var sayi = await oturum.SkalerAsync<int>(
                """
                SELECT COUNT(*)::int FROM "Kullanici"
                WHERE LOWER("Email") = LOWER(@email) AND "Id" <> @haricId
                """,
                new { email, haricId = haricId.Value },
                iptalToken);
            return sayi > 0;
        }

        var yeniSayi = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Kullanici"
            WHERE LOWER("Email") = LOWER(@email)
            """,
            new { email },
            iptalToken);
        return yeniSayi > 0;
    }

    public async Task<int> AktifRolSayisiAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> rolIdleri,
        CancellationToken iptalToken = default)
    {
        var benzersiz = rolIdleri.Distinct().ToArray();
        if (benzersiz.Length == 0)
        {
            return 0;
        }

        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Rol"
            WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE
            """,
            new { ids = benzersiz },
            iptalToken);
    }

    public async Task<int?> AktifSubeSayisiniDeneAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default)
    {
        var benzersiz = subeIdleri.Distinct().ToArray();
        if (benzersiz.Length == 0)
        {
            return 0;
        }

        try
        {
            await using var oturum = await OturumAcAsync(kullanici, iptalToken);
            return await oturum.SkalerAsync<int>(
                """
                SELECT COUNT(*)::int FROM "Subeler"
                WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE
                """,
                new { ids = benzersiz },
                iptalToken);
        }
        catch (PostgresException)
        {
            return null;
        }
    }

    public Task<int> OlusturAsync(
        ClaimsPrincipal kullanici,
        string adSoyad,
        string email,
        string sifreHash,
        bool aktifMi,
        int varsayilanSubeId,
        IReadOnlyList<int> rolIdleri,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default) =>
        CalistirOturumIslemiAsync(
            kullanici,
            IslemOlustur,
            async (kapsam, ct) =>
            {
                var kullaniciId = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Kullanici" ("Guid", "AdSoyad", "Email", "SifreHash", "AktifMi", "VarsayilanSubeId", "OlusturmaTarihi")
                    VALUES (@guid, @adSoyad, @email, @sifreHash, @aktifMi, @varsayilanSubeId, NOW())
                    RETURNING "Id"
                    """,
                    new
                    {
                        guid = Guid.NewGuid(),
                        adSoyad,
                        email,
                        sifreHash,
                        aktifMi,
                        varsayilanSubeId
                    },
                    ct);

                await RolleriYazAsync(kapsam, kullaniciId, rolIdleri, ct);
                await SubeleriYazAsync(kapsam, kullaniciId, subeIdleri, ct);
                return kullaniciId;
            },
            iptalToken: iptalToken);

    public Task GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string adSoyad,
        string email,
        bool aktifMi,
        int varsayilanSubeId,
        IReadOnlyList<int> subeIdleri,
        IReadOnlyList<int> rolIdleri,
        CancellationToken iptalToken = default) =>
        CalistirOturumIslemiAsync(
            kullanici,
            IslemGuncelle,
            async (kapsam, ct) =>
            {
                await kapsam.YurutAsync(
                    """
                    UPDATE "Kullanici"
                    SET "AdSoyad" = @adSoyad,
                        "Email" = @email,
                        "AktifMi" = @aktifMi,
                        "VarsayilanSubeId" = CASE
                            WHEN "VarsayilanSubeId" = ANY(@subeIds) THEN "VarsayilanSubeId"
                            ELSE @varsayilanSubeId
                        END
                    WHERE "Id" = @id
                    """,
                    new
                    {
                        id,
                        adSoyad,
                        email,
                        aktifMi,
                        varsayilanSubeId,
                        subeIds = subeIdleri.Distinct().ToArray()
                    },
                    ct);

                await kapsam.YurutAsync(
                    """DELETE FROM "KullaniciRol" WHERE "KullaniciId" = @id""",
                    new { id },
                    ct);
                await kapsam.YurutAsync(
                    """DELETE FROM "KullaniciSube" WHERE "KullaniciId" = @id""",
                    new { id },
                    ct);

                await RolleriYazAsync(kapsam, id, rolIdleri, ct);
                await SubeleriYazAsync(kapsam, id, subeIdleri, ct);
                return 0;
            },
            iptalToken: iptalToken);

    public async Task<string?> SifreHashGetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.SkalerAsync<string?>(
            """SELECT "SifreHash" FROM "Kullanici" WHERE "Id" = @id""",
            new { id },
            iptalToken);
    }

    public async Task SifreHashGuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string sifreHash,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        await oturum.YurutAsync(
            """UPDATE "Kullanici" SET "SifreHash" = @hash WHERE "Id" = @id""",
            new { id, hash = sifreHash },
            iptalToken);
    }

    public async Task PasifYapAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        await oturum.YurutAsync(
            """UPDATE "Kullanici" SET "AktifMi" = FALSE WHERE "Id" = @id""",
            new { id },
            iptalToken);
    }

    private static async Task RolleriDoldurOturumAsync(
        IFirmaDbOturum oturum,
        IReadOnlyList<FirmaKullaniciDto> liste,
        CancellationToken iptalToken)
    {
        var ids = liste.Select(k => k.Id).ToArray();
        var map = liste.ToDictionary(k => k.Id);
        var satirlar = await oturum.SorgulaAsync<KullaniciRolSatir>(
            """
            SELECT kr."KullaniciId", r."Id" AS "RolId", r."RolAdi"
            FROM "KullaniciRol" kr
            INNER JOIN "Rol" r ON r."Id" = kr."RolId"
            WHERE kr."KullaniciId" = ANY(@ids)
            ORDER BY r."RolAdi"
            """,
            new { ids },
            iptalToken);

        foreach (var satir in satirlar)
        {
            if (!map.TryGetValue(satir.KullaniciId, out var kayit))
            {
                continue;
            }

            kayit.RolIdleri.Add(satir.RolId);
            kayit.Roller.Add(satir.RolAdi);
        }
    }

    private static async Task RolleriYazAsync(
        IFirmaDbIslemKapsami kapsam,
        int kullaniciId,
        IReadOnlyList<int> rolIdleri,
        CancellationToken iptalToken)
    {
        foreach (var rolId in rolIdleri.Distinct())
        {
            await kapsam.YurutAsync(
                """
                INSERT INTO "KullaniciRol" ("Guid", "KullaniciId", "RolId")
                VALUES (@guid, @kullaniciId, @rolId)
                """,
                new { guid = Guid.NewGuid(), kullaniciId, rolId },
                iptalToken);
        }
    }

    private static async Task SubeleriYazAsync(
        IFirmaDbIslemKapsami kapsam,
        int kullaniciId,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken)
    {
        foreach (var subeId in subeIdleri.Distinct())
        {
            await kapsam.YurutAsync(
                """
                INSERT INTO "KullaniciSube" ("Guid", "KullaniciId", "SubeId")
                VALUES (@guid, @kullaniciId, @subeId)
                """,
                new { guid = Guid.NewGuid(), kullaniciId, subeId },
                iptalToken);
        }
    }

    private sealed class KullaniciRolSatir
    {
        public int KullaniciId { get; init; }
        public int RolId { get; init; }
        public string RolAdi { get; init; } = string.Empty;
    }

    private sealed class KullaniciSubeSatir
    {
        public int KullaniciId { get; init; }
        public int SubeId { get; init; }
    }

    private sealed class SubeAdSatir
    {
        public int Id { get; init; }
        public string SubeAdi { get; init; } = string.Empty;
    }
}
