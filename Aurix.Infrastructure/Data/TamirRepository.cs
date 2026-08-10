using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Tamir / Servis Dapper repository (FirmaId + SubeId).</summary>
public sealed class TamirRepository : FirmaDbRepositoryTemeli, ITamirRepository
{
    private const string IslemTamirOlustur = "TamirOlustur";
    private const string IslemTamirGuncelle = "TamirGuncelle";

    public TamirRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<TamirListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? durum = null,
        int? subeId = null,
        int? cariId = null,
        DateTime? kabulBaslangic = null,
        DateTime? kabulBitis = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (yetkiliSubeIdleri is null || yetkiliSubeIdleri.Count == 0)
        {
            return (Array.Empty<TamirListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var durumMetin = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim();
        var yetkili = yetkiliSubeIdleri.Where(id => id > 0).Distinct().ToArray();
        if (yetkili.Length == 0)
        {
            return (Array.Empty<TamirListeSatir>(), 0);
        }

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE t."FirmaId" = @firmaId
              AND t."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR t."SubeId" = @subeId)
              AND (@cariId IS NULL OR t."CariId" = @cariId)
              AND (@durum IS NULL OR t."Durum" = @durum)
              AND (@kabulBaslangic::date IS NULL OR t."KabulTarihi" >= @kabulBaslangic::date)
              AND (@kabulBitis::date IS NULL OR t."KabulTarihi" <= @kabulBitis::date)
              AND (
                    @arama IS NULL
                    OR t."TamirNo" ILIKE @arama
                    OR t."YapilacakIslem" ILIKE @arama
                    OR t."Aciklama" ILIKE @arama
                    OR c."CariNo" ILIKE @arama
                    OR c."AdSoyad" ILIKE @arama
                    OR c."FirmaAdi" ILIKE @arama
                    OR c."Unvan" ILIKE @arama
                    OR c."KisaAdi" ILIKE @arama
                    OR u."UrunNo" ILIKE @arama
                    OR u."UrunAdi" ILIKE @arama
                  )
            """;

        var parametre = new
        {
            firmaId,
            yetkili,
            subeId,
            cariId,
            durum = durumMetin,
            kabulBaslangic,
            kabulBitis,
            arama = aramaMetin,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""
            SELECT COUNT(*)::int
            FROM "Tamir" t
            INNER JOIN "Cari" c ON c."Id" = t."CariId" AND c."FirmaId" = t."FirmaId"
            INNER JOIN "Urun" u ON u."Id" = t."UrunId" AND u."FirmaId" = t."FirmaId"
            {where}
            """,
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<TamirListeSatir>(
            $"""
            SELECT t."Id", t."TamirNo", t."CariId",
                   COALESCE(NULLIF(TRIM(c."KisaAdi"), ''),
                            NULLIF(TRIM(c."AdSoyad"), ''),
                            NULLIF(TRIM(c."FirmaAdi"), ''),
                            NULLIF(TRIM(c."Unvan"), ''),
                            c."CariNo") AS "CariAdi",
                   t."UrunId", u."UrunNo", u."UrunAdi",
                   t."SubeId", s."SubeAdi",
                   t."KabulTarihi", t."TahminiTeslimTarihi",
                   t."Maliyet", t."MusteriFiyati", t."Durum"
            FROM "Tamir" t
            INNER JOIN "Cari" c ON c."Id" = t."CariId" AND c."FirmaId" = t."FirmaId"
            INNER JOIN "Urun" u ON u."Id" = t."UrunId" AND u."FirmaId" = t."FirmaId"
            LEFT JOIN "Subeler" s ON s."Id" = t."SubeId"
            {where}
            ORDER BY t."KabulTarihi" DESC, t."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<TamirDetaySatir?> GetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<TamirDetaySatir>(
            """
            SELECT t."Id", t."FirmaId", t."SubeId", s."SubeAdi",
                   t."TamirNo", t."CariId",
                   COALESCE(NULLIF(TRIM(c."KisaAdi"), ''),
                            NULLIF(TRIM(c."AdSoyad"), ''),
                            NULLIF(TRIM(c."FirmaAdi"), ''),
                            NULLIF(TRIM(c."Unvan"), ''),
                            c."CariNo") AS "CariAdi",
                   c."CariNo" AS "CariKodu",
                   t."UrunId", u."UrunNo", u."UrunAdi", u."UrunTipi",
                   m."Ad" AS "MadenAdi", a."Ad" AS "AyarAdi", u."Gram",
                   t."KabulTarihi", t."TeslimAlmaAciklamasi", t."YapilacakIslem",
                   t."TahminiTeslimTarihi", t."Maliyet", t."MusteriFiyati", t."Durum",
                   t."TeslimTarihi", t."TeslimAciklamasi", t."Aciklama",
                   t."AktifMi", t."OlusturmaTarihi", t."GuncellemeTarihi"
            FROM "Tamir" t
            INNER JOIN "Cari" c ON c."Id" = t."CariId" AND c."FirmaId" = t."FirmaId"
            INNER JOIN "Urun" u ON u."Id" = t."UrunId" AND u."FirmaId" = t."FirmaId"
            LEFT JOIN "Subeler" s ON s."Id" = t."SubeId"
            LEFT JOIN "Maden" m ON m."Id" = u."MadenId"
            LEFT JOIN "Ayar" a ON a."Id" = u."AyarId"
            WHERE t."Id" = @id AND t."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<Tamir?> GetirEntityAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<Tamir>(
            """
            SELECT "Id", "FirmaId", "SubeId", "TamirNo", "CariId", "UrunId",
                   "KabulTarihi", "TeslimAlmaAciklamasi", "YapilacakIslem",
                   "TahminiTeslimTarihi", "Maliyet", "MusteriFiyati", "Durum",
                   "TeslimTarihi", "TeslimAciklamasi", "Aciklama",
                   "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Tamir"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<string> SonrakiTamirNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var sira = await oturum.SkalerAsync<int>(
            """
            SELECT COALESCE(MAX(
                CASE
                    WHEN "TamirNo" ~ '^TM[0-9]+$'
                    THEN CAST(SUBSTRING("TamirNo" FROM 3) AS INTEGER)
                    ELSE 0
                END
            ), 0) + 1
            FROM "Tamir"
            WHERE "FirmaId" = @firmaId
            """,
            new { firmaId },
            iptalToken);

        return TamirKurallari.TamirNoBicimle(sira);
    }

    public Task<int> OlusturAsync(Tamir tamir, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(tamir);
        FirmaIdDogrula(tamir.FirmaId);
        if (tamir.OlusturanKullaniciId is null or <= 0)
        {
            throw new ArgumentException("OlusturanKullaniciId geçersiz.", nameof(tamir));
        }

        return CalistirIslemAsync(
            IslemTamirOlustur,
            async (kapsam, ct) =>
            {
                if (string.IsNullOrWhiteSpace(tamir.TamirNo))
                {
                    var sira = await kapsam.SkalerAsync<int>(
                        """
                        SELECT COALESCE(MAX(
                            CASE
                                WHEN "TamirNo" ~ '^TM[0-9]+$'
                                THEN CAST(SUBSTRING("TamirNo" FROM 3) AS INTEGER)
                                ELSE 0
                            END
                        ), 0) + 1
                        FROM "Tamir"
                        WHERE "FirmaId" = @firmaId
                        """,
                        new { firmaId = tamir.FirmaId },
                        ct);
                    tamir.TamirNo = TamirKurallari.TamirNoBicimle(sira);
                }

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Tamir"
                    (
                        "FirmaId", "SubeId", "TamirNo", "CariId", "UrunId",
                        "KabulTarihi", "TeslimAlmaAciklamasi", "YapilacakIslem",
                        "TahminiTeslimTarihi", "Maliyet", "MusteriFiyati", "Durum",
                        "TeslimTarihi", "TeslimAciklamasi", "Aciklama",
                        "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @SubeId, @TamirNo, @CariId, @UrunId,
                        @KabulTarihi, @TeslimAlmaAciklamasi, @YapilacakIslem,
                        @TahminiTeslimTarihi, @Maliyet, @MusteriFiyati, @Durum,
                        @TeslimTarihi, @TeslimAciklamasi, @Aciklama,
                        @AktifMi, @OlusturanKullaniciId, @OlusturmaTarihi
                    )
                    RETURNING "Id"
                    """,
                    tamir,
                    ct);

                tamir.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Tamir tamir, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(tamir);
        FirmaIdDogrula(tamir.FirmaId);
        if (tamir.Id <= 0)
        {
            throw new ArgumentException("Id geçersiz.", nameof(tamir));
        }

        return CalistirIslemAsync(
            IslemTamirGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Tamir" SET
                        "KabulTarihi" = @KabulTarihi,
                        "TeslimAlmaAciklamasi" = @TeslimAlmaAciklamasi,
                        "YapilacakIslem" = @YapilacakIslem,
                        "TahminiTeslimTarihi" = @TahminiTeslimTarihi,
                        "Maliyet" = @Maliyet,
                        "MusteriFiyati" = @MusteriFiyati,
                        "Durum" = @Durum,
                        "TeslimTarihi" = @TeslimTarihi,
                        "TeslimAciklamasi" = @TeslimAciklamasi,
                        "Aciklama" = @Aciklama,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    tamir,
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default)
    {
        if (subeId <= 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Subeler" WHERE "Id" = @subeId AND "AktifMi" = TRUE""",
            new { subeId },
            iptalToken);
        return adet > 0;
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firmaId));
        }
    }

    private static (int Limit, int Offset) LimitOffsetNormalize(int limit, int offset)
    {
        var lim = limit <= 0 ? 50 : Math.Min(limit, 200);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    private static string? NormalizeArama(string? arama)
    {
        if (string.IsNullOrWhiteSpace(arama))
        {
            return null;
        }

        return $"%{arama.Trim()}%";
    }
}
