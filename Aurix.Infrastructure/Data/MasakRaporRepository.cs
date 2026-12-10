using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB read-only MASAK işlem listesi (tamamlanmış satış + alış).</summary>
public sealed class MasakRaporRepository : FirmaDbRepositoryTemeli, IMasakRaporRepository
{
    public MasakRaporRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    public async Task<IReadOnlyList<MasakSatirDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime baslangic, DateTime bitis, decimal esik,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return Array.Empty<MasakSatirDto>();
        await using var oturum = await OturumAcAsync(ct);
        var liste = await oturum.SorgulaAsync<MasakSatirDto>(
            $"""
            SELECT 'Satis' AS "Yon", s."Id" AS "BelgeId", s."SatisNo" AS "BelgeNo", s."SatisTarihi" AS "Tarih",
                   {TakipSql.CariAdi} AS "KarsiTaraf",
                   COALESCE(NULLIF(c."TcKimlikNo", ''), NULLIF(c."VergiNumarasi", ''), '') AS "KimlikNo",
                   COALESCE(c."Telefon", '') AS "Telefon",
                   s."GenelToplam" AS "Tutar", s."ParaBirimi" AS "ParaBirimi", FALSE AS "HurdaMi",
                   (COALESCE(NULLIF(c."TcKimlikNo", ''), NULLIF(c."VergiNumarasi", '')) IS NULL) AS "KimlikEksik"
            FROM "Satis" s
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@subeler) AND s."Durum" = 'Tamamlandi'
              AND s."SatisTarihi" >= @baslangic AND s."SatisTarihi" < @bitis AND s."GenelToplam" >= @esik
            UNION ALL
            SELECT 'Alis', a."Id", a."AlisNo", a."AlisTarihi",
                   CASE WHEN a."AlisTuru" = 'Hurda' THEN a."HurdaSahibiAdi" ELSE {TakipSql.CariAdi} END,
                   CASE WHEN a."AlisTuru" = 'Hurda' THEN a."HurdaSahibiKimlikNo"
                        ELSE COALESCE(NULLIF(c."TcKimlikNo", ''), NULLIF(c."VergiNumarasi", ''), '') END,
                   CASE WHEN a."AlisTuru" = 'Hurda' THEN a."HurdaSahibiTelefon" ELSE COALESCE(c."Telefon", '') END,
                   a."GenelToplam", a."ParaBirimi", (a."AlisTuru" = 'Hurda'),
                   (CASE WHEN a."AlisTuru" = 'Hurda' THEN NULLIF(a."HurdaSahibiKimlikNo", '')
                         ELSE COALESCE(NULLIF(c."TcKimlikNo", ''), NULLIF(c."VergiNumarasi", '')) END IS NULL)
            FROM "Alis" a
            LEFT JOIN "Cari" c ON c."Id" = a."CariId"
            WHERE a."FirmaId" = @firmaId AND a."SubeId" = ANY(@subeler) AND a."Durum" = 'Tamamlandi'
              AND a."AlisTarihi" >= @baslangic AND a."AlisTarihi" < @bitis AND a."GenelToplam" >= @esik
            ORDER BY "Tarih" DESC, "BelgeNo" DESC
            LIMIT 2000
            """,
            new { firmaId, subeler = subeIdleri.ToArray(), baslangic = baslangic.Date, bitis = bitis.Date.AddDays(1), esik },
            ct);
        return liste.ToList();
    }
}
