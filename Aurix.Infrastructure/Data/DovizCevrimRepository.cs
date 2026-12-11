using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Döviz Alış-Satış (çevrim) Dapper repository.</summary>
public sealed class DovizCevrimRepository : FirmaDbRepositoryTemeli, IDovizCevrimRepository
{
    public DovizCevrimRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        """
        x."Id", x."SubeId", x."CevrimNo", x."Tarih", x."Yon", x."DovizParaBirimi", x."DovizTutar", x."Kur",
        x."TlTutar", x."DovizKasaId", x."TlKasaId", x."Durum", x."Aciklama"
        """;

    public async Task<(IReadOnlyList<DovizCevrimDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<DovizCevrimDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            yon = string.IsNullOrWhiteSpace(yon) ? null : yon.Trim(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            baslangic = baslangic?.Date,
            bitis = bitis?.Date,
            lim,
            off
        };
        const string from =
            """
            FROM "DovizCevrim" x
            WHERE x."FirmaId" = @firmaId AND x."SubeId" = ANY(@subeler)
              AND (@yon::text IS NULL OR x."Yon" = @yon::text)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@baslangic::date IS NULL OR x."Tarih" >= @baslangic::date)
              AND (@bitis::date IS NULL OR x."Tarih" <= @bitis::date)
            """;
        await using var oturum = await OturumAcAsync(ct);
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {from}", p, ct);
        var liste = await oturum.SorgulaAsync<DovizCevrimDto>(
            $"SELECT {Secim} {from} ORDER BY x.\"Tarih\" DESC, x.\"Id\" DESC LIMIT @lim OFFSET @off", p, ct);
        return (liste.ToList(), toplam);
    }

    public async Task<DovizCevrimDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<DovizCevrimDto>(
            $"""SELECT {Secim} FROM "DovizCevrim" x WHERE x."FirmaId" = @firmaId AND x."Id" = @id""",
            new { firmaId, id }, ct);
    }

    public Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, DovizCevrimOlusturDto dto, string dovizParaBirimi,
        decimal tlTutar, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "DovizCevrimOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "DovizCevrim"
                    ("FirmaId", "SubeId", "CevrimNo", "Tarih", "Yon", "DovizParaBirimi", "DovizTutar", "Kur", "TlTutar",
                     "DovizKasaId", "TlKasaId", "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES
                    (@firmaId, @subeId, '', COALESCE(@tarih::date, CURRENT_DATE), @yon, @pb, @dovizTutar, @kur, @tlTutar,
                     @dovizKasa, @tlKasa, 'Aktif', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new
                    {
                        firmaId,
                        subeId,
                        tarih = dto.Tarih?.Date,
                        yon = dto.Yon,
                        pb = dovizParaBirimi,
                        dovizTutar = dto.DovizTutar,
                        kur = dto.Kur,
                        tlTutar,
                        dovizKasa = dto.DovizKasaId,
                        tlKasa = dto.TlKasaId,
                        aciklama = dto.Aciklama?.Trim() ?? string.Empty,
                        kullaniciId
                    },
                    iptal);
                await kapsam.YurutAsync(
                    """UPDATE "DovizCevrim" SET "CevrimNo" = 'DC' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""",
                    new { id }, iptal);
                return id;
            },
            iptalToken: ct);
    }

    public Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "DovizCevrimIptal",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "DovizCevrim" SET "Durum" = 'Iptal', "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id }, iptal);
            },
            iptalToken: ct);
    }
}
