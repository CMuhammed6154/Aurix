using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

internal static class TakipSql
{
    public const string CariAdi =
        """COALESCE(NULLIF(c."Unvan", ''), NULLIF(c."FirmaAdi", ''), NULLIF(c."AdSoyad", ''), c."CariNo")""";
}

/// <summary>Firma DB Çek/Senet Dapper repository.</summary>
public sealed class CekSenetRepository : FirmaDbRepositoryTemeli, ICekSenetRepository
{
    public CekSenetRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        $"""
        x."Id", x."SubeId", x."Tur", x."Yon", x."BelgeNo", x."CariId",
        {TakipSql.CariAdi} AS "CariAdi",
        x."Tutar", x."ParaBirimi", x."DuzenlemeTarihi", x."VadeTarihi", x."BankaAdi",
        x."Durum", x."Aciklama", (x."VadeTarihi" - CURRENT_DATE) AS "KalanGun"
        """;

    public async Task<(IReadOnlyList<CekSenetDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, string? yon, string? arama,
        DateTime? vadeBitis, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<CekSenetDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            yon = string.IsNullOrWhiteSpace(yon) ? null : yon.Trim(),
            arama = NormalizeArama(arama),
            vadeBitis = vadeBitis?.Date,
            lim,
            off
        };
        const string where =
            """
            FROM "CekSenet" x
            LEFT JOIN "Cari" c ON c."Id" = x."CariId"
            WHERE x."FirmaId" = @firmaId
              AND x."SubeId" = ANY(@subeler)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@yon::text IS NULL OR x."Yon" = @yon::text)
              AND (@vadeBitis::date IS NULL OR x."VadeTarihi" <= @vadeBitis::date)
              AND (@arama::text IS NULL OR x."BelgeNo" ILIKE @arama::text OR x."BankaAdi" ILIKE @arama::text
                   OR c."CariNo" ILIKE @arama::text OR c."AdSoyad" ILIKE @arama::text
                   OR c."FirmaAdi" ILIKE @arama::text OR c."Unvan" ILIKE @arama::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {where}", p, ct);
        var liste = await oturum.SorgulaAsync<CekSenetDto>(
            $"""
            SELECT {Secim} {where}
            ORDER BY x."VadeTarihi", x."Id"
            LIMIT @lim OFFSET @off
            """,
            p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<CekSenetDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<CekSenetDto>(
            $"""
            SELECT {Secim} FROM "CekSenet" x LEFT JOIN "Cari" c ON c."Id" = x."CariId"
            WHERE x."FirmaId" = @firmaId AND x."Id" = @id
            """,
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, CekSenetOlusturDto dto,
        string paraBirimi, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "CekSenetOlustur",
            (kapsam, iptal) => kapsam.SkalerAsync<int>(
                """
                INSERT INTO "CekSenet"
                ("FirmaId", "SubeId", "Tur", "Yon", "BelgeNo", "CariId", "Tutar", "ParaBirimi",
                 "DuzenlemeTarihi", "VadeTarihi", "BankaAdi", "Durum", "Aciklama", "OlusturanKullaniciId")
                VALUES
                (@firmaId, @subeId, @tur, @yon, @belgeNo, @cariId, @tutar, @pb,
                 COALESCE(@duzenleme::date, CURRENT_DATE), @vade::date, @banka, 'Beklemede', @aciklama, @kullaniciId)
                RETURNING "Id"
                """,
                new
                {
                    firmaId,
                    subeId,
                    tur = dto.Tur,
                    yon = dto.Yon,
                    belgeNo = dto.BelgeNo?.Trim() ?? string.Empty,
                    cariId = dto.CariId is > 0 ? dto.CariId : null,
                    tutar = dto.Tutar,
                    pb = paraBirimi,
                    duzenleme = dto.DuzenlemeTarihi?.Date,
                    vade = dto.VadeTarihi.Date,
                    banka = dto.BankaAdi?.Trim() ?? string.Empty,
                    aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                    kullaniciId
                },
                iptal),
            iptalToken: ct);
    }

    public Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "CekSenetDurum",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "CekSenet" SET "Durum" = @durum, "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id, durum },
                    iptal);
            },
            iptalToken: ct);
    }
}

/// <summary>Firma DB Sipariş / Emanet Dapper repository.</summary>
public sealed class SiparisEmanetRepository : FirmaDbRepositoryTemeli, ISiparisEmanetRepository
{
    public SiparisEmanetRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        $"""
        x."Id", x."SubeId", x."Tur", x."CariId", {TakipSql.CariAdi} AS "CariAdi",
        x."UrunAciklama", x."Gram", x."ToplamTutar", x."Kapora",
        (x."ToplamTutar" - x."Kapora") AS "Kalan",
        x."ParaBirimi", x."TeslimTarihi", x."Durum", x."Aciklama", x."OlusturmaTarihi"
        """;

    public async Task<(IReadOnlyList<SiparisEmanetDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? tur, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<SiparisEmanetDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            tur = string.IsNullOrWhiteSpace(tur) ? null : tur.Trim(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            arama = NormalizeArama(arama),
            lim,
            off
        };
        const string where =
            """
            FROM "SiparisEmanet" x
            JOIN "Cari" c ON c."Id" = x."CariId"
            WHERE x."FirmaId" = @firmaId
              AND x."SubeId" = ANY(@subeler)
              AND (@tur::text IS NULL OR x."Tur" = @tur::text)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@arama::text IS NULL OR x."UrunAciklama" ILIKE @arama::text
                   OR c."CariNo" ILIKE @arama::text OR c."AdSoyad" ILIKE @arama::text
                   OR c."FirmaAdi" ILIKE @arama::text OR c."Unvan" ILIKE @arama::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {where}", p, ct);
        var liste = await oturum.SorgulaAsync<SiparisEmanetDto>(
            $"""
            SELECT {Secim} {where}
            ORDER BY CASE x."Durum" WHEN 'Acik' THEN 0 ELSE 1 END, x."TeslimTarihi" NULLS LAST, x."Id" DESC
            LIMIT @lim OFFSET @off
            """,
            p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<SiparisEmanetDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<SiparisEmanetDto>(
            $"""
            SELECT {Secim} FROM "SiparisEmanet" x JOIN "Cari" c ON c."Id" = x."CariId"
            WHERE x."FirmaId" = @firmaId AND x."Id" = @id
            """,
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, SiparisEmanetOlusturDto dto,
        string paraBirimi, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "SiparisEmanetOlustur",
            (kapsam, iptal) => kapsam.SkalerAsync<int>(
                """
                INSERT INTO "SiparisEmanet"
                ("FirmaId", "SubeId", "Tur", "CariId", "UrunAciklama", "Gram", "ToplamTutar", "Kapora",
                 "ParaBirimi", "TeslimTarihi", "Durum", "Aciklama", "OlusturanKullaniciId")
                VALUES
                (@firmaId, @subeId, @tur, @cariId, @urun, @gram, @toplam, @kapora,
                 @pb, @teslim::date, 'Acik', @aciklama, @kullaniciId)
                RETURNING "Id"
                """,
                new
                {
                    firmaId,
                    subeId,
                    tur = dto.Tur,
                    cariId = dto.CariId,
                    urun = dto.UrunAciklama?.Trim() ?? string.Empty,
                    gram = dto.Gram,
                    toplam = dto.ToplamTutar,
                    kapora = dto.Kapora,
                    pb = paraBirimi,
                    teslim = dto.TeslimTarihi?.Date,
                    aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                    kullaniciId
                },
                iptal),
            iptalToken: ct);
    }

    public Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "SiparisEmanetDurum",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "SiparisEmanet" SET "Durum" = @durum, "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id, durum },
                    iptal);
            },
            iptalToken: ct);
    }
}

/// <summary>Firma DB Stok Sayımı Dapper repository.</summary>
public sealed class StokSayimRepository : FirmaDbRepositoryTemeli, IStokSayimRepository
{
    public StokSayimRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string ListeSecim =
        """
        s."Id", s."SubeId", sb."SubeAdi" AS "SubeAdi", s."SayimTarihi", s."Durum", s."Aciklama",
        (SELECT COUNT(*)::int FROM "StokSayimKalem" k WHERE k."SayimId" = s."Id") AS "KalemSayisi",
        (SELECT COUNT(*)::int FROM "StokSayimKalem" k
          WHERE k."SayimId" = s."Id" AND k."SayilanMiktar" IS NOT NULL
            AND k."SayilanMiktar" <> k."SistemMiktari") AS "FarkliKalemSayisi"
        """;

    public async Task<IReadOnlyList<StokSayimListeDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return Array.Empty<StokSayimListeDto>();
        await using var oturum = await OturumAcAsync(ct);
        var liste = await oturum.SorgulaAsync<StokSayimListeDto>(
            $"""
            SELECT {ListeSecim}
            FROM "StokSayim" s JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@subeler)
            ORDER BY s."SayimTarihi" DESC, s."Id" DESC
            LIMIT 200
            """,
            new { firmaId, subeler = subeIdleri.ToArray() }, ct);
        return liste.ToList();
    }

    public async Task<StokSayimDetayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var sayim = await oturum.TekVeyaVarsayilanAsync<StokSayimListeDto>(
            $"""
            SELECT {ListeSecim}
            FROM "StokSayim" s JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            WHERE s."FirmaId" = @firmaId AND s."Id" = @id
            """,
            new { firmaId, id }, ct);
        if (sayim is null) return null;
        var kalemler = await oturum.SorgulaAsync<StokSayimKalemDto>(
            """
            SELECT k."Id", k."UrunId", u."UrunNo", u."UrunAdi", k."SistemMiktari", k."SayilanMiktar",
                   CASE WHEN k."SayilanMiktar" IS NULL THEN NULL
                        ELSE k."SayilanMiktar" - k."SistemMiktari" END AS "Fark"
            FROM "StokSayimKalem" k JOIN "Urun" u ON u."Id" = k."UrunId"
            WHERE k."SayimId" = @id AND k."FirmaId" = @firmaId
            ORDER BY u."UrunAdi", k."Id"
            """,
            new { firmaId, id }, ct);
        return new StokSayimDetayDto { Sayim = sayim, Kalemler = kalemler.ToList() };
    }

    public Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, DateTime tarih, string aciklama,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "StokSayimOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "StokSayim" ("FirmaId", "SubeId", "SayimTarihi", "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES (@firmaId, @subeId, @tarih::date, 'Acik', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new { firmaId, subeId, tarih = tarih.Date, aciklama, kullaniciId },
                    iptal);
                await kapsam.YurutAsync(
                    """
                    INSERT INTO "StokSayimKalem" ("FirmaId", "SayimId", "UrunId", "SistemMiktari")
                    SELECT @firmaId, @id, s."UrunId", s."Miktar"
                    FROM "Stok" s
                    WHERE s."FirmaId" = @firmaId AND s."SubeId" = @subeId AND s."AktifMi" = TRUE
                    """,
                    new { firmaId, id, subeId },
                    iptal);
                return id;
            },
            iptalToken: ct);
    }

    public Task KalemleriGuncelleAsync(int firmaId, int sayimId, IReadOnlyList<StokSayimKalemGirisDto> kalemler,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "StokSayimKalemGuncelle",
            async (kapsam, iptal) =>
            {
                foreach (var k in kalemler)
                {
                    await kapsam.YurutAsync(
                        """
                        UPDATE "StokSayimKalem" SET "SayilanMiktar" = @sayilan
                        WHERE "SayimId" = @sayimId AND "UrunId" = @urunId AND "FirmaId" = @firmaId
                        """,
                        new { firmaId, sayimId, urunId = k.UrunId, sayilan = k.SayilanMiktar },
                        iptal);
                }
            },
            iptalToken: ct);
    }

    public Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "StokSayimDurum",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """
                    UPDATE "StokSayim" SET "Durum" = @durum,
                        "TamamlanmaTarihi" = CASE WHEN @durum = 'Tamamlandi' THEN NOW() ELSE "TamamlanmaTarihi" END
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { firmaId, id, durum },
                    iptal);
            },
            iptalToken: ct);
    }
}
