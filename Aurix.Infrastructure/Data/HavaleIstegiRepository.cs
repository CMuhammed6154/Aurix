using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Havale İstekleri Dapper repository.</summary>
public sealed class HavaleIstegiRepository : FirmaDbRepositoryTemeli, IHavaleIstegiRepository
{
    public HavaleIstegiRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        """
        x."Id", x."SubeId", x."IstekNo", x."Yon", x."BankaHesapId", h."HesapAdi", h."ParaBirimi", x."CariId",
        COALESCE(NULLIF(TRIM(c."KisaAdi"), ''), NULLIF(TRIM(c."AdSoyad"), ''), NULLIF(TRIM(c."FirmaAdi"), ''),
                 NULLIF(TRIM(c."Unvan"), ''), c."CariNo") AS "CariAdi",
        x."Tutar", x."GonderenAlici", x."Durum", x."BankaHareketId", x."Aciklama", x."OlusturmaTarihi", x."SonuclanmaTarihi"
        """;

    private const string Birlesim =
        """
        FROM "HavaleIstegi" x
        INNER JOIN "BankaHesap" h ON h."Id" = x."BankaHesapId"
        LEFT JOIN "Cari" c ON c."Id" = x."CariId"
        """;

    public async Task<(IReadOnlyList<HavaleIstegiDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<HavaleIstegiDto>(), 0);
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
            WHERE x."FirmaId" = @firmaId AND x."SubeId" = ANY(@subeler)
              AND (@yon::text IS NULL OR x."Yon" = @yon::text)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@arama::text IS NULL OR x."IstekNo" ILIKE @arama::text OR x."GonderenAlici" ILIKE @arama::text
                   OR x."Aciklama" ILIKE @arama::text OR c."AdSoyad" ILIKE @arama::text OR c."FirmaAdi" ILIKE @arama::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {Birlesim} {where}", p, ct);
        var liste = await oturum.SorgulaAsync<HavaleIstegiDto>(
            $"SELECT {Secim} {Birlesim} {where} ORDER BY x.\"Id\" DESC LIMIT @lim OFFSET @off", p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<HavaleIstegiDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<HavaleIstegiDto>(
            $"""SELECT {Secim} {Birlesim} WHERE x."FirmaId" = @firmaId AND x."Id" = @id""", new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, HavaleIstegiOlusturDto dto, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "HavaleIstegiOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "HavaleIstegi"
                    ("FirmaId", "SubeId", "IstekNo", "Yon", "BankaHesapId", "CariId", "Tutar", "GonderenAlici",
                     "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES (@firmaId, @subeId, '', @yon, @hesap, @cariId, @tutar, @gonderen, 'Bekliyor', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new
                    {
                        firmaId, subeId, yon = dto.Yon, hesap = dto.BankaHesapId,
                        cariId = dto.CariId is > 0 ? dto.CariId : null, tutar = dto.Tutar,
                        gonderen = dto.GonderenAlici?.Trim() ?? string.Empty,
                        aciklama = dto.Aciklama?.Trim() ?? string.Empty, kullaniciId
                    },
                    iptal);
                await kapsam.YurutAsync(
                    """UPDATE "HavaleIstegi" SET "IstekNo" = 'HV' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""", new { id }, iptal);
                return id;
            },
            iptalToken: ct);
    }

    public Task<bool> SonuclandirAsync(
        int firmaId, int id, int kullaniciId, string yeniDurum, int? bankaHareketId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "HavaleIstegiSonuclandir",
            async (kapsam, iptal) =>
            {
                var n = await kapsam.YurutAsync(
                    """
                    UPDATE "HavaleIstegi"
                    SET "Durum" = @durum, "BankaHareketId" = @hareket, "SonuclandiranKullaniciId" = @kullaniciId,
                        "SonuclanmaTarihi" = NOW()
                    WHERE "Id" = @id AND "FirmaId" = @firmaId AND "Durum" = 'Bekliyor'
                    """,
                    new { firmaId, id, kullaniciId, durum = yeniDurum, hareket = bankaHareketId }, iptal);
                return n > 0;
            },
            iptalToken: ct);
    }
}
