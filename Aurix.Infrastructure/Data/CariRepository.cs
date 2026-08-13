using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB Cari / CariAdres / CariYetkili / CariHareket Dapper repository.
/// Cari: FirmaId | Hareket: FirmaId (+ isteğe bağlı SubeId).
/// </summary>
public sealed class CariRepository : FirmaDbRepositoryTemeli, ICariRepository
{
    private const string IslemCariEkle = "CariEkle";
    private const string IslemCariGuncelle = "CariGuncelle";
    private const string IslemCariSil = "CariSil";
    private const string IslemAdresEkle = "CariAdresEkle";
    private const string IslemAdresGuncelle = "CariAdresGuncelle";
    private const string IslemAdresSil = "CariAdresSil";
    private const string IslemYetkiliEkle = "CariYetkiliEkle";
    private const string IslemYetkiliGuncelle = "CariYetkiliGuncelle";
    private const string IslemYetkiliSil = "CariYetkiliSil";
    private const string IslemHareketEkle = "CariHareketEkle";

    public CariRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    // —— Cari kart ——

    public async Task<(IReadOnlyList<Cari> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
        bool? musteriMi = null,
        bool? tedarikciMi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var tip = string.IsNullOrWhiteSpace(cariTipi) ? null : cariTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE c."FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR c."AktifMi" = @aktifMi)
              AND (@cariTipi IS NULL OR c."CariTipi" = @cariTipi)
              AND (@musteriMi IS NULL OR c."MusteriMi" = @musteriMi)
              AND (@tedarikciMi IS NULL OR c."TedarikciMi" = @tedarikciMi)
              AND (
                    @arama IS NULL
                    OR c."CariNo" ILIKE @arama
                    OR c."AdSoyad" ILIKE @arama
                    OR c."FirmaAdi" ILIKE @arama
                    OR c."Unvan" ILIKE @arama
                    OR c."KisaAdi" ILIKE @arama
                    OR c."VergiNumarasi" ILIKE @arama
                    OR c."TcKimlikNo" ILIKE @arama
                    OR c."Telefon" ILIKE @arama
                    OR c."Email" ILIKE @arama
                    OR c."MuhasebeKodu" ILIKE @arama
                  )
            """;

        var parametre = new
        {
            firmaId,
            aktifMi,
            cariTipi = tip,
            musteriMi,
            tedarikciMi,
            arama = aramaMetin,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "Cari" c {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<Cari>(
            $"""
            SELECT c."Id", c."FirmaId", c."CariNo", c."CariTipi",
                   c."MusteriMi", c."TedarikciMi",
                   c."AdSoyad", c."FirmaAdi", c."Unvan", c."KisaAdi",
                   c."VergiDairesi", c."VergiNumarasi", c."TcKimlikNo",
                   c."Telefon", c."Telefon2", c."Email", c."WebSitesi",
                   c."MuhasebeKodu", c."DisSistemId", c."EntegrasyonDurumu",
                   c."CariGrubuId", c."OzelKod1", c."OzelKod2",
                   c."RiskLimiti", c."VadeGun",
                   c."Aciklama", c."AktifMi", c."OlusturanKullaniciId", c."OlusturmaTarihi",
                   c."GuncelleyenKullaniciId", c."GuncellemeTarihi"
            FROM "Cari" c
            {where}
            ORDER BY c."CariNo" DESC, c."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<Cari?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0)
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<Cari>(
            """
            SELECT "Id", "FirmaId", "CariNo", "CariTipi",
                   "MusteriMi", "TedarikciMi",
                   "AdSoyad", "FirmaAdi", "Unvan", "KisaAdi",
                   "VergiDairesi", "VergiNumarasi", "TcKimlikNo",
                   "Telefon", "Telefon2", "Email", "WebSitesi",
                   "MuhasebeKodu", "DisSistemId", "EntegrasyonDurumu",
                   "CariGrubuId", "OzelKod1", "OzelKod2",
                   "RiskLimiti", "VadeGun",
                   "Aciklama", "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Cari"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<string> SonrakiCariNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var sira = await oturum.SkalerAsync<int>(
            """
            SELECT COALESCE(MAX(
                CASE
                    WHEN "CariNo" ~ '^CR[0-9]+$'
                    THEN CAST(SUBSTRING("CariNo" FROM 3) AS INTEGER)
                    ELSE 0
                END
            ), 0) + 1
            FROM "Cari"
            WHERE "FirmaId" = @firmaId
            """,
            new { firmaId },
            iptalToken);

        return Domain.Rules.CariKurallari.CariNoBicimle(sira);
    }

    public Task<int> EkleAsync(Cari cari, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cari);
        FirmaIdDogrula(cari.FirmaId);
        if (cari.OlusturanKullaniciId <= 0)
        {
            throw new ArgumentException("OlusturanKullaniciId geçersiz.", nameof(cari));
        }

        return CalistirIslemAsync(
            IslemCariEkle,
            async (kapsam, ct) =>
            {
                if (string.IsNullOrWhiteSpace(cari.CariNo))
                {
                    var sira = await kapsam.SkalerAsync<int>(
                        """
                        SELECT COALESCE(MAX(
                            CASE
                                WHEN "CariNo" ~ '^CR[0-9]+$'
                                THEN CAST(SUBSTRING("CariNo" FROM 3) AS INTEGER)
                                ELSE 0
                            END
                        ), 0) + 1
                        FROM "Cari"
                        WHERE "FirmaId" = @firmaId
                        """,
                        new { firmaId = cari.FirmaId },
                        ct);
                    cari.CariNo = Domain.Rules.CariKurallari.CariNoBicimle(sira);
                }

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Cari"
                    (
                        "FirmaId", "CariNo", "CariTipi", "MusteriMi", "TedarikciMi",
                        "AdSoyad", "FirmaAdi", "Unvan", "KisaAdi",
                        "VergiDairesi", "VergiNumarasi", "TcKimlikNo",
                        "Telefon", "Telefon2", "Email", "WebSitesi",
                        "MuhasebeKodu", "DisSistemId", "EntegrasyonDurumu",
                        "CariGrubuId", "OzelKod1", "OzelKod2",
                        "RiskLimiti", "VadeGun",
                        "Aciklama", "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @CariNo, @CariTipi, @MusteriMi, @TedarikciMi,
                        @AdSoyad, @FirmaAdi, @Unvan, @KisaAdi,
                        @VergiDairesi, @VergiNumarasi, @TcKimlikNo,
                        @Telefon, @Telefon2, @Email, @WebSitesi,
                        @MuhasebeKodu, @DisSistemId, @EntegrasyonDurumu,
                        @CariGrubuId, @OzelKod1, @OzelKod2,
                        @RiskLimiti, @VadeGun,
                        @Aciklama, @AktifMi, @OlusturanKullaniciId, COALESCE(@OlusturmaTarihi, NOW())
                    )
                    RETURNING "Id"
                    """,
                    new
                    {
                        cari.FirmaId,
                        cari.CariNo,
                        cari.CariTipi,
                        cari.MusteriMi,
                        cari.TedarikciMi,
                        cari.AdSoyad,
                        cari.FirmaAdi,
                        cari.Unvan,
                        cari.KisaAdi,
                        cari.VergiDairesi,
                        cari.VergiNumarasi,
                        cari.TcKimlikNo,
                        cari.Telefon,
                        cari.Telefon2,
                        cari.Email,
                        cari.WebSitesi,
                        cari.MuhasebeKodu,
                        cari.DisSistemId,
                        cari.EntegrasyonDurumu,
                        cari.CariGrubuId,
                        cari.OzelKod1,
                        cari.OzelKod2,
                        cari.RiskLimiti,
                        cari.VadeGun,
                        cari.Aciklama,
                        cari.AktifMi,
                        cari.OlusturanKullaniciId,
                        cari.OlusturmaTarihi
                    },
                    ct);

                cari.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Cari cari, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cari);
        FirmaIdDogrula(cari.FirmaId);
        if (cari.Id <= 0)
        {
            throw new ArgumentException("Cari Id geçersiz.", nameof(cari));
        }

        return CalistirIslemAsync(
            IslemCariGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Cari"
                    SET "CariTipi" = @CariTipi,
                        "MusteriMi" = @MusteriMi,
                        "TedarikciMi" = @TedarikciMi,
                        "AdSoyad" = @AdSoyad,
                        "FirmaAdi" = @FirmaAdi,
                        "Unvan" = @Unvan,
                        "KisaAdi" = @KisaAdi,
                        "VergiDairesi" = @VergiDairesi,
                        "VergiNumarasi" = @VergiNumarasi,
                        "TcKimlikNo" = @TcKimlikNo,
                        "Telefon" = @Telefon,
                        "Telefon2" = @Telefon2,
                        "Email" = @Email,
                        "WebSitesi" = @WebSitesi,
                        "MuhasebeKodu" = @MuhasebeKodu,
                        "DisSistemId" = @DisSistemId,
                        "EntegrasyonDurumu" = @EntegrasyonDurumu,
                        "CariGrubuId" = @CariGrubuId,
                        "OzelKod1" = @OzelKod1,
                        "OzelKod2" = @OzelKod2,
                        "RiskLimiti" = @RiskLimiti,
                        "VadeGun" = @VadeGun,
                        "Aciklama" = @Aciklama,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = COALESCE(@GuncellemeTarihi, NOW())
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    new
                    {
                        cari.Id,
                        cari.FirmaId,
                        cari.CariTipi,
                        cari.MusteriMi,
                        cari.TedarikciMi,
                        cari.AdSoyad,
                        cari.FirmaAdi,
                        cari.Unvan,
                        cari.KisaAdi,
                        cari.VergiDairesi,
                        cari.VergiNumarasi,
                        cari.TcKimlikNo,
                        cari.Telefon,
                        cari.Telefon2,
                        cari.Email,
                        cari.WebSitesi,
                        cari.MuhasebeKodu,
                        cari.DisSistemId,
                        cari.EntegrasyonDurumu,
                        cari.CariGrubuId,
                        cari.OzelKod1,
                        cari.OzelKod2,
                        cari.RiskLimiti,
                        cari.VadeGun,
                        cari.Aciklama,
                        cari.AktifMi,
                        cari.GuncelleyenKullaniciId,
                        cari.GuncellemeTarihi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> SilAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemCariSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "Cari"
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { id, firmaId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> HareketVarMiAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1
                FROM "CariHareket" h
                WHERE h."CariId" = @cariId
                  AND h."FirmaId" = @firmaId
            )
            """,
            new { cariId, firmaId },
            iptalToken);
    }

    public async Task<bool> KullanimVarMiAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "CariHareket" h
                WHERE h."CariId" = @cariId AND h."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "Satis" s
                WHERE s."CariId" = @cariId AND s."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "Alis" a
                WHERE a."CariId" = @cariId AND a."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "Tamir" t
                WHERE t."CariId" = @cariId AND t."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "KasaHareket" k
                WHERE k."CariId" = @cariId AND k."FirmaId" = @firmaId
            )
            """,
            new { cariId, firmaId },
            iptalToken);
    }

    public async Task<(decimal Borc, decimal Alacak)> BakiyeHesaplaAsync(
        int firmaId,
        int cariId,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);
        var satir = await oturum.TekVeyaVarsayilanAsync<BakiyeSatiri>(
            """
            SELECT
                COALESCE(SUM(h."Borc"), 0) AS "Borc",
                COALESCE(SUM(h."Alacak"), 0) AS "Alacak"
            FROM "CariHareket" h
            WHERE h."FirmaId" = @firmaId
              AND h."CariId" = @cariId
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            """,
            new { firmaId, cariId, subeId, baslangicTarihi, bitisTarihi, hareketTipi = tip },
            iptalToken);

        return satir is null ? (0m, 0m) : (satir.Borc, satir.Alacak);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> TopluNetBakiyeHesaplaAsync(
        int firmaId,
        IReadOnlyCollection<int> cariIdleri,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (cariIdleri is null || cariIdleri.Count == 0)
        {
            return new Dictionary<int, decimal>();
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var satirlar = await oturum.SorgulaAsync<CariNetBakiyeSatiri>(
            """
            SELECT h."CariId" AS "CariId",
                   COALESCE(SUM(h."Borc") - SUM(h."Alacak"), 0) AS "Net"
            FROM "CariHareket" h
            WHERE h."FirmaId" = @firmaId
              AND h."CariId" = ANY(@cariIdleri)
            GROUP BY h."CariId"
            """,
            new { firmaId, cariIdleri = cariIdleri.ToArray() },
            iptalToken);

        return satirlar.ToDictionary(s => s.CariId, s => s.Net);
    }

    private sealed class BakiyeSatiri
    {
        public decimal Borc { get; set; }
        public decimal Alacak { get; set; }
    }

    private sealed class CariNetBakiyeSatiri
    {
        public int CariId { get; set; }
        public decimal Net { get; set; }
    }

    // —— CariAdres ——

    public async Task<IReadOnlyList<CariAdres>> AdresleriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<CariAdres>(
            """
            SELECT a."Id", a."CariId", a."AdresTipi", a."Adres", a."Il", a."Ilce", a."VarsayilanMi"
            FROM "CariAdres" a
            INNER JOIN "Cari" c ON c."Id" = a."CariId"
            WHERE a."CariId" = @cariId AND c."FirmaId" = @firmaId
            ORDER BY a."VarsayilanMi" DESC, a."Id"
            """,
            new { firmaId, cariId },
            iptalToken);
    }

    public Task<int> AdresEkleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(adres);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(adres.CariId);

        return CalistirIslemAsync(
            IslemAdresEkle,
            async (kapsam, ct) =>
            {
                await CariFirmaAidiyetiDogrulaAsync(kapsam, firmaId, adres.CariId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariAdres"
                        ("CariId", "AdresTipi", "Adres", "Il", "Ilce", "VarsayilanMi")
                    VALUES
                        (@CariId, @AdresTipi, @Adres, @Il, @Ilce, @VarsayilanMi)
                    RETURNING "Id"
                    """,
                    new
                    {
                        adres.CariId,
                        adres.AdresTipi,
                        adres.Adres,
                        adres.Il,
                        adres.Ilce,
                        adres.VarsayilanMi
                    },
                    ct);

                adres.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> AdresGuncelleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(adres);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(adres.CariId);
        if (adres.Id <= 0)
        {
            throw new ArgumentException("Adres Id geçersiz.", nameof(adres));
        }

        return CalistirIslemAsync(
            IslemAdresGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "CariAdres" a
                    SET "AdresTipi" = @AdresTipi,
                        "Adres" = @Adres,
                        "Il" = @Il,
                        "Ilce" = @Ilce,
                        "VarsayilanMi" = @VarsayilanMi
                    FROM "Cari" c
                    WHERE a."Id" = @Id
                      AND a."CariId" = @CariId
                      AND c."Id" = a."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new
                    {
                        adres.Id,
                        adres.CariId,
                        firmaId,
                        adres.AdresTipi,
                        adres.Adres,
                        adres.Il,
                        adres.Ilce,
                        adres.VarsayilanMi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> AdresSilAsync(
        int firmaId,
        int cariId,
        int adresId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);
        if (adresId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemAdresSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "CariAdres" a
                    USING "Cari" c
                    WHERE a."Id" = @adresId
                      AND a."CariId" = @cariId
                      AND c."Id" = a."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new { firmaId, cariId, adresId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— CariYetkili ——

    public async Task<IReadOnlyList<CariYetkili>> YetkilileriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<CariYetkili>(
            """
            SELECT y."Id", y."CariId", y."AdSoyad", y."Telefon", y."Email", y."Aciklama"
            FROM "CariYetkili" y
            INNER JOIN "Cari" c ON c."Id" = y."CariId"
            WHERE y."CariId" = @cariId AND c."FirmaId" = @firmaId
            ORDER BY y."AdSoyad", y."Id"
            """,
            new { firmaId, cariId },
            iptalToken);
    }

    public Task<int> YetkiliEkleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(yetkili);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(yetkili.CariId);

        return CalistirIslemAsync(
            IslemYetkiliEkle,
            async (kapsam, ct) =>
            {
                await CariFirmaAidiyetiDogrulaAsync(kapsam, firmaId, yetkili.CariId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariYetkili"
                        ("CariId", "AdSoyad", "Telefon", "Email", "Aciklama")
                    VALUES
                        (@CariId, @AdSoyad, @Telefon, @Email, @Aciklama)
                    RETURNING "Id"
                    """,
                    new
                    {
                        yetkili.CariId,
                        yetkili.AdSoyad,
                        yetkili.Telefon,
                        yetkili.Email,
                        yetkili.Aciklama
                    },
                    ct);

                yetkili.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> YetkiliGuncelleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(yetkili);
        FirmaIdDogrula(firmaId);
        CariIdDogrula(yetkili.CariId);
        if (yetkili.Id <= 0)
        {
            throw new ArgumentException("Yetkili Id geçersiz.", nameof(yetkili));
        }

        return CalistirIslemAsync(
            IslemYetkiliGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "CariYetkili" y
                    SET "AdSoyad" = @AdSoyad,
                        "Telefon" = @Telefon,
                        "Email" = @Email,
                        "Aciklama" = @Aciklama
                    FROM "Cari" c
                    WHERE y."Id" = @Id
                      AND y."CariId" = @CariId
                      AND c."Id" = y."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new
                    {
                        yetkili.Id,
                        yetkili.CariId,
                        firmaId,
                        yetkili.AdSoyad,
                        yetkili.Telefon,
                        yetkili.Email,
                        yetkili.Aciklama
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> YetkiliSilAsync(
        int firmaId,
        int cariId,
        int yetkiliId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        CariIdDogrula(cariId);
        if (yetkiliId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemYetkiliSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "CariYetkili" y
                    USING "Cari" c
                    WHERE y."Id" = @yetkiliId
                      AND y."CariId" = @cariId
                      AND c."Id" = y."CariId"
                      AND c."FirmaId" = @firmaId
                    """,
                    new { firmaId, cariId, yetkiliId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— CariHareket ——

    public async Task<(IReadOnlyList<CariHareket> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        int? cariId = null,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (cariId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cariId));
        }

        if (subeId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subeId));
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE h."FirmaId" = @firmaId
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            """;

        var parametre = new
        {
            firmaId,
            cariId,
            subeId,
            baslangicTarihi,
            bitisTarihi,
            hareketTipi = tip,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "CariHareket" h {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<CariHareket>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", h."CariId", h."HareketTarihi", h."HareketTipi",
                   h."Aciklama", h."Borc", h."Alacak", h."KaynakTipi", h."KaynakId",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi"
            FROM "CariHareket" h
            WHERE h."FirmaId" = @firmaId
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public Task<int> HareketEkleAsync(
        CariHareket hareket,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hareket);
        FirmaIdDogrula(hareket.FirmaId);
        CariIdDogrula(hareket.CariId);
        if (hareket.SubeId <= 0)
        {
            throw new ArgumentException("SubeId geçersiz.", nameof(hareket));
        }

        return CalistirIslemAsync(
            IslemHareketEkle,
            async (kapsam, ct) =>
            {
                await CariFirmaAidiyetiDogrulaAsync(kapsam, hareket.FirmaId, hareket.CariId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "CariHareket"
                    (
                        "FirmaId", "SubeId", "CariId", "HareketTarihi", "HareketTipi",
                        "Aciklama", "Borc", "Alacak", "KaynakTipi", "KaynakId",
                        "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @SubeId, @CariId, @HareketTarihi, @HareketTipi,
                        @Aciklama, @Borc, @Alacak, @KaynakTipi, @KaynakId,
                        @OlusturanKullaniciId, COALESCE(@OlusturmaTarihi, NOW())
                    )
                    RETURNING "Id"
                    """,
                    new
                    {
                        hareket.FirmaId,
                        hareket.SubeId,
                        hareket.CariId,
                        hareket.HareketTarihi,
                        hareket.HareketTipi,
                        hareket.Aciklama,
                        hareket.Borc,
                        hareket.Alacak,
                        hareket.KaynakTipi,
                        hareket.KaynakId,
                        hareket.OlusturanKullaniciId,
                        hareket.OlusturmaTarihi
                    },
                    ct);

                hareket.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    // —— yardımcılar ——

    private static async Task CariFirmaAidiyetiDogrulaAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int cariId,
        CancellationToken iptalToken)
    {
        var sayi = await kapsam.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Cari"
            WHERE "Id" = @cariId AND "FirmaId" = @firmaId
            """,
            new { cariId, firmaId },
            iptalToken);

        if (sayi == 0)
        {
            throw new InvalidOperationException(
                "Cari kartı bulunamadı veya firmaya ait değil.");
        }
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firmaId), "FirmaId geçersiz.");
        }
    }

    private static void CariIdDogrula(int cariId)
    {
        if (cariId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cariId), "CariId geçersiz.");
        }
    }

    private static (int Limit, int Offset) LimitOffsetNormalize(int limit, int offset)
    {
        var lim = limit < 1
            ? SayfalamaYardimcisi.VarsayilanSayfaBoyutu
            : Math.Min(limit, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    private static string? NormalizeArama(string? arama)
    {
        if (string.IsNullOrWhiteSpace(arama))
        {
            return null;
        }

        return "%" + arama.Trim() + "%";
    }
}
