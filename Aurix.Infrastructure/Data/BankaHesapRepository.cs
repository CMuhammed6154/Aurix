using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class BankaHesapRepository : FirmaDbRepositoryTemeli, IBankaHesapRepository
{
    private const string IslemBankaHesapOlustur = "BankaHesapOlustur";
    private const string IslemBankaHesapGuncelle = "BankaHesapGuncelle";
    private const string IslemBankaHareket = "BankaHareketUygula";
    private const string IslemBankaTransfer = "BankaTransfer";

    public BankaHesapRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<BankaHesapListeSatir> Liste, int Toplam)> ListeleAsync(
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
            return (Array.Empty<BankaHesapListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var pb = string.IsNullOrWhiteSpace(paraBirimi) ? null : paraBirimi.Trim().ToUpperInvariant();

        await using var oturum = await OturumAcAsync(iptalToken);
        const string where =
            """
            WHERE b."FirmaId" = @firmaId
              AND b."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR b."SubeId" = @subeId)
              AND (@paraBirimi IS NULL OR b."ParaBirimi" = @paraBirimi)
              AND (@aktifMi IS NULL OR b."AktifMi" = @aktifMi)
              AND (@arama IS NULL OR b."BankaAdi" ILIKE @arama OR b."HesapAdi" ILIKE @arama OR b."Iban" ILIKE @arama)
            """;
        var p = new { firmaId, yetkili, subeId, paraBirimi = pb, aktifMi, arama = aramaMetin, limit = lim, offset = off };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"BankaHesap\" b {where}", p, iptalToken);
        var liste = await oturum.SorgulaAsync<BankaHesapListeSatir>(
            $"""
            SELECT b."Id", b."SubeId", s."SubeAdi", b."BankaAdi", b."HesapAdi",
                   b."Iban", b."ParaBirimi", b."Bakiye", b."AktifMi"
            FROM "BankaHesap" b
            LEFT JOIN "Subeler" s ON s."Id" = b."SubeId"
            {where}
            ORDER BY s."SubeAdi", b."BankaAdi", b."HesapAdi"
            LIMIT @limit OFFSET @offset
            """,
            p,
            iptalToken);
        return (liste.ToList(), toplam);
    }

    public async Task<BankaHesapDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<BankaHesapDetaySatir>(
            """
            SELECT b."Id", b."FirmaId", b."SubeId", s."SubeAdi",
                   b."BankaAdi", b."BankaSubeAdi", b."BankaSubeKodu", b."HesapAdi", b."Iban", b."HesapNo",
                   b."ParaBirimi", b."Aciklama",
                   b."Bakiye", b."AktifMi", b."OlusturmaTarihi", b."GuncellemeTarihi"
            FROM "BankaHesap" b
            LEFT JOIN "Subeler" s ON s."Id" = b."SubeId"
            WHERE b."Id" = @id AND b."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<BankaHesap?> GetirEntityAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<BankaHesap>(
            """
            SELECT "Id", "FirmaId", "SubeId", "BankaAdi", "BankaSubeAdi", "BankaSubeKodu",
                   "HesapAdi", "Iban", "HesapNo", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "BankaHesap"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public Task<int> OlusturAsync(BankaHesap hesap, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hesap);
        FirmaIdDogrula(hesap.FirmaId);
        return CalistirIslemAsync(
            IslemBankaHesapOlustur,
            async (kapsam, ct) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "BankaHesap"
                    (
                        "FirmaId", "SubeId", "BankaAdi", "BankaSubeAdi", "BankaSubeKodu",
                        "HesapAdi", "Iban", "HesapNo", "ParaBirimi",
                        "Aciklama", "Bakiye", "AktifMi",
                        "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @SubeId, @BankaAdi, @BankaSubeAdi, @BankaSubeKodu,
                        @HesapAdi, @Iban, @HesapNo, @ParaBirimi,
                        @Aciklama, @Bakiye, @AktifMi,
                        @OlusturanKullaniciId, @OlusturmaTarihi
                    )
                    RETURNING "Id"
                    """,
                    hesap,
                    ct);
                hesap.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(BankaHesap hesap, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hesap);
        FirmaIdDogrula(hesap.FirmaId);
        return CalistirIslemAsync(
            IslemBankaHesapGuncelle,
            async (kapsam, ct) =>
            {
                var n = await kapsam.YurutAsync(
                    """
                    UPDATE "BankaHesap" SET
                        "BankaAdi" = @BankaAdi,
                        "BankaSubeAdi" = @BankaSubeAdi,
                        "BankaSubeKodu" = @BankaSubeKodu,
                        "HesapAdi" = @HesapAdi,
                        "Iban" = @Iban,
                        "HesapNo" = @HesapNo,
                        "Aciklama" = @Aciklama,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    hesap,
                    ct);
                return n > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> IbanVarMiAsync(
        int firmaId, string iban, int? haricId = null, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "BankaHesap"
            WHERE "FirmaId" = @firmaId AND "Iban" = @iban
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, iban, haricId },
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

    public async Task<(IReadOnlyList<BankaHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? bankaHesapId = null,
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
            return (Array.Empty<BankaHareketListeSatir>(), 0);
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
              AND (@bankaHesapId IS NULL OR h."BankaHesapId" = @bankaHesapId)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@paraBirimi IS NULL OR h."ParaBirimi" = @paraBirimi)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
            """;
        var p = new
        {
            firmaId, yetkili, subeId, bankaHesapId, hareketTipi = tip, cariId, paraBirimi = pb,
            baslangicTarihi, bitisTarihi, limit = lim, offset = off
        };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"BankaHareket\" h {where}", p, iptalToken);
        var liste = await oturum.SorgulaAsync<BankaHareketListeSatir>(
            $"""
            SELECT h."Id", h."BankaHesapId", b."HesapAdi", h."SubeId", s."SubeAdi",
                   h."HareketTipi", h."Tutar", h."ParaBirimi",
                   h."OncekiBakiye", h."SonrakiBakiye",
                   h."CariId", c."Unvan" AS "CariAdi",
                   h."KaynakTipi", h."KaynakId", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama", h."OlusturanKullaniciId"
            FROM "BankaHareket" h
            INNER JOIN "BankaHesap" b ON b."Id" = h."BankaHesapId"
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

    public async Task<BankaHareketDetaySatir?> HareketGetirAsync(
        int firmaId, int hareketId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (hareketId <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<BankaHareketDetaySatir>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", s."SubeAdi",
                   h."BankaHesapId", b."HesapAdi", h."HareketTipi", h."Tutar", h."ParaBirimi",
                   h."OncekiBakiye", h."SonrakiBakiye",
                   h."CariId", c."Unvan" AS "CariAdi",
                   h."KaynakTipi", h."KaynakId", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi"
            FROM "BankaHareket" h
            INNER JOIN "BankaHesap" b ON b."Id" = h."BankaHesapId"
            LEFT JOIN "Subeler" s ON s."Id" = h."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = h."CariId"
            WHERE h."Id" = @hareketId AND h."FirmaId" = @firmaId
            """,
            new { hareketId, firmaId },
            iptalToken);
    }

    public Task<int> HareketUygulaAsync(BankaHareket hareket, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hareket);
        FirmaIdDogrula(hareket.FirmaId);
        return CalistirIslemAsync(
            IslemBankaHareket,
            async (kapsam, ct) => await HareketUygulaKapsamAsync(kapsam, hareket, ct),
            iptalToken: iptalToken);
    }

    public Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        BankaHareket cikis,
        BankaHareket giris,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cikis);
        ArgumentNullException.ThrowIfNull(giris);
        FirmaIdDogrula(cikis.FirmaId);
        return CalistirIslemAsync(
            IslemBankaTransfer,
            async (kapsam, ct) =>
            {
                var ilk = Math.Min(cikis.BankaHesapId, giris.BankaHesapId);
                var ikinci = Math.Max(cikis.BankaHesapId, giris.BankaHesapId);
                await HesapKilitleAsync(kapsam, cikis.FirmaId, ilk, ct);
                await HesapKilitleAsync(kapsam, cikis.FirmaId, ikinci, ct);

                var cikisId = await HareketUygulaKapsamAsync(kapsam, cikis, ct);
                var girisId = await HareketUygulaKapsamAsync(kapsam, giris, ct);
                await IlgiliBaglaAsync(kapsam, cikisId, girisId, cikis.FirmaId, ct);
                await IlgiliBaglaAsync(kapsam, girisId, cikisId, giris.FirmaId, ct);
                return (cikisId, girisId);
            },
            iptalToken: iptalToken);
    }

    private static async Task HesapKilitleAsync(
        IFirmaDbIslemKapsami kapsam, int firmaId, int bankaHesapId, CancellationToken ct)
    {
        await kapsam.TekVeyaVarsayilanAsync<BankaHesap>(
            """
            SELECT "Id", "FirmaId", "SubeId", "BankaAdi", "BankaSubeAdi", "BankaSubeKodu",
                   "HesapAdi", "Iban", "HesapNo", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "BankaHesap"
            WHERE "Id" = @bankaHesapId AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { bankaHesapId, firmaId },
            ct);
    }

    private static async Task IlgiliBaglaAsync(
        IFirmaDbIslemKapsami kapsam, int hareketId, int ilgiliId, int firmaId, CancellationToken ct)
    {
        await kapsam.YurutAsync(
            """
            UPDATE "BankaHareket" SET "IlgiliHareketId" = @ilgiliId
            WHERE "Id" = @hareketId AND "FirmaId" = @firmaId
            """,
            new { hareketId, ilgiliId, firmaId },
            ct);
    }

    private static async Task<int> HareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam, BankaHareket hareket, CancellationToken ct)
    {
        var hesap = await kapsam.TekVeyaVarsayilanAsync<BankaHesap>(
            """
            SELECT "Id", "FirmaId", "SubeId", "BankaAdi", "BankaSubeAdi", "BankaSubeKodu",
                   "HesapAdi", "Iban", "HesapNo", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "BankaHesap"
            WHERE "Id" = @bankaHesapId AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { bankaHesapId = hareket.BankaHesapId, firmaId = hareket.FirmaId },
            ct) ?? throw new InvalidOperationException("Banka hesabı bulunamadı.");

        if (!hesap.AktifMi)
        {
            throw new InvalidOperationException("Pasif banka hesabına hareket yapılamaz.");
        }

        if (hesap.SubeId != hareket.SubeId)
        {
            throw new InvalidOperationException("Banka hesabı şube bilgisi uyuşmuyor.");
        }

        Aurix.Domain.Rules.BankaHareketKurallari.ParaBirimiEslesmeli(hesap.ParaBirimi, hareket.ParaBirimi);

        var onceki = hesap.Bakiye;
        hesap.HareketUygula(hareket.HareketTipi, hareket.Tutar, hareket.OlusturanKullaniciId);
        hareket.BakiyeAnliklariniAta(onceki, hesap.Bakiye);

        await kapsam.YurutAsync(
            """
            UPDATE "BankaHesap" SET
                "Bakiye" = @Bakiye,
                "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                "GuncellemeTarihi" = @GuncellemeTarihi
            WHERE "Id" = @Id AND "FirmaId" = @FirmaId
            """,
            hesap,
            ct);

        var hareketId = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "BankaHareket"
            (
                "FirmaId", "SubeId", "BankaHesapId", "HareketTipi", "Tutar", "ParaBirimi",
                "OncekiBakiye", "SonrakiBakiye", "CariId",
                "KaynakTipi", "KaynakId", "IlgiliHareketId",
                "HareketTarihi", "Aciklama", "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @FirmaId, @SubeId, @BankaHesapId, @HareketTipi, @Tutar, @ParaBirimi,
                @OncekiBakiye, @SonrakiBakiye, @CariId,
                @KaynakTipi, @KaynakId, @IlgiliHareketId,
                @HareketTarihi, @Aciklama, @OlusturanKullaniciId, @OlusturmaTarihi
            )
            RETURNING "Id"
            """,
            hareket,
            ct);
        hareket.Id = hareketId;

        if (hareket.CariId is > 0 && BankaHareketTipleri.CariBaglantiliMi(hareket.HareketTipi))
        {
            await CariHareketEkleAsync(kapsam, hareket, ct);
        }

        return hareketId;
    }

    private static async Task CariHareketEkleAsync(
        IFirmaDbIslemKapsami kapsam, BankaHareket hareket, CancellationToken ct)
    {
        var tip = hareket.HareketTipi;
        decimal borc = 0, alacak = 0;
        string cariTip;
        // Tahsilat → cari alacak; Ödeme → cari borç
        if (tip is BankaHareketTipleri.Tahsilat)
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
                kaynakTipi = "Banka",
                kaynakId = hareket.Id,
                kullaniciId = hareket.OlusturanKullaniciId
            },
            ct);
    }
}
