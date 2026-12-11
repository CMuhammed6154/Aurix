using System.Security.Claims;
using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Npgsql;

namespace Aurix.Infrastructure.Data;

public sealed class FirmaRolRepository : FirmaDbRepositoryTemeli, IFirmaRolRepository
{
    private const string IslemSil = "RolSil";
    private const string IslemYetkiGuncelle = "RolSayfaYetkiGuncelle";

    public FirmaRolRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<FirmaRolDto> Liste, int Toplam)> ListeleAsync(
        ClaimsPrincipal kullanici,
        int limit,
        int offset,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var toplam = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Rol" """,
            iptalToken: iptalToken);

        var liste = await oturum.SorgulaAsync<FirmaRolDto>(
            """
            SELECT r."Id", r."RolAdi", r."Aciklama", r."AktifMi", r."OlusturmaTarihi",
                   (SELECT COUNT(*)::int FROM "KullaniciRol" kr WHERE kr."RolId" = r."Id") AS "KullaniciSayisi"
            FROM "Rol" r
            ORDER BY r."RolAdi"
            LIMIT @limit OFFSET @offset
            """,
            new { limit, offset },
            iptalToken);

        return (liste, toplam);
    }

    public async Task<FirmaRolDto?> GetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<FirmaRolDto>(
            """
            SELECT r."Id", r."RolAdi", r."Aciklama", r."AktifMi", r."OlusturmaTarihi",
                   (SELECT COUNT(*)::int FROM "KullaniciRol" kr WHERE kr."RolId" = r."Id") AS "KullaniciSayisi"
            FROM "Rol" r
            WHERE r."Id" = @id
            """,
            new { id },
            iptalToken);
    }

    public async Task<bool> RolAdiVarMiAsync(
        ClaimsPrincipal kullanici,
        string rolAdi,
        int? haricId,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        if (haricId.HasValue)
        {
            var sayi = await oturum.SkalerAsync<int>(
                """
                SELECT COUNT(*)::int FROM "Rol"
                WHERE LOWER("RolAdi") = LOWER(@rolAdi) AND "Id" <> @haricId
                """,
                new { rolAdi, haricId = haricId.Value },
                iptalToken);
            return sayi > 0;
        }

        var yeniSayi = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Rol"
            WHERE LOWER("RolAdi") = LOWER(@rolAdi)
            """,
            new { rolAdi },
            iptalToken);
        return yeniSayi > 0;
    }

    public async Task<int> OlusturAsync(
        ClaimsPrincipal kullanici,
        string rolAdi,
        string aciklama,
        bool aktifMi,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.SkalerAsync<int>(
            """
            INSERT INTO "Rol" ("RolAdi", "Aciklama", "AktifMi", "OlusturmaTarihi")
            VALUES (@rolAdi, @aciklama, @aktifMi, NOW())
            RETURNING "Id"
            """,
            new { rolAdi, aciklama, aktifMi },
            iptalToken);
    }

    public async Task GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string rolAdi,
        string aciklama,
        bool aktifMi,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        await oturum.YurutAsync(
            """
            UPDATE "Rol"
            SET "RolAdi" = @rolAdi, "Aciklama" = @aciklama, "AktifMi" = @aktifMi
            WHERE "Id" = @id
            """,
            new { id, rolAdi, aciklama, aktifMi },
            iptalToken);
    }

    public Task SilAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default) =>
        CalistirOturumIslemiAsync(
            kullanici,
            IslemSil,
            async (kapsam, ct) =>
            {
                await kapsam.YurutAsync(
                    """DELETE FROM "RolSayfaYetki" WHERE "RolId" = @id""",
                    new { id },
                    ct);

                try
                {
                    await kapsam.YurutAsync(
                        """DELETE FROM "RolYetki" WHERE "RolId" = @id""",
                        new { id },
                        ct);
                }
                catch (PostgresException)
                {
                    // Eski RolYetki tablosu yoksa devam et.
                }

                await kapsam.YurutAsync(
                    """DELETE FROM "Rol" WHERE "Id" = @id""",
                    new { id },
                    ct);
                return 0;
            },
            iptalToken: iptalToken);

    public async Task<IReadOnlyList<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.SorgulaAsync<FirmaRolSayfaYetkiDto>(
            """
            WITH efektif AS (
                SELECT s."Id" AS "SayfaId", s."SayfaKodu", s."SayfaAdi", s."SiraNo", s."UstSayfaKodu",
                       rsy."Id" IS NOT NULL AS "Kayitli",
                       COALESCE(rsy."GorebilirMi", FALSE) AS "G",
                       COALESCE(rsy."EkleyebilirMi", rsy."DegistirebilirMi", FALSE) AS "E",
                       COALESCE(rsy."GuncelleyebilirMi", rsy."DegistirebilirMi", FALSE) AS "U",
                       COALESCE(rsy."SilebilirMi", rsy."DegistirebilirMi", FALSE) AS "S"
                FROM "Sayfa" s
                LEFT JOIN "RolSayfaYetki" rsy
                    ON rsy."SayfaId" = s."Id" AND rsy."RolId" = @rolId
                WHERE s."AktifMi" = TRUE
            )
            SELECT e."SayfaId", e."SayfaKodu", e."SayfaAdi", e."SiraNo", e."UstSayfaKodu",
                   x."G" AS "GorebilirMi",
                   (x."E" OR x."U" OR x."S") AS "DegistirebilirMi",
                   x."E" AS "EkleyebilirMi", x."U" AS "GuncelleyebilirMi", x."S" AS "SilebilirMi"
            FROM efektif e
            LEFT JOIN efektif m ON m."SayfaKodu" = e."UstSayfaKodu"
            CROSS JOIN LATERAL (
                -- Alt sayfa satırı hiç kaydedilmemişse (eski rol) ana sayfanın yetkisini devralır.
                SELECT
                    CASE WHEN inh.devral THEN COALESCE(m."G", FALSE) ELSE e."G" END AS "G",
                    CASE WHEN inh.devral THEN COALESCE(m."E", FALSE) ELSE e."E" END AS "E",
                    CASE WHEN inh.devral THEN COALESCE(m."U", FALSE) ELSE e."U" END AS "U",
                    CASE WHEN inh.devral THEN COALESCE(m."S", FALSE) ELSE e."S" END AS "S"
                FROM (
                    SELECT e."UstSayfaKodu" IS NOT NULL AND NOT EXISTS (
                        SELECT 1 FROM efektif k WHERE k."UstSayfaKodu" = e."UstSayfaKodu" AND k."Kayitli"
                    ) AS devral
                ) inh
            ) x
            ORDER BY e."SiraNo", e."SayfaAdi"
            """,
            new { rolId },
            iptalToken);
    }

    public async Task<int> AktifSayfaSayisiAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> sayfaIdleri,
        CancellationToken iptalToken = default)
    {
        var benzersiz = sayfaIdleri.Distinct().ToArray();
        if (benzersiz.Length == 0)
        {
            return 0;
        }

        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        return await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Sayfa" WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE""",
            new { ids = benzersiz },
            iptalToken);
    }

    public Task RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        IReadOnlyList<FirmaRolSayfaYetkiKalemDto> kalemler,
        CancellationToken iptalToken = default) =>
        CalistirOturumIslemiAsync(
            kullanici,
            IslemYetkiGuncelle,
            async (kapsam, ct) =>
            {
                await kapsam.YurutAsync(
                    """DELETE FROM "RolSayfaYetki" WHERE "RolId" = @rolId""",
                    new { rolId },
                    ct);

                foreach (var kalem in kalemler)
                {
                    // Eski istemci: yalnızca DegistirebilirMi gelir → Ekle/Güncelle/Sil'in üçüne uygulanır.
                    var ekle = kalem.EkleyebilirMi ?? kalem.DegistirebilirMi;
                    var guncelle = kalem.GuncelleyebilirMi ?? kalem.DegistirebilirMi;
                    var sil = kalem.SilebilirMi ?? kalem.DegistirebilirMi;
                    var herhangiYazma = ekle || guncelle || sil;
                    var gorebilir = kalem.GorebilirMi || herhangiYazma;

                    // Ana sayfada hiç yetki yoksa satır yazılmaz; alt sayfa satırı ise tamamen kapalı olsa bile
                    // yazılır (ana sayfa yetkisini devralmayı bırakıp açık reddi saklar).
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "RolSayfaYetki"
                            ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi",
                             "EkleyebilirMi", "GuncelleyebilirMi", "SilebilirMi")
                        SELECT @rolId, s."Id", @gorebilir, @degistir, @ekle, @guncelle, @sil
                        FROM "Sayfa" s
                        WHERE s."Id" = @sayfaId
                          AND (@gorebilir OR s."UstSayfaKodu" IS NOT NULL)
                        """,
                        new
                        {
                            rolId,
                            sayfaId = kalem.SayfaId,
                            gorebilir,
                            degistir = herhangiYazma,
                            ekle,
                            guncelle,
                            sil
                        },
                        ct);
                }
                return 0;
            },
            iptalToken: iptalToken);
}
