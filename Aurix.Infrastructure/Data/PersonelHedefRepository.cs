using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Personel hedef/prim Dapper repository.</summary>
public sealed class PersonelHedefRepository : FirmaDbRepositoryTemeli, IPersonelHedefRepository
{
    public PersonelHedefRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    public async Task<IReadOnlyList<PersonelHedefDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime donemBaslangic, string donem, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return Array.Empty<PersonelHedefDto>();
        var bas = new DateTime(donemBaslangic.Year, donemBaslangic.Month, 1);
        await using var oturum = await OturumAcAsync(ct);
        var l = await oturum.SorgulaAsync<PersonelHedefDto>(
            """
            SELECT u."Id" AS "KullaniciId", u."AdSoyad", h."HedefTutar", h."PrimOrani",
                   COALESCE(s."Toplam", 0) AS "GerceklesenTutar", COALESCE(s."Adet", 0)::int AS "SatisAdedi",
                   CASE WHEN h."HedefTutar" IS NOT NULL AND h."HedefTutar" > 0 AND COALESCE(s."Toplam", 0) >= h."HedefTutar"
                        THEN ROUND(COALESCE(s."Toplam", 0) * COALESCE(h."PrimOrani", 0) / 100, 2) ELSE 0 END AS "PrimTutari",
                   CASE WHEN h."HedefTutar" IS NOT NULL AND h."HedefTutar" > 0
                        THEN ROUND(COALESCE(s."Toplam", 0) * 100 / h."HedefTutar", 1) END AS "HedefYuzdesi"
            FROM "Kullanici" u
            LEFT JOIN "SatisHedef" h ON h."KullaniciId" = u."Id" AND h."FirmaId" = @firmaId AND h."Donem" = @donem
            LEFT JOIN (
                SELECT "OlusturanKullaniciId" AS "KullaniciId", SUM("GenelToplam") AS "Toplam", COUNT(*) AS "Adet"
                FROM "Satis"
                WHERE "FirmaId" = @firmaId AND "SubeId" = ANY(@subeler) AND "Durum" = 'Tamamlandi'
                  AND "ParaBirimi" = 'TRY' AND "SatisTarihi" >= @bas AND "SatisTarihi" < @bit
                GROUP BY "OlusturanKullaniciId"
            ) s ON s."KullaniciId" = u."Id"
            WHERE u."AktifMi" = TRUE
            ORDER BY u."AdSoyad"
            """,
            new { firmaId, donem, subeler = subeIdleri.ToArray(), bas, bit = bas.AddMonths(1) }, ct);
        return l.ToList();
    }

    public async Task<bool> KullaniciAktifMiAsync(int kullaniciId, CancellationToken ct = default)
    {
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """SELECT EXISTS (SELECT 1 FROM "Kullanici" WHERE "Id" = @kullaniciId AND "AktifMi" = TRUE)""",
            new { kullaniciId }, ct);
    }

    public Task KaydetAsync(int firmaId, string donem, PersonelHedefKaydetDto dto, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "PersonelHedefKaydet",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """
                    INSERT INTO "SatisHedef" ("FirmaId", "KullaniciId", "Donem", "HedefTutar", "PrimOrani")
                    VALUES (@firmaId, @kullaniciId, @donem, @hedef, @prim)
                    ON CONFLICT ("FirmaId", "KullaniciId", "Donem")
                    DO UPDATE SET "HedefTutar" = EXCLUDED."HedefTutar", "PrimOrani" = EXCLUDED."PrimOrani", "GuncellemeTarihi" = NOW()
                    """,
                    new { firmaId, kullaniciId = dto.KullaniciId, donem, hedef = dto.HedefTutar, prim = dto.PrimOrani }, iptal);
            },
            iptalToken: ct);
    }
}
