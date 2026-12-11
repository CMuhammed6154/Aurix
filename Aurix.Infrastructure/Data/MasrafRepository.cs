using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Masraf / Masraf Kategorisi Dapper repository.</summary>
public sealed class MasrafRepository : FirmaDbRepositoryTemeli, IMasrafRepository
{
    public MasrafRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        """
        x."Id", x."SubeId", x."MasrafNo", x."Tarih", x."MasrafKategorisiId", k."Ad" AS "KategoriAdi",
        x."Tutar", x."ParaBirimi", x."KasaId", x."CariId",
        COALESCE(NULLIF(TRIM(c."KisaAdi"), ''), NULLIF(TRIM(c."AdSoyad"), ''), NULLIF(TRIM(c."FirmaAdi"), ''),
                 NULLIF(TRIM(c."Unvan"), ''), c."CariNo") AS "CariAdi",
        x."Durum", x."Aciklama"
        """;

    private const string Birlesim =
        """
        FROM "Masraf" x
        INNER JOIN "MasrafKategorisi" k ON k."Id" = x."MasrafKategorisiId"
        LEFT JOIN "Cari" c ON c."Id" = x."CariId"
        """;

    public async Task<IReadOnlyList<MasrafKategorisiDto>> KategorileriListeleAsync(
        int firmaId, bool? aktifMi, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var l = await oturum.SorgulaAsync<MasrafKategorisiDto>(
            """
            SELECT "Id", "Kod", "Ad", "AktifMi" FROM "MasrafKategorisi"
            WHERE "FirmaId" = @firmaId AND (@aktif::boolean IS NULL OR "AktifMi" = @aktif::boolean)
            ORDER BY "Ad"
            """,
            new { firmaId, aktif = aktifMi }, ct);
        return l.ToList();
    }

    public async Task<MasrafKategorisiDto?> KategoriGetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<MasrafKategorisiDto>(
            """SELECT "Id", "Kod", "Ad", "AktifMi" FROM "MasrafKategorisi" WHERE "FirmaId" = @firmaId AND "Id" = @id""",
            new { firmaId, id }, ct);
    }

    public async Task<bool> KategoriKodVarMiAsync(int firmaId, string kod, int? haricId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (SELECT 1 FROM "MasrafKategorisi"
                           WHERE "FirmaId" = @firmaId AND LOWER("Kod") = LOWER(@kod)
                             AND (@haricId::int IS NULL OR "Id" <> @haricId::int))
            """,
            new { firmaId, kod, haricId }, ct);
    }

    public Task<int> KategoriOlusturAsync(int firmaId, MasrafKategorisiKaydetDto dto, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "MasrafKategorisiOlustur",
            (kapsam, iptal) => kapsam.SkalerAsync<int>(
                """
                INSERT INTO "MasrafKategorisi" ("FirmaId", "Kod", "Ad", "AktifMi")
                VALUES (@firmaId, @kod, @ad, TRUE) RETURNING "Id"
                """,
                new { firmaId, kod = dto.Kod.Trim(), ad = dto.Ad.Trim() }, iptal),
            iptalToken: ct);
    }

    public Task KategoriGuncelleAsync(int firmaId, int id, MasrafKategorisiKaydetDto dto, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "MasrafKategorisiGuncelle",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """
                    UPDATE "MasrafKategorisi" SET "Kod" = @kod, "Ad" = @ad, "AktifMi" = @aktif
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { firmaId, id, kod = dto.Kod.Trim(), ad = dto.Ad.Trim(), aktif = dto.AktifMi }, iptal);
            },
            iptalToken: ct);
    }

    private const string Filtre =
        """
        WHERE x."FirmaId" = @firmaId
          AND x."SubeId" = ANY(@subeler)
          AND (@durum::text IS NULL OR x."Durum" = @durum::text)
          AND (@kategori::int IS NULL OR x."MasrafKategorisiId" = @kategori::int)
          AND (@baslangic::date IS NULL OR x."Tarih" >= @baslangic::date)
          AND (@bitis::date IS NULL OR x."Tarih" <= @bitis::date)
          AND (@arama::text IS NULL OR x."MasrafNo" ILIKE @arama::text OR x."Aciklama" ILIKE @arama::text
               OR k."Ad" ILIKE @arama::text)
        """;

    public async Task<(IReadOnlyList<MasrafDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, int? kategoriId, string? arama,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<MasrafDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            kategori = kategoriId,
            arama = NormalizeArama(arama),
            baslangic = baslangic?.Date,
            bitis = bitis?.Date,
            lim,
            off
        };
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {Birlesim} {Filtre}", p, ct);
        var liste = await oturum.SorgulaAsync<MasrafDto>(
            $"""
            SELECT {Secim} {Birlesim} {Filtre}
            ORDER BY x."Tarih" DESC, x."Id" DESC LIMIT @lim OFFSET @off
            """,
            p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<IReadOnlyList<MasrafOzetDto>> OzetAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime? baslangic, DateTime? bitis, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return Array.Empty<MasrafOzetDto>();
        await using var oturum = await OturumAcAsync(ct);
        var l = await oturum.SorgulaAsync<MasrafOzetDto>(
            """
            SELECT x."MasrafKategorisiId", k."Ad" AS "KategoriAdi", x."ParaBirimi",
                   COUNT(*)::int AS "Adet", SUM(x."Tutar") AS "Toplam"
            FROM "Masraf" x INNER JOIN "MasrafKategorisi" k ON k."Id" = x."MasrafKategorisiId"
            WHERE x."FirmaId" = @firmaId AND x."SubeId" = ANY(@subeler) AND x."Durum" = 'Aktif'
              AND (@baslangic::date IS NULL OR x."Tarih" >= @baslangic::date)
              AND (@bitis::date IS NULL OR x."Tarih" <= @bitis::date)
            GROUP BY x."MasrafKategorisiId", k."Ad", x."ParaBirimi"
            ORDER BY SUM(x."Tutar") DESC
            """,
            new { firmaId, subeler = subeIdleri.ToArray(), baslangic = baslangic?.Date, bitis = bitis?.Date }, ct);
        return l.ToList();
    }

    public async Task<MasrafDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<MasrafDto>(
            $"""SELECT {Secim} {Birlesim} WHERE x."FirmaId" = @firmaId AND x."Id" = @id""",
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, MasrafOlusturDto dto, string paraBirimi, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "MasrafOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Masraf"
                    ("FirmaId", "SubeId", "MasrafNo", "Tarih", "MasrafKategorisiId", "Tutar", "ParaBirimi",
                     "KasaId", "CariId", "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES
                    (@firmaId, @subeId, '', COALESCE(@tarih::date, CURRENT_DATE), @kategori, @tutar, @pb,
                     @kasaId, @cariId, 'Aktif', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new
                    {
                        firmaId,
                        subeId,
                        tarih = dto.Tarih?.Date,
                        kategori = dto.MasrafKategorisiId,
                        tutar = dto.Tutar,
                        pb = paraBirimi,
                        kasaId = dto.KasaId is > 0 ? dto.KasaId : null,
                        cariId = dto.CariId is > 0 ? dto.CariId : null,
                        aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                        kullaniciId
                    },
                    iptal);
                await kapsam.YurutAsync(
                    """UPDATE "Masraf" SET "MasrafNo" = 'MS' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""",
                    new { id }, iptal);
                return id;
            },
            iptalToken: ct);
    }

    public Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "MasrafIptal",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "Masraf" SET "Durum" = 'Iptal', "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id }, iptal);
            },
            iptalToken: ct);
    }
}
