using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Gün Sonu (kasa kapanışı) Dapper repository.</summary>
public sealed class GunSonuRepository : FirmaDbRepositoryTemeli, IGunSonuRepository
{
    public GunSonuRepository(IFirmaDbBaglantiFabrikasi f, IFirmaDbTransactionServisi t) : base(f, t) { }

    private static readonly string[] GirisTipleri =
    [
        KasaHareketTipleri.Tahsilat, KasaHareketTipleri.KasaGirisi, KasaHareketTipleri.TransferGirisi,
        KasaHareketTipleri.IadeOdeme, KasaHareketTipleri.AcilisBakiyesi, KasaHareketTipleri.Duzeltme
    ];

    public async Task<IReadOnlyList<GunSonuKasaDto>> OnizlemeAsync(
        int firmaId, int subeId, DateTime tarih, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var gun = tarih.Date;
        var l = await oturum.SorgulaAsync<GunSonuKasaDto>(
            """
            SELECT k."Id" AS "KasaId", k."KasaAdi", k."ParaBirimi",
                   COALESCE((SELECT h."SonrakiBakiye" FROM "KasaHareket" h
                             WHERE h."KasaId" = k."Id" AND h."HareketTarihi" < @sonra
                             ORDER BY h."HareketTarihi" DESC, h."Id" DESC LIMIT 1), 0) AS "SistemBakiye",
                   COALESCE((SELECT SUM(h."Tutar") FROM "KasaHareket" h
                             WHERE h."KasaId" = k."Id" AND h."HareketTarihi" >= @gun AND h."HareketTarihi" < @sonra
                               AND h."HareketTipi" = ANY(@giris)), 0) AS "Giris",
                   COALESCE((SELECT SUM(h."Tutar") FROM "KasaHareket" h
                             WHERE h."KasaId" = k."Id" AND h."HareketTarihi" >= @gun AND h."HareketTarihi" < @sonra
                               AND NOT (h."HareketTipi" = ANY(@giris))), 0) AS "Cikis"
            FROM "Kasa" k
            WHERE k."FirmaId" = @firmaId AND k."SubeId" = @subeId AND k."AktifMi" = TRUE
            ORDER BY k."KasaAdi"
            """,
            new { firmaId, subeId, gun, sonra = gun.AddDays(1), giris = GirisTipleri }, ct);
        var liste = l.ToList();
        foreach (var s in liste) s.AcilisBakiye = s.SistemBakiye - s.Giris + s.Cikis;
        return liste;
    }

    public async Task<bool> VarMiAsync(int firmaId, int subeId, DateTime tarih, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """SELECT EXISTS (SELECT 1 FROM "GunSonu" WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId AND "Tarih" = @tarih::date)""",
            new { firmaId, subeId, tarih = tarih.Date }, ct);
    }

    public Task<int> KaydetAsync(
        int firmaId, int subeId, int kullaniciId, DateTime tarih, string aciklama,
        IReadOnlyList<GunSonuKasaDto> satirlar, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            "GunSonuKaydet",
            async (kapsam, iptal) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "GunSonu" ("FirmaId", "SubeId", "Tarih", "Durum", "Aciklama", "KapatanKullaniciId")
                    VALUES (@firmaId, @subeId, @tarih::date, 'Kapali', @aciklama, @kullaniciId) RETURNING "Id"
                    """,
                    new { firmaId, subeId, tarih = tarih.Date, aciklama, kullaniciId }, iptal);
                foreach (var s in satirlar)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "GunSonuKasa"
                        ("FirmaId", "GunSonuId", "KasaId", "ParaBirimi", "AcilisBakiye", "Giris", "Cikis",
                         "SistemBakiye", "SayilanTutar", "Fark")
                        VALUES (@firmaId, @id, @kasaId, @pb, @acilis, @giris, @cikis, @sistem, @sayilan, @fark)
                        """,
                        new
                        {
                            firmaId, id, kasaId = s.KasaId, pb = s.ParaBirimi, acilis = s.AcilisBakiye, giris = s.Giris,
                            cikis = s.Cikis, sistem = s.SistemBakiye, sayilan = s.SayilanTutar ?? s.SistemBakiye,
                            fark = s.Fark ?? 0m
                        },
                        iptal);
                }

                return id;
            },
            iptalToken: ct);
    }

    public async Task<IReadOnlyList<GunSonuDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime? baslangic, DateTime? bitis, int limit, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeIdleri.Count == 0) return Array.Empty<GunSonuDto>();
        var (lim, _) = LimitOffsetNormalize(limit, 0);
        await using var oturum = await OturumAcAsync(ct);
        var l = await oturum.SorgulaAsync<GunSonuDto>(
            """
            SELECT g."Id", g."SubeId", g."Tarih", g."Durum", g."Aciklama", g."KapanisTarihi", g."KapatanKullaniciId"
            FROM "GunSonu" g
            WHERE g."FirmaId" = @firmaId AND g."SubeId" = ANY(@subeler)
              AND (@baslangic::date IS NULL OR g."Tarih" >= @baslangic::date)
              AND (@bitis::date IS NULL OR g."Tarih" <= @bitis::date)
            ORDER BY g."Tarih" DESC, g."Id" DESC LIMIT @lim
            """,
            new { firmaId, subeler = subeIdleri.ToArray(), baslangic = baslangic?.Date, bitis = bitis?.Date, lim }, ct);
        return l.ToList();
    }

    public async Task<GunSonuDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        var g = await oturum.TekVeyaVarsayilanAsync<GunSonuDto>(
            """
            SELECT "Id", "SubeId", "Tarih", "Durum", "Aciklama", "KapanisTarihi", "KapatanKullaniciId"
            FROM "GunSonu" WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id }, ct);
        if (g is null) return null;
        g.Kasalar = (await oturum.SorgulaAsync<GunSonuKasaDto>(
            """
            SELECT s."KasaId", k."KasaAdi", s."ParaBirimi", s."AcilisBakiye", s."Giris", s."Cikis",
                   s."SistemBakiye", s."SayilanTutar", s."Fark"
            FROM "GunSonuKasa" s INNER JOIN "Kasa" k ON k."Id" = s."KasaId"
            WHERE s."GunSonuId" = @id AND s."FirmaId" = @firmaId ORDER BY k."KasaAdi"
            """,
            new { firmaId, id }, ct)).ToList();
        return g;
    }
}
