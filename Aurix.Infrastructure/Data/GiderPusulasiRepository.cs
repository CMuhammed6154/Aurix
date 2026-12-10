using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Gider Pusulası Dapper repository.</summary>
public sealed class GiderPusulasiRepository : FirmaDbRepositoryTemeli, IGiderPusulasiRepository
{
    public GiderPusulasiRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        """
        x."Id", x."SubeId", x."BelgeNo", x."Tarih", x."SahisAdi", x."TcKimlikNo", x."Adres", x."Telefon",
        x."MalHizmet", x."BrutTutar", x."StopajOrani", x."StopajTutari", x."NetTutar", x."ParaBirimi",
        x."KasaId", x."Durum", x."Aciklama", x."OlusturmaTarihi"
        """;

    public async Task<(IReadOnlyList<GiderPusulasiDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, string? arama,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<GiderPusulasiDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            arama = NormalizeArama(arama),
            baslangic = baslangic?.Date,
            bitis = bitis?.Date,
            lim,
            off
        };
        const string where =
            """
            FROM "GiderPusulasi" x
            WHERE x."FirmaId" = @firmaId
              AND x."SubeId" = ANY(@subeler)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@baslangic::date IS NULL OR x."Tarih" >= @baslangic::date)
              AND (@bitis::date IS NULL OR x."Tarih" <= @bitis::date)
              AND (@arama::text IS NULL OR x."BelgeNo" ILIKE @arama::text OR x."SahisAdi" ILIKE @arama::text
                   OR x."TcKimlikNo" ILIKE @arama::text OR x."MalHizmet" ILIKE @arama::text)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {where}", p, ct);
        var liste = await oturum.SorgulaAsync<GiderPusulasiDto>(
            $"""
            SELECT {Secim} {where}
            ORDER BY x."Tarih" DESC, x."Id" DESC
            LIMIT @lim OFFSET @off
            """,
            p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<GiderPusulasiDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<GiderPusulasiDto>(
            $"""SELECT {Secim} FROM "GiderPusulasi" x WHERE x."FirmaId" = @firmaId AND x."Id" = @id""",
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, GiderPusulasiOlusturDto dto, string paraBirimi,
        decimal stopajTutari, decimal netTutar, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "GiderPusulasiOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "GiderPusulasi"
                    ("FirmaId", "SubeId", "BelgeNo", "Tarih", "SahisAdi", "TcKimlikNo", "Adres", "Telefon",
                     "MalHizmet", "BrutTutar", "StopajOrani", "StopajTutari", "NetTutar", "ParaBirimi",
                     "KasaId", "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES
                    (@firmaId, @subeId, '', COALESCE(@tarih::date, CURRENT_DATE), @sahis, @tc, @adres, @telefon,
                     @malHizmet, @brut, @oran, @stopaj, @net, @pb,
                     @kasaId, 'Aktif', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new
                    {
                        firmaId,
                        subeId,
                        tarih = dto.Tarih?.Date,
                        sahis = dto.SahisAdi.Trim(),
                        tc = dto.TcKimlikNo.Trim(),
                        adres = dto.Adres?.Trim() ?? string.Empty,
                        telefon = dto.Telefon?.Trim() ?? string.Empty,
                        malHizmet = dto.MalHizmet.Trim(),
                        brut = dto.BrutTutar,
                        oran = dto.StopajOrani,
                        stopaj = stopajTutari,
                        net = netTutar,
                        pb = paraBirimi,
                        kasaId = dto.KasaId is > 0 ? dto.KasaId : null,
                        aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                        kullaniciId
                    },
                    iptal);
                await kapsam.YurutAsync(
                    """UPDATE "GiderPusulasi" SET "BelgeNo" = 'GP' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""",
                    new { id },
                    iptal);
                return id;
            },
            iptalToken: ct);
    }

    public Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "GiderPusulasiIptal",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "GiderPusulasi" SET "Durum" = 'Iptal', "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id },
                    iptal);
            },
            iptalToken: ct);
    }
}
