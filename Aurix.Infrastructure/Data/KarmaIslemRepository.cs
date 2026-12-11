using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Karma tahsilat/ödeme Dapper repository.</summary>
public sealed class KarmaIslemRepository : FirmaDbRepositoryTemeli, IKarmaIslemRepository
{
    public KarmaIslemRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private const string Secim =
        """
        x."Id", x."SubeId", x."IslemNo", x."Tarih", x."CariId",
        COALESCE(NULLIF(TRIM(c."KisaAdi"), ''), NULLIF(TRIM(c."AdSoyad"), ''), NULLIF(TRIM(c."FirmaAdi"), ''),
                 NULLIF(TRIM(c."Unvan"), ''), c."CariNo") AS "CariAdi",
        x."Yon", x."Durum", x."Aciklama"
        """;

    private const string Birlesim =
        """
        FROM "KarmaIslem" x
        INNER JOIN "Cari" c ON c."Id" = x."CariId"
        """;

    private async Task SatirlariDoldurAsync(IReadOnlyList<KarmaIslemDto> liste, int firmaId, CancellationToken ct)
    {
        if (liste.Count == 0) return;
        await using var oturum = await OturumAcAsync(ct);
        var satirlar = (await oturum.SorgulaAsync<KarmaSatirSatiri>(
            """
            SELECT s."KarmaIslemId", s."Id", s."KasaId", k."KasaAdi", s."ParaBirimi", s."Tutar"
            FROM "KarmaIslemSatir" s INNER JOIN "Kasa" k ON k."Id" = s."KasaId"
            WHERE s."FirmaId" = @firmaId AND s."KarmaIslemId" = ANY(@idler)
            ORDER BY s."Id"
            """,
            new { firmaId, idler = liste.Select(l => l.Id).ToArray() }, ct)).ToList();
        foreach (var l in liste)
        {
            l.Satirlar = satirlar.Where(s => s.KarmaIslemId == l.Id)
                .Select(s => new KarmaIslemSatirDto
                {
                    Id = s.Id, KasaId = s.KasaId, KasaAdi = s.KasaAdi, ParaBirimi = s.ParaBirimi, Tutar = s.Tutar
                }).ToList();
        }
    }

    private sealed class KarmaSatirSatiri
    {
        public int KarmaIslemId { get; set; }
        public int Id { get; set; }
        public int KasaId { get; set; }
        public string? KasaAdi { get; set; }
        public string ParaBirimi { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
    }

    public async Task<(IReadOnlyList<KarmaIslemDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, int? cariId,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return (Array.Empty<KarmaIslemDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var p = new
        {
            firmaId,
            subeler = subeIdleri.ToArray(),
            yon = string.IsNullOrWhiteSpace(yon) ? null : yon.Trim(),
            durum = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim(),
            cariId,
            baslangic = baslangic?.Date,
            bitis = bitis?.Date,
            lim,
            off
        };
        const string where =
            """
            WHERE x."FirmaId" = @firmaId AND x."SubeId" = ANY(@subeler)
              AND (@yon::text IS NULL OR x."Yon" = @yon::text)
              AND (@durum::text IS NULL OR x."Durum" = @durum::text)
              AND (@cariId::int IS NULL OR x."CariId" = @cariId::int)
              AND (@baslangic::date IS NULL OR x."Tarih" >= @baslangic::date)
              AND (@bitis::date IS NULL OR x."Tarih" <= @bitis::date)
            """;
        List<KarmaIslemDto> liste;
        int toplam;
        await using (var oturum = await OturumAcAsync(ct))
        {
            toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int {Birlesim} {where}", p, ct);
            liste = (await oturum.SorgulaAsync<KarmaIslemDto>(
                $"SELECT {Secim} {Birlesim} {where} ORDER BY x.\"Tarih\" DESC, x.\"Id\" DESC LIMIT @lim OFFSET @off", p, ct)).ToList();
        }

        await SatirlariDoldurAsync(liste, firmaId, ct);
        return (liste, toplam);
    }

    public async Task<KarmaIslemDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        KarmaIslemDto? k;
        await using (var oturum = await OturumAcAsync(ct))
        {
            k = await oturum.TekVeyaVarsayilanAsync<KarmaIslemDto>(
                $"""SELECT {Secim} {Birlesim} WHERE x."FirmaId" = @firmaId AND x."Id" = @id""", new { firmaId, id }, ct);
        }

        if (k is not null) await SatirlariDoldurAsync(new[] { k }, firmaId, ct);
        return k;
    }

    public Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, KarmaIslemOlusturDto dto,
        IReadOnlyList<KarmaIslemSatirKayit> satirlar, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KarmaIslemOlustur",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "KarmaIslem"
                    ("FirmaId", "SubeId", "IslemNo", "Tarih", "CariId", "Yon", "Durum", "Aciklama", "OlusturanKullaniciId")
                    VALUES (@firmaId, @subeId, '', COALESCE(@tarih::date, CURRENT_DATE), @cariId, @yon, 'Aktif', @aciklama, @kullaniciId)
                    RETURNING "Id"
                    """,
                    new { firmaId, subeId, tarih = dto.Tarih?.Date, cariId = dto.CariId, yon = dto.Yon,
                          aciklama = dto.Aciklama?.Trim() ?? string.Empty, kullaniciId },
                    iptal);
                await kapsam.YurutAsync(
                    """UPDATE "KarmaIslem" SET "IslemNo" = 'KR' || LPAD("Id"::text, 6, '0') WHERE "Id" = @id""", new { id }, iptal);
                foreach (var s in satirlar)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "KarmaIslemSatir" ("FirmaId", "KarmaIslemId", "KasaId", "ParaBirimi", "Tutar")
                        VALUES (@firmaId, @id, @kasaId, @pb, @tutar)
                        """,
                        new { firmaId, id, kasaId = s.KasaId, pb = s.ParaBirimi, tutar = s.Tutar }, iptal);
                }

                return id;
            },
            iptalToken: ct);
    }

    public Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "KarmaIslemIptal",
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """UPDATE "KarmaIslem" SET "Durum" = 'Iptal', "GuncellemeTarihi" = NOW() WHERE "Id" = @id AND "FirmaId" = @firmaId""",
                    new { firmaId, id }, iptal);
            },
            iptalToken: ct);
    }
}
