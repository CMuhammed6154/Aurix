using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB KVKK onay kayıtları Dapper repository.</summary>
public sealed class KvkkRepository : FirmaDbRepositoryTemeli, IKvkkRepository
{
    public KvkkRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Ad =
        """
        COALESCE(NULLIF(TRIM(c."KisaAdi"), ''), NULLIF(TRIM(c."AdSoyad"), ''), NULLIF(TRIM(c."FirmaAdi"), ''),
                 NULLIF(TRIM(c."Unvan"), ''), c."CariNo")
        """;

    private const string Secim =
        """
        k."Id", k."CariId", @@AD@@ AS "CariAdi", k."Tur", k."Durum", k."Kanal", k."OnayTarihi", k."GeriAlmaTarihi", k."Aciklama"
        """;

    public async Task<(IReadOnlyList<KvkkOnayDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, int? cariId, string? tur, string? durum, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId, cariId,
            tur = string.IsNullOrWhiteSpace(tur) ? null : tur.Trim(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            lim, off
        };
        const string from =
            """
            FROM "KvkkOnay" k INNER JOIN "Cari" c ON c."Id" = k."CariId"
            WHERE k."FirmaId" = @firmaId
              AND (@cariId::int IS NULL OR k."CariId" = @cariId::int)
              AND (@tur::text IS NULL OR k."Tur" = @tur::text)
              AND (@durum::text IS NULL OR k."Durum" = @durum::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {from}", p, ct);
        var liste = await oturum.SorgulaAsync<KvkkOnayDto>(
            $"SELECT {Secim.Replace("@@AD@@", Ad)} {from} ORDER BY k.\"Id\" DESC LIMIT @lim OFFSET @off", p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<IReadOnlyList<KvkkCariOzetDto>> CariOzetAsync(int firmaId, string? arama, int limit, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, _) = LimitOffsetNormalize(limit, 0);
        await using var oturum = await OturumAcAsync(ct);
        var l = await oturum.SorgulaAsync<KvkkCariOzetDto>(
            $"""
            SELECT c."Id" AS "CariId", {Ad} AS "CariAdi",
                   EXISTS (SELECT 1 FROM "KvkkOnay" k WHERE k."CariId" = c."Id" AND k."Tur" = 'AydinlatmaMetni' AND k."Durum" = 'Verildi') AS "AydinlatmaMetniVar",
                   EXISTS (SELECT 1 FROM "KvkkOnay" k WHERE k."CariId" = c."Id" AND k."Tur" = 'AcikRiza' AND k."Durum" = 'Verildi') AS "AcikRizaVar",
                   EXISTS (SELECT 1 FROM "KvkkOnay" k WHERE k."CariId" = c."Id" AND k."Tur" = 'TicariIleti' AND k."Durum" = 'Verildi') AS "TicariIletiVar"
            FROM "Cari" c
            WHERE c."FirmaId" = @firmaId AND c."AktifMi" = TRUE
              AND (@arama::text IS NULL OR c."CariNo" ILIKE @arama::text OR c."AdSoyad" ILIKE @arama::text
                   OR c."FirmaAdi" ILIKE @arama::text OR c."Unvan" ILIKE @arama::text OR c."KisaAdi" ILIKE @arama::text)
            ORDER BY "CariAdi" LIMIT @lim
            """,
            new { firmaId, arama = NormalizeArama(arama), lim }, ct);
        return l.ToList();
    }

    public async Task<KvkkOnayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<KvkkOnayDto>(
            $"""SELECT {Secim.Replace("@@AD@@", Ad)} FROM "KvkkOnay" k INNER JOIN "Cari" c ON c."Id" = k."CariId" WHERE k."FirmaId" = @firmaId AND k."Id" = @id""",
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(int firmaId, int kullaniciId, KvkkOnayOlusturDto dto, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KvkkOnayOlustur",
            (kapsam, iptal) => kapsam.SkalerAsync<int>(
                """
                INSERT INTO "KvkkOnay" ("FirmaId", "CariId", "Tur", "Durum", "Kanal", "OnayTarihi", "Aciklama", "KaydedenKullaniciId")
                VALUES (@firmaId, @cariId, @tur, 'Verildi', @kanal, COALESCE(@tarih::date, CURRENT_DATE), @aciklama, @kullaniciId)
                RETURNING "Id"
                """,
                new { firmaId, cariId = dto.CariId, tur = dto.Tur, kanal = dto.Kanal, tarih = dto.OnayTarihi?.Date,
                      aciklama = dto.Aciklama?.Trim() ?? string.Empty, kullaniciId }, iptal),
            iptalToken: ct);
    }

    public Task<bool> GeriAlAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KvkkOnayGeriAl",
            async (kapsam, iptal) =>
            {
                var n = await kapsam.YurutAsync(
                    """
                    UPDATE "KvkkOnay" SET "Durum" = 'GeriAlindi', "GeriAlmaTarihi" = CURRENT_DATE
                    WHERE "Id" = @id AND "FirmaId" = @firmaId AND "Durum" = 'Verildi'
                    """,
                    new { firmaId, id }, iptal);
                return n > 0;
            },
            iptalToken: ct);
    }
}
