using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Konsinye Dapper repository (FirmaId + SubeId).</summary>
public sealed class KonsinyeRepository : FirmaDbRepositoryTemeli, IKonsinyeRepository
{
    public KonsinyeRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string ListeSecim =
        """
        k."Id", k."SubeId", sb."SubeAdi", k."KonsinyeNo", k."Yon", k."CariId",
        COALESCE(NULLIF(TRIM(c."KisaAdi"), ''),
                 NULLIF(TRIM(c."AdSoyad"), ''),
                 NULLIF(TRIM(c."FirmaAdi"), ''),
                 NULLIF(TRIM(c."Unvan"), ''),
                 c."CariNo") AS "CariAdi",
        k."Tarih", k."VadeTarihi", k."Durum", k."Aciklama",
        (SELECT COUNT(*)::int FROM "KonsinyeKalem" x WHERE x."KonsinyeId" = k."Id") AS "KalemSayisi",
        COALESCE((SELECT SUM(x."Miktar") FROM "KonsinyeKalem" x WHERE x."KonsinyeId" = k."Id"), 0) AS "ToplamMiktar",
        COALESCE((SELECT SUM(x."SatilanMiktar") FROM "KonsinyeKalem" x WHERE x."KonsinyeId" = k."Id"), 0) AS "SatilanMiktar",
        COALESCE((SELECT SUM(x."IadeMiktar") FROM "KonsinyeKalem" x WHERE x."KonsinyeId" = k."Id"), 0) AS "IadeMiktar",
        COALESCE((SELECT SUM(x."Miktar" - x."SatilanMiktar" - x."IadeMiktar")
                  FROM "KonsinyeKalem" x WHERE x."KonsinyeId" = k."Id"), 0) AS "KalanMiktar"
        """;

    private const string Birlesim =
        """
        FROM "Konsinye" k
        INNER JOIN "Cari" c ON c."Id" = k."CariId" AND c."FirmaId" = k."FirmaId"
        LEFT JOIN "Subeler" sb ON sb."Id" = k."SubeId"
        """;

    public async Task<(IReadOnlyList<KonsinyeListeDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<KonsinyeListeDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            yon = string.IsNullOrWhiteSpace(yon) ? null : yon.Trim(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            arama = NormalizeArama(arama),
            lim,
            off
        };
        const string where =
            """
            WHERE k."FirmaId" = @firmaId
              AND k."SubeId" = ANY(@subeler)
              AND (@yon::text IS NULL OR k."Yon" = @yon::text)
              AND (@durum::text IS NULL OR k."Durum" = @durum::text)
              AND (@arama::text IS NULL
                   OR k."KonsinyeNo" ILIKE @arama::text
                   OR k."Aciklama" ILIKE @arama::text
                   OR c."CariNo" ILIKE @arama::text
                   OR c."AdSoyad" ILIKE @arama::text
                   OR c."FirmaAdi" ILIKE @arama::text
                   OR c."Unvan" ILIKE @arama::text
                   OR c."KisaAdi" ILIKE @arama::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {Birlesim} {where}", p, ct);
        var liste = await oturum.SorgulaAsync<KonsinyeListeDto>(
            $"""
            SELECT {ListeSecim} {Birlesim} {where}
            ORDER BY k."Tarih" DESC, k."Id" DESC
            LIMIT @lim OFFSET @off
            """,
            p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<KonsinyeDetayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var baslik = await oturum.TekVeyaVarsayilanAsync<KonsinyeListeDto>(
            $"""SELECT {ListeSecim} {Birlesim} WHERE k."FirmaId" = @firmaId AND k."Id" = @id""",
            new { firmaId, id }, ct);
        if (baslik is null) return null;
        var kalemler = await oturum.SorgulaAsync<KonsinyeKalemDto>(
            """
            SELECT x."Id", x."UrunId", u."UrunNo", u."UrunAdi", x."Miktar", x."SatilanMiktar", x."IadeMiktar",
                   (x."Miktar" - x."SatilanMiktar" - x."IadeMiktar") AS "KalanMiktar",
                   x."BirimGram", x."BirimHasGram"
            FROM "KonsinyeKalem" x
            INNER JOIN "Urun" u ON u."Id" = x."UrunId" AND u."FirmaId" = x."FirmaId"
            WHERE x."KonsinyeId" = @id AND x."FirmaId" = @firmaId
            ORDER BY x."Id"
            """,
            new { firmaId, id }, ct);
        return new KonsinyeDetayDto { Konsinye = baslik, Kalemler = kalemler.ToList() };
    }

    public Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, KonsinyeOlusturDto dto,
        IReadOnlyList<KonsinyeKalemKayit> kalemler, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KonsinyeOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Konsinye"
                    ("FirmaId", "SubeId", "KonsinyeNo", "Yon", "CariId", "Tarih", "VadeTarihi", "Durum",
                     "Aciklama", "OlusturanKullaniciId")
                    VALUES
                    (@firmaId, @subeId, '', @yon, @cariId, COALESCE(@tarih::date, CURRENT_DATE), @vade::date, 'Acik',
                     @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new
                    {
                        firmaId,
                        subeId,
                        yon = dto.Yon,
                        cariId = dto.CariId,
                        tarih = dto.Tarih?.Date,
                        vade = dto.VadeTarihi?.Date,
                        aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                        kullaniciId
                    },
                    iptal);

                await kapsam.YurutAsync(
                    """UPDATE "Konsinye" SET "KonsinyeNo" = 'KN' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""",
                    new { id },
                    iptal);

                foreach (var k in kalemler)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "KonsinyeKalem"
                        ("FirmaId", "KonsinyeId", "UrunId", "Miktar", "BirimGram", "BirimHasGram")
                        VALUES (@firmaId, @id, @urunId, @miktar, @birimGram, @birimHasGram)
                        """,
                        new
                        {
                            firmaId,
                            id,
                            urunId = k.UrunId,
                            miktar = k.Miktar,
                            birimGram = k.BirimGram,
                            birimHasGram = k.BirimHasGram
                        },
                        iptal);
                }

                return id;
            },
            iptalToken: ct);
    }

    public Task<bool> KalemIslemUygulaAsync(
        int firmaId, int konsinyeId, int kalemId, bool iadeMi, decimal miktar, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var sutun = iadeMi ? "IadeMiktar" : "SatilanMiktar";
        return CalistirIslemAsync(
            iadeMi ? "KonsinyeIade" : "KonsinyeSatis",
            async (kapsam, iptal) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    $"""
                    UPDATE "KonsinyeKalem" SET "{sutun}" = "{sutun}" + @miktar
                    WHERE "Id" = @kalemId AND "KonsinyeId" = @konsinyeId AND "FirmaId" = @firmaId
                      AND "SatilanMiktar" + "IadeMiktar" + @miktar <= "Miktar"
                      AND EXISTS (SELECT 1 FROM "Konsinye" k
                                  WHERE k."Id" = @konsinyeId AND k."FirmaId" = @firmaId
                                    AND k."Durum" IN ('Acik', 'KismiKapali'))
                    """,
                    new { firmaId, konsinyeId, kalemId, miktar },
                    iptal);
                if (etkilenen == 0) return false;

                await kapsam.YurutAsync(
                    """
                    UPDATE "Konsinye" k SET
                        "Durum" = CASE
                            WHEN NOT EXISTS (SELECT 1 FROM "KonsinyeKalem" x
                                             WHERE x."KonsinyeId" = k."Id"
                                               AND x."SatilanMiktar" + x."IadeMiktar" < x."Miktar") THEN 'Kapali'
                            WHEN EXISTS (SELECT 1 FROM "KonsinyeKalem" x
                                         WHERE x."KonsinyeId" = k."Id"
                                           AND x."SatilanMiktar" + x."IadeMiktar" > 0) THEN 'KismiKapali'
                            ELSE 'Acik' END,
                        "GuncellemeTarihi" = NOW()
                    WHERE k."Id" = @konsinyeId AND k."FirmaId" = @firmaId AND k."Durum" <> 'Iptal'
                    """,
                    new { firmaId, konsinyeId },
                    iptal);
                return true;
            },
            iptalToken: ct);
    }

    public Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KonsinyeIptal",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """
                    UPDATE "Konsinye" SET "Durum" = 'Iptal', "GuncellemeTarihi" = NOW()
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { firmaId, id },
                    iptal);
            },
            iptalToken: ct);
    }
}
