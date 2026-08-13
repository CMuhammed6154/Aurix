using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class KasaRepository : FirmaDbRepositoryTemeli, IKasaRepository
{
    private const string IslemKasaOlustur = "KasaOlustur";
    private const string IslemKasaGuncelle = "KasaGuncelle";
    private const string IslemKasaHareket = "KasaHareketUygula";
    private const string IslemKasaTransfer = "KasaTransfer";

    public KasaRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<KasaListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        int? subeId = null,
        string? paraBirimi = null,
        bool? aktifMi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = yetkiliSubeIdleri?.Where(id => id > 0).Distinct().ToArray() ?? [];
        if (yetkili.Length == 0)
        {
            return (Array.Empty<KasaListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var pb = string.IsNullOrWhiteSpace(paraBirimi) ? null : paraBirimi.Trim().ToUpperInvariant();

        await using var oturum = await OturumAcAsync(iptalToken);
        const string where =
            """
            WHERE k."FirmaId" = @firmaId
              AND k."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR k."SubeId" = @subeId)
              AND (@paraBirimi IS NULL OR k."ParaBirimi" = @paraBirimi)
              AND (@aktifMi IS NULL OR k."AktifMi" = @aktifMi)
              AND (@arama IS NULL OR k."KasaAdi" ILIKE @arama OR k."KasaKodu" ILIKE @arama)
            """;
        var p = new { firmaId, yetkili, subeId, paraBirimi = pb, aktifMi, arama = aramaMetin, limit = lim, offset = off };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"Kasa\" k {where}", p, iptalToken);
        var liste = await oturum.SorgulaAsync<KasaListeSatir>(
            $"""
            SELECT k."Id", k."SubeId", s."SubeAdi", k."KasaAdi", k."KasaKodu",
                   k."ParaBirimi", k."Bakiye", k."AktifMi"
            FROM "Kasa" k
            LEFT JOIN "Subeler" s ON s."Id" = k."SubeId"
            {where}
            ORDER BY s."SubeAdi", k."KasaAdi"
            LIMIT @limit OFFSET @offset
            """,
            p,
            iptalToken);
        return (liste.ToList(), toplam);
    }

    public async Task<KasaDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<KasaDetaySatir>(
            """
            SELECT k."Id", k."FirmaId", k."SubeId", s."SubeAdi",
                   k."KasaAdi", k."KasaKodu", k."ParaBirimi", k."Aciklama",
                   k."Bakiye", k."AktifMi", k."OlusturmaTarihi", k."GuncellemeTarihi"
            FROM "Kasa" k
            LEFT JOIN "Subeler" s ON s."Id" = k."SubeId"
            WHERE k."Id" = @id AND k."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<Kasa?> GetirEntityAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<Kasa>(
            """
            SELECT "Id", "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Kasa"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<IReadOnlyList<Kasa>> GetirByIdsAsync(
        int firmaId,
        IReadOnlyList<int> ids,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (ids is null || ids.Count == 0)
        {
            return Array.Empty<Kasa>();
        }

        var benzersiz = ids.Where(i => i > 0).Distinct().ToArray();
        if (benzersiz.Length == 0)
        {
            return Array.Empty<Kasa>();
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Kasa>(
            """
            SELECT "Id", "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Kasa"
            WHERE "FirmaId" = @firmaId AND "Id" = ANY(@ids)
            """,
            new { firmaId, ids = benzersiz },
            iptalToken);
    }

    public Task<int> OlusturAsync(Kasa kasa, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kasa);
        FirmaIdDogrula(kasa.FirmaId);
        return CalistirIslemAsync(
            IslemKasaOlustur,
            async (kapsam, ct) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Kasa"
                    (
                        "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                        "Aciklama", "Bakiye", "AktifMi",
                        "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @SubeId, @KasaAdi, @KasaKodu, @ParaBirimi,
                        @Aciklama, @Bakiye, @AktifMi,
                        @OlusturanKullaniciId, @OlusturmaTarihi
                    )
                    RETURNING "Id"
                    """,
                    kasa,
                    ct);
                kasa.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Kasa kasa, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kasa);
        FirmaIdDogrula(kasa.FirmaId);
        return CalistirIslemAsync(
            IslemKasaGuncelle,
            async (kapsam, ct) =>
            {
                var n = await kapsam.YurutAsync(
                    """
                    UPDATE "Kasa" SET
                        "KasaAdi" = @KasaAdi,
                        "KasaKodu" = @KasaKodu,
                        "Aciklama" = @Aciklama,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    kasa,
                    ct);
                return n > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> KodVarMiAsync(
        int firmaId, int subeId, string kasaKodu, int? haricId = null, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Kasa"
            WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId
              AND UPPER("KasaKodu") = UPPER(@kasaKodu)
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, subeId, kasaKodu, haricId },
            iptalToken);
        return adet > 0;
    }

    public async Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default)
    {
        if (subeId <= 0) return false;
        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Subeler" WHERE "Id" = @subeId AND "AktifMi" = TRUE""",
            new { subeId },
            iptalToken);
        return adet > 0;
    }

    public async Task<(IReadOnlyList<KasaHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? kasaId = null,
        int? subeId = null,
        string? hareketTipi = null,
        int? cariId = null,
        string? paraBirimi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = yetkiliSubeIdleri?.Where(id => id > 0).Distinct().ToArray() ?? [];
        if (yetkili.Length == 0)
        {
            return (Array.Empty<KasaHareketListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();
        var pb = string.IsNullOrWhiteSpace(paraBirimi) ? null : paraBirimi.Trim().ToUpperInvariant();

        await using var oturum = await OturumAcAsync(iptalToken);
        const string where =
            """
            WHERE h."FirmaId" = @firmaId
              AND h."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@kasaId IS NULL OR h."KasaId" = @kasaId)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@paraBirimi IS NULL OR h."ParaBirimi" = @paraBirimi)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
            """;
        var p = new
        {
            firmaId, yetkili, subeId, kasaId, hareketTipi = tip, cariId, paraBirimi = pb,
            baslangicTarihi, bitisTarihi, limit = lim, offset = off
        };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"KasaHareket\" h {where}", p, iptalToken);
        var liste = await oturum.SorgulaAsync<KasaHareketListeSatir>(
            $"""
            SELECT h."Id", h."KasaId", k."KasaAdi", h."SubeId", s."SubeAdi",
                   h."HareketTipi", h."Tutar", h."ParaBirimi",
                   h."OncekiBakiye", h."SonrakiBakiye",
                   h."CariId", c."Unvan" AS "CariAdi",
                   h."KaynakTipi", h."KaynakId", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama", h."OlusturanKullaniciId"
            FROM "KasaHareket" h
            INNER JOIN "Kasa" k ON k."Id" = h."KasaId"
            LEFT JOIN "Subeler" s ON s."Id" = h."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = h."CariId"
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            p,
            iptalToken);
        return (liste.ToList(), toplam);
    }

    public async Task<KasaHareketDetaySatir?> HareketGetirAsync(
        int firmaId, int hareketId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (hareketId <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<KasaHareketDetaySatir>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", s."SubeAdi",
                   h."KasaId", k."KasaAdi", h."HareketTipi", h."Tutar", h."ParaBirimi",
                   h."OncekiBakiye", h."SonrakiBakiye",
                   h."CariId", c."Unvan" AS "CariAdi",
                   h."KaynakTipi", h."KaynakId", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi"
            FROM "KasaHareket" h
            INNER JOIN "Kasa" k ON k."Id" = h."KasaId"
            LEFT JOIN "Subeler" s ON s."Id" = h."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = h."CariId"
            WHERE h."Id" = @hareketId AND h."FirmaId" = @firmaId
            """,
            new { hareketId, firmaId },
            iptalToken);
    }

    public Task<int> HareketUygulaAsync(KasaHareket hareket, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hareket);
        FirmaIdDogrula(hareket.FirmaId);
        return CalistirIslemAsync(
            IslemKasaHareket,
            async (kapsam, ct) => await HareketUygulaKapsamAsync(kapsam, hareket, ct),
            iptalToken: iptalToken);
    }

    public Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        KasaHareket cikis,
        KasaHareket giris,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cikis);
        ArgumentNullException.ThrowIfNull(giris);
        FirmaIdDogrula(cikis.FirmaId);
        return CalistirIslemAsync(
            IslemKasaTransfer,
            async (kapsam, ct) =>
            {
                var ilk = Math.Min(cikis.KasaId, giris.KasaId);
                var ikinci = Math.Max(cikis.KasaId, giris.KasaId);
                await KasaKilitleAsync(kapsam, cikis.FirmaId, ilk, ct);
                await KasaKilitleAsync(kapsam, cikis.FirmaId, ikinci, ct);

                var cikisId = await HareketUygulaKapsamAsync(kapsam, cikis, ct);
                var girisId = await HareketUygulaKapsamAsync(kapsam, giris, ct);
                await IlgiliBaglaAsync(kapsam, cikisId, girisId, cikis.FirmaId, ct);
                await IlgiliBaglaAsync(kapsam, girisId, cikisId, giris.FirmaId, ct);
                return (cikisId, girisId);
            },
            iptalToken: iptalToken);
    }

    private static async Task KasaKilitleAsync(IFirmaDbIslemKapsami kapsam, int firmaId, int kasaId, CancellationToken ct)
    {
        await kapsam.TekVeyaVarsayilanAsync<Kasa>(
            """
            SELECT "Id", "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Kasa"
            WHERE "Id" = @kasaId AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { kasaId, firmaId },
            ct);
    }

    private static async Task IlgiliBaglaAsync(
        IFirmaDbIslemKapsami kapsam, int hareketId, int ilgiliId, int firmaId, CancellationToken ct)
    {
        await kapsam.YurutAsync(
            """
            UPDATE "KasaHareket" SET "IlgiliHareketId" = @ilgiliId
            WHERE "Id" = @hareketId AND "FirmaId" = @firmaId
            """,
            new { hareketId, ilgiliId, firmaId },
            ct);
    }

    private static async Task<int> HareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam, KasaHareket hareket, CancellationToken ct)
    {
        var kasa = await kapsam.TekVeyaVarsayilanAsync<Kasa>(
            """
            SELECT "Id", "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Kasa"
            WHERE "Id" = @kasaId AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { kasaId = hareket.KasaId, firmaId = hareket.FirmaId },
            ct) ?? throw new InvalidOperationException("Kasa bulunamadı.");

        if (!kasa.AktifMi)
        {
            throw new InvalidOperationException("Pasif kasaya hareket yapılamaz.");
        }

        if (kasa.SubeId != hareket.SubeId)
        {
            throw new InvalidOperationException("Kasa şube bilgisi uyuşmuyor.");
        }

        KasaHareketKurallari_ParaEsles(kasa.ParaBirimi, hareket.ParaBirimi);

        var onceki = kasa.Bakiye;
        kasa.HareketUygula(hareket.HareketTipi, hareket.Tutar, hareket.OlusturanKullaniciId);
        hareket.BakiyeAnliklariniAta(onceki, kasa.Bakiye);

        await kapsam.YurutAsync(
            """
            UPDATE "Kasa" SET
                "Bakiye" = @Bakiye,
                "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                "GuncellemeTarihi" = @GuncellemeTarihi
            WHERE "Id" = @Id AND "FirmaId" = @FirmaId
            """,
            kasa,
            ct);

        var hareketId = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "KasaHareket"
            (
                "FirmaId", "SubeId", "KasaId", "HareketTipi", "Tutar", "ParaBirimi",
                "OncekiBakiye", "SonrakiBakiye", "CariId",
                "KaynakTipi", "KaynakId", "IlgiliHareketId",
                "HareketTarihi", "Aciklama", "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @FirmaId, @SubeId, @KasaId, @HareketTipi, @Tutar, @ParaBirimi,
                @OncekiBakiye, @SonrakiBakiye, @CariId,
                @KaynakTipi, @KaynakId, @IlgiliHareketId,
                @HareketTarihi, @Aciklama, @OlusturanKullaniciId, @OlusturmaTarihi
            )
            RETURNING "Id"
            """,
            hareket,
            ct);
        hareket.Id = hareketId;

        if (hareket.CariId is > 0 && KasaHareketTipleri.CariBaglantiliMi(hareket.HareketTipi))
        {
            await CariHareketEkleAsync(kapsam, hareket, ct);
        }

        return hareketId;
    }

    private static void KasaHareketKurallari_ParaEsles(string kasaPb, string hareketPb)
    {
        Aurix.Domain.Rules.KasaHareketKurallari.ParaBirimiEslesmeli(kasaPb, hareketPb);
    }

    private static async Task CariHareketEkleAsync(
        IFirmaDbIslemKapsami kapsam, KasaHareket hareket, CancellationToken ct)
    {
        var tip = hareket.HareketTipi;
        decimal borc = 0, alacak = 0;
        string cariTip;
        // Tahsilat / İadeÖdeme → cari alacak; Ödeme / İadeTahsilat → cari borç
        if (tip is KasaHareketTipleri.Tahsilat or KasaHareketTipleri.IadeOdeme)
        {
            cariTip = CariHareketTipleri.Tahsilat;
            alacak = hareket.Tutar;
        }
        else
        {
            cariTip = CariHareketTipleri.Odeme;
            borc = hareket.Tutar;
        }

        await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "CariHareket"
            (
                "FirmaId", "SubeId", "CariId", "HareketTarihi", "HareketTipi",
                "Aciklama", "Borc", "Alacak", "KaynakTipi", "KaynakId",
                "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @firmaId, @subeId, @cariId, @hareketTarihi, @hareketTipi,
                @aciklama, @borc, @alacak, @kaynakTipi, @kaynakId,
                @kullaniciId, NOW()
            )
            RETURNING "Id"
            """,
            new
            {
                firmaId = hareket.FirmaId,
                subeId = hareket.SubeId,
                cariId = hareket.CariId,
                hareketTarihi = hareket.HareketTarihi,
                hareketTipi = cariTip,
                aciklama = hareket.Aciklama,
                borc,
                alacak,
                kaynakTipi = "Kasa",
                kaynakId = hareket.Id,
                kullaniciId = hareket.OlusturanKullaniciId
            },
            ct);
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0) throw new ArgumentOutOfRangeException(nameof(firmaId));
    }

    private static (int Limit, int Offset) LimitOffsetNormalize(int limit, int offset)
    {
        var lim = limit <= 0 ? 50 : Math.Min(limit, 200);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    private static string? NormalizeArama(string? arama)
    {
        if (string.IsNullOrWhiteSpace(arama)) return null;
        return $"%{arama.Trim()}%";
    }
}
