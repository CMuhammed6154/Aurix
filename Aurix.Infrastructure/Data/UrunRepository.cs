using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Npgsql;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Firma DB Ürün / UrunBarkod / UrunTas / UrunSertifika / tanım Dapper repository.
/// Ürün kartı: FirmaId (SubeId yok).
/// </summary>
public sealed class UrunRepository : FirmaDbRepositoryTemeli, IUrunRepository
{
    private const string IslemUrunOlustur = "UrunOlustur";
    private const string IslemUrunGuncelle = "UrunGuncelle";
    private const string IslemUrunPasif = "UrunPasif";
    private const string IslemUrunAktif = "UrunAktif";
    private const string IslemUrunSil = "UrunSil";
    private const string IslemBarkodEkle = "UrunBarkodEkle";
    private const string IslemBarkodGuncelle = "UrunBarkodGuncelle";
    private const string IslemBarkodPasif = "UrunBarkodPasif";
    private const string IslemBarkodSil = "UrunBarkodSil";
    private const string IslemBarkodDegistir = "UrunBarkodDegistir";
    private const string IslemTasEkle = "UrunTasEkle";
    private const string IslemTasGuncelle = "UrunTasGuncelle";
    private const string IslemTasSil = "UrunTasSil";
    private const string IslemTasDegistir = "UrunTasDegistir";
    private const string IslemBilesenEkle = "UrunBilesenEkle";
    private const string IslemBilesenGuncelle = "UrunBilesenGuncelle";
    private const string IslemBilesenSil = "UrunBilesenSil";
    private const string IslemBilesenDegistir = "UrunBilesenDegistir";
    private const string IslemSertifikaEkle = "UrunSertifikaEkle";
    private const string IslemSertifikaGuncelle = "UrunSertifikaGuncelle";
    private const string IslemSertifikaPasif = "UrunSertifikaPasif";
    private const string IslemSertifikaAktif = "UrunSertifikaAktif";
    private const string IslemSertifikaDegistir = "UrunSertifikaDegistir";

    private const string UrunKolonlari =
        """
        "Id", "FirmaId", "UrunNo", "UrunAdi", "UrunTipi",
        "UrunGrubuId", "KategoriId", "MarkaId", "BirimId", "MadenId", "AyarId",
        "Gram", "HasGram", "BrutGram", "TasGram", "DigerBilesenGram",
        "IscilikTuru", "IscilikTutari",
        "FireHesapTipi", "FireDegeri", "FireAsamasi",
        "TasMaliyeti", "DigerMaliyet", "SatisFiyatiTipi", "SatisFiyatiDegeri",
        "GuncelSatisFiyati", "GuncelMaliyet", "FiyatGuncellemeTarihi",
        "Aciklama", "Model", "Koleksiyon", "Uretici", "GorselDosyaId", "GorselAdi",
        "AnaUrunId", "VaryantEtiketi",
        "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi",
        "GuncelleyenKullaniciId", "GuncellemeTarihi"
        """;

    private const string UrunKolonlariAlias =
        """
        u."Id", u."FirmaId", u."UrunNo", u."UrunAdi", u."UrunTipi",
        u."UrunGrubuId", u."KategoriId", u."MarkaId", u."BirimId", u."MadenId", u."AyarId",
        u."Gram", u."HasGram", u."BrutGram", u."TasGram", u."DigerBilesenGram",
        u."IscilikTuru", u."IscilikTutari",
        u."FireHesapTipi", u."FireDegeri", u."FireAsamasi",
        u."TasMaliyeti", u."DigerMaliyet", u."SatisFiyatiTipi", u."SatisFiyatiDegeri",
        u."GuncelSatisFiyati", u."GuncelMaliyet", u."FiyatGuncellemeTarihi",
        u."Aciklama", u."Model", u."Koleksiyon", u."Uretici", u."GorselDosyaId", u."GorselAdi",
        u."AnaUrunId", u."VaryantEtiketi",
        u."AktifMi", u."OlusturanKullaniciId", u."OlusturmaTarihi",
        u."GuncelleyenKullaniciId", u."GuncellemeTarihi"
        """;

    public UrunRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    // —— Ürün kart ——

    public async Task<(IReadOnlyList<Urun> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        string? arama = null,
        string? urunNo = null,
        string? urunAdi = null,
        string? urunTipi = null,
        int? urunGrubuId = null,
        int? kategoriId = null,
        int? madenId = null,
        int? ayarId = null,
        string? barkod = null,
        bool? aktifMi = true,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, off) = LimitOffsetNormalize(
            limit, offset, SayfalamaYardimcisi.VarsayilanSayfaBoyutu, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        var aramaMetin = NormalizeArama(arama);
        var noMetin = NormalizeArama(urunNo);
        var adiMetin = NormalizeArama(urunAdi);
        var barkodMetin = NormalizeArama(barkod);
        var tip = string.IsNullOrWhiteSpace(urunTipi) ? null : urunTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE u."FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR u."AktifMi" = @aktifMi)
              AND (@urunTipi IS NULL OR u."UrunTipi" = @urunTipi)
              AND (@urunGrubuId IS NULL OR u."UrunGrubuId" = @urunGrubuId)
              AND (@kategoriId IS NULL OR u."KategoriId" = @kategoriId)
              AND (@madenId IS NULL OR u."MadenId" = @madenId)
              AND (@ayarId IS NULL OR u."AyarId" = @ayarId)
              AND (@urunNo IS NULL OR u."UrunNo" ILIKE @urunNo)
              AND (@urunAdi IS NULL OR u."UrunAdi" ILIKE @urunAdi)
              AND (
                    @barkod IS NULL
                    OR EXISTS (
                        SELECT 1 FROM "UrunBarkod" bk
                        WHERE bk."UrunId" = u."Id"
                          AND bk."FirmaId" = @firmaId
                          AND bk."Barkod" ILIKE @barkod
                    )
                  )
              AND (
                    @arama IS NULL
                    OR u."UrunNo" ILIKE @arama
                    OR u."UrunAdi" ILIKE @arama
                    OR EXISTS (
                        SELECT 1 FROM "UrunBarkod" b
                        WHERE b."UrunId" = u."Id"
                          AND b."FirmaId" = @firmaId
                          AND b."Barkod" ILIKE @arama
                    )
                  )
            """;

        var parametre = new
        {
            firmaId,
            aktifMi,
            urunTipi = tip,
            urunGrubuId,
            kategoriId,
            madenId,
            ayarId,
            urunNo = noMetin,
            urunAdi = adiMetin,
            barkod = barkodMetin,
            arama = aramaMetin,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "Urun" u {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<Urun>(
            $"""
            SELECT {UrunKolonlariAlias}
            FROM "Urun" u
            {where}
            ORDER BY u."UrunNo" DESC, u."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<Urun?> GetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<Urun>(
            $"""
            SELECT {UrunKolonlari}
            FROM "Urun"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<IReadOnlyList<Urun>> GetirByIdsAsync(
        int firmaId,
        IReadOnlyList<int> ids,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (ids is null || ids.Count == 0)
        {
            return Array.Empty<Urun>();
        }

        var benzersiz = ids.Where(i => i > 0).Distinct().ToArray();
        if (benzersiz.Length == 0)
        {
            return Array.Empty<Urun>();
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Urun>(
            $"""
            SELECT {UrunKolonlari}
            FROM "Urun"
            WHERE "FirmaId" = @firmaId AND "Id" = ANY(@ids)
            """,
            new { firmaId, ids = benzersiz },
            iptalToken);
    }

    public async Task<IReadOnlyList<Urun>> VaryantlariGetirAsync(
        int firmaId, int anaUrunId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (anaUrunId <= 0) return Array.Empty<Urun>();

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Urun>(
            $"""
            SELECT {UrunKolonlari}
            FROM "Urun"
            WHERE "FirmaId" = @firmaId AND "AnaUrunId" = @anaUrunId
            ORDER BY "UrunNo"
            """,
            new { firmaId, anaUrunId },
            iptalToken);
    }

    public async Task<string> SonrakiUrunNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var sira = await oturum.SkalerAsync<int>(
            """
            SELECT COALESCE(MAX(
                CASE
                    WHEN "UrunNo" ~ '^UR[0-9]+$'
                    THEN CAST(SUBSTRING("UrunNo" FROM 3) AS INTEGER)
                    ELSE 0
                END
            ), 0) + 1
            FROM "Urun"
            WHERE "FirmaId" = @firmaId
            """,
            new { firmaId },
            iptalToken);

        return UrunKurallari.UrunNoBicimle(sira);
    }

    public Task<int> OlusturAsync(Urun urun, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(urun);
        FirmaIdDogrula(urun.FirmaId);
        if (urun.OlusturanKullaniciId <= 0)
        {
            throw new ArgumentException("OlusturanKullaniciId geçersiz.", nameof(urun));
        }

        return CalistirIslemAsync(
            IslemUrunOlustur,
            async (kapsam, ct) =>
            {
                if (string.IsNullOrWhiteSpace(urun.UrunNo))
                {
                    var sira = await kapsam.SkalerAsync<int>(
                        """
                        SELECT COALESCE(MAX(
                            CASE
                                WHEN "UrunNo" ~ '^UR[0-9]+$'
                                THEN CAST(SUBSTRING("UrunNo" FROM 3) AS INTEGER)
                                ELSE 0
                            END
                        ), 0) + 1
                        FROM "Urun"
                        WHERE "FirmaId" = @firmaId
                        """,
                        new { firmaId = urun.FirmaId },
                        ct);
                    urun.UrunNo = UrunKurallari.UrunNoBicimle(sira);
                }

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Urun"
                    (
                        "FirmaId", "UrunNo", "UrunAdi", "UrunTipi",
                        "UrunGrubuId", "KategoriId", "MarkaId", "BirimId", "MadenId", "AyarId",
                        "Gram", "HasGram", "BrutGram", "TasGram", "DigerBilesenGram",
                        "IscilikTuru", "IscilikTutari",
                        "FireHesapTipi", "FireDegeri", "FireAsamasi",
                        "TasMaliyeti", "DigerMaliyet", "SatisFiyatiTipi", "SatisFiyatiDegeri",
                        "Aciklama", "Model", "Koleksiyon", "Uretici", "GorselDosyaId", "GorselAdi",
                        "AnaUrunId", "VaryantEtiketi",
                        "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @UrunNo, @UrunAdi, @UrunTipi,
                        @UrunGrubuId, @KategoriId, @MarkaId, @BirimId, @MadenId, @AyarId,
                        @Gram, @HasGram, @BrutGram, @TasGram, @DigerBilesenGram,
                        @IscilikTuru, @IscilikTutari,
                        @FireHesapTipi, @FireDegeri, @FireAsamasi,
                        @TasMaliyeti, @DigerMaliyet, @SatisFiyatiTipi, @SatisFiyatiDegeri,
                        @Aciklama, @Model, @Koleksiyon, @Uretici, @GorselDosyaId, @GorselAdi,
                        @AnaUrunId, @VaryantEtiketi,
                        @AktifMi, @OlusturanKullaniciId, COALESCE(@OlusturmaTarihi, NOW())
                    )
                    RETURNING "Id"
                    """,
                    new
                    {
                        urun.FirmaId,
                        urun.UrunNo,
                        urun.UrunAdi,
                        urun.UrunTipi,
                        urun.UrunGrubuId,
                        urun.KategoriId,
                        urun.MarkaId,
                        urun.BirimId,
                        urun.MadenId,
                        urun.AyarId,
                        urun.Gram,
                        urun.HasGram,
                        urun.BrutGram,
                        urun.TasGram,
                        urun.DigerBilesenGram,
                        urun.IscilikTuru,
                        urun.IscilikTutari,
                        urun.FireHesapTipi,
                        urun.FireDegeri,
                        urun.FireAsamasi,
                        urun.TasMaliyeti,
                        urun.DigerMaliyet,
                        urun.SatisFiyatiTipi,
                        urun.SatisFiyatiDegeri,
                        urun.Aciklama,
                        urun.Model,
                        urun.Koleksiyon,
                        urun.Uretici,
                        urun.GorselDosyaId,
                        GorselAdi = urun.GorselAdi ?? string.Empty,
                        urun.AnaUrunId,
                        urun.VaryantEtiketi,
                        urun.AktifMi,
                        urun.OlusturanKullaniciId,
                        urun.OlusturmaTarihi
                    },
                    ct);

                urun.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Urun urun, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(urun);
        FirmaIdDogrula(urun.FirmaId);
        if (urun.Id <= 0)
        {
            throw new ArgumentException("Ürün Id geçersiz.", nameof(urun));
        }

        return CalistirIslemAsync(
            IslemUrunGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Urun"
                    SET "UrunAdi" = @UrunAdi,
                        "UrunTipi" = @UrunTipi,
                        "UrunGrubuId" = @UrunGrubuId,
                        "KategoriId" = @KategoriId,
                        "MarkaId" = @MarkaId,
                        "BirimId" = @BirimId,
                        "MadenId" = @MadenId,
                        "AyarId" = @AyarId,
                        "Gram" = @Gram,
                        "HasGram" = @HasGram,
                        "BrutGram" = @BrutGram,
                        "TasGram" = @TasGram,
                        "DigerBilesenGram" = @DigerBilesenGram,
                        "IscilikTuru" = @IscilikTuru,
                        "IscilikTutari" = @IscilikTutari,
                        "FireHesapTipi" = @FireHesapTipi,
                        "FireDegeri" = @FireDegeri,
                        "FireAsamasi" = @FireAsamasi,
                        "TasMaliyeti" = @TasMaliyeti,
                        "DigerMaliyet" = @DigerMaliyet,
                        "SatisFiyatiTipi" = @SatisFiyatiTipi,
                        "SatisFiyatiDegeri" = @SatisFiyatiDegeri,
                        "Aciklama" = @Aciklama,
                        "Model" = @Model,
                        "Koleksiyon" = @Koleksiyon,
                        "Uretici" = @Uretici,
                        "GorselDosyaId" = @GorselDosyaId,
                        "GorselAdi" = @GorselAdi,
                        "AnaUrunId" = @AnaUrunId,
                        "VaryantEtiketi" = @VaryantEtiketi,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = COALESCE(@GuncellemeTarihi, NOW())
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    new
                    {
                        urun.Id,
                        urun.FirmaId,
                        urun.UrunAdi,
                        urun.UrunTipi,
                        urun.UrunGrubuId,
                        urun.KategoriId,
                        urun.MarkaId,
                        urun.BirimId,
                        urun.MadenId,
                        urun.AyarId,
                        urun.Gram,
                        urun.HasGram,
                        urun.BrutGram,
                        urun.TasGram,
                        urun.DigerBilesenGram,
                        urun.IscilikTuru,
                        urun.IscilikTutari,
                        urun.FireHesapTipi,
                        urun.FireDegeri,
                        urun.FireAsamasi,
                        urun.TasMaliyeti,
                        urun.DigerMaliyet,
                        urun.SatisFiyatiTipi,
                        urun.SatisFiyatiDegeri,
                        urun.Aciklama,
                        urun.Model,
                        urun.Koleksiyon,
                        urun.Uretici,
                        urun.GorselDosyaId,
                        GorselAdi = urun.GorselAdi ?? string.Empty,
                        urun.AnaUrunId,
                        urun.VaryantEtiketi,
                        urun.AktifMi,
                        urun.GuncelleyenKullaniciId,
                        urun.GuncellemeTarihi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> FiyatGuncelleAsync(Urun urun, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(urun);
        FirmaIdDogrula(urun.FirmaId);
        if (urun.Id <= 0)
        {
            throw new ArgumentException("Ürün Id geçersiz.", nameof(urun));
        }

        return CalistirIslemAsync(
            IslemUrunGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Urun"
                    SET "SatisFiyatiTipi" = @SatisFiyatiTipi,
                        "SatisFiyatiDegeri" = @SatisFiyatiDegeri,
                        "GuncelSatisFiyati" = @GuncelSatisFiyati,
                        "GuncelMaliyet" = @GuncelMaliyet,
                        "FiyatGuncellemeTarihi" = @FiyatGuncellemeTarihi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = COALESCE(@GuncellemeTarihi, NOW())
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    new
                    {
                        urun.Id,
                        urun.FirmaId,
                        urun.SatisFiyatiTipi,
                        urun.SatisFiyatiDegeri,
                        urun.GuncelSatisFiyati,
                        urun.GuncelMaliyet,
                        urun.FiyatGuncellemeTarihi,
                        urun.GuncelleyenKullaniciId,
                        urun.GuncellemeTarihi
                    },
                    ct);

                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task FiyatGecmisiEkleAsync(
        int firmaId,
        int urunId,
        string satisFiyatiTipi,
        decimal? eskiMaliyet,
        decimal? yeniMaliyet,
        decimal? eskiSatisFiyati,
        decimal? yeniSatisFiyati,
        string kaynak,
        int? olusturanKullaniciId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        await oturum.YurutAsync(
            """
            INSERT INTO "UrunFiyatGecmisi"
                ("FirmaId", "UrunId", "SatisFiyatiTipi", "EskiMaliyet", "YeniMaliyet",
                 "EskiSatisFiyati", "YeniSatisFiyati", "Kaynak", "OlusturanKullaniciId", "OlusturmaTarihi")
            VALUES
                (@firmaId, @urunId, @satisFiyatiTipi, @eskiMaliyet, @yeniMaliyet,
                 @eskiSatisFiyati, @yeniSatisFiyati, @kaynak, @olusturanKullaniciId, NOW())
            """,
            new
            {
                firmaId, urunId, satisFiyatiTipi, eskiMaliyet, yeniMaliyet,
                eskiSatisFiyati, yeniSatisFiyati, kaynak, olusturanKullaniciId
            },
            iptalToken);
    }

    public async Task<IReadOnlyList<Aurix.Application.DTOs.UrunFiyatGecmisiDto>> FiyatGecmisiListeleAsync(
        int firmaId, int urunId, int limit = 50, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var lim = limit <= 0 ? 50 : Math.Min(limit, 200);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<Aurix.Application.DTOs.UrunFiyatGecmisiDto>(
            """
            SELECT "Id", "UrunId", "SatisFiyatiTipi", "EskiMaliyet", "YeniMaliyet",
                   "EskiSatisFiyati", "YeniSatisFiyati", "Kaynak", "OlusturanKullaniciId", "OlusturmaTarihi"
            FROM "UrunFiyatGecmisi"
            WHERE "FirmaId" = @firmaId AND "UrunId" = @urunId
            ORDER BY "OlusturmaTarihi" DESC, "Id" DESC
            LIMIT @lim
            """,
            new { firmaId, urunId, lim },
            iptalToken);
        return liste.ToList();
    }

    public async Task<IReadOnlyList<Urun>> OtomatikFiyatliUrunleriGetirAsync(
        int firmaId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<Urun>(
            $"""
            SELECT {UrunKolonlari}
            FROM "Urun"
            WHERE "FirmaId" = @firmaId
              AND "AktifMi" = TRUE
              AND "SatisFiyatiTipi" IN ('Otomatik', 'MaliyetYuzdeKar', 'MaliyetSabitKar')
            """,
            new { firmaId },
            iptalToken);
        return liste.ToList();
    }

    public Task<bool> PasifYapAsync(
        int firmaId,
        int id,
        int guncelleyenKullaniciId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(id);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(guncelleyenKullaniciId));
        }

        return CalistirIslemAsync(
            IslemUrunPasif,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Urun"
                    SET "AktifMi" = FALSE,
                        "GuncelleyenKullaniciId" = @guncelleyenKullaniciId,
                        "GuncellemeTarihi" = NOW()
                    WHERE "Id" = @id AND "FirmaId" = @firmaId AND "AktifMi" = TRUE
                    """,
                    new { id, firmaId, guncelleyenKullaniciId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> AktifeAlAsync(
        int firmaId,
        int id,
        int guncelleyenKullaniciId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(id);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(guncelleyenKullaniciId));
        }

        return CalistirIslemAsync(
            IslemUrunAktif,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Urun"
                    SET "AktifMi" = TRUE,
                        "GuncelleyenKullaniciId" = @guncelleyenKullaniciId,
                        "GuncellemeTarihi" = NOW()
                    WHERE "Id" = @id AND "FirmaId" = @firmaId AND "AktifMi" = FALSE
                    """,
                    new { id, firmaId, guncelleyenKullaniciId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> KullanimVarMiAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "Stok" s
                WHERE s."UrunId" = @urunId AND s."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "StokHareket" h
                WHERE h."UrunId" = @urunId AND h."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1
                FROM "SatisKalem" k
                INNER JOIN "Satis" sa ON sa."Id" = k."SatisId"
                WHERE k."UrunId" = @urunId AND sa."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1
                FROM "AlisKalem" k
                INNER JOIN "Alis" a ON a."Id" = k."AlisId"
                WHERE k."UrunId" = @urunId AND a."FirmaId" = @firmaId
            )
            OR EXISTS (
                SELECT 1 FROM "Tamir" t
                WHERE t."UrunId" = @urunId AND t."FirmaId" = @firmaId
            )
            """,
            new { urunId, firmaId },
            iptalToken);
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
            IslemUrunSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "Urun"
                    WHERE "Id" = @id AND "FirmaId" = @firmaId
                    """,
                    new { id, firmaId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    // —— Barkod ——

    public async Task<IReadOnlyList<UrunBarkod>> BarkodlariGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<UrunBarkod>(
            """
            SELECT b."Id", b."FirmaId", b."UrunId", b."Barkod", b."BarkodTipi",
                   b."AktifMi", b."OlusturmaTarihi"
            FROM "UrunBarkod" b
            INNER JOIN "Urun" u ON u."Id" = b."UrunId"
            WHERE b."UrunId" = @urunId
              AND b."FirmaId" = @firmaId
              AND u."FirmaId" = @firmaId
            ORDER BY b."BarkodTipi", b."Id"
            """,
            new { firmaId, urunId },
            iptalToken);
    }

    public async Task<bool> BarkodVarMiAsync(
        int firmaId, string barkod, int? haricUrunId = null, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "UrunBarkod"
                WHERE "FirmaId" = @firmaId AND "Barkod" = @barkod
                  AND (@haricUrunId IS NULL OR "UrunId" <> @haricUrunId)
            )
            """,
            new { firmaId, barkod, haricUrunId },
            iptalToken);
    }

    public async Task<int> BarkodEkleAsync(
        int firmaId,
        UrunBarkod barkod,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(barkod);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(barkod.UrunId);

        try
        {
            return await CalistirIslemAsync(
                IslemBarkodEkle,
                async (kapsam, ct) =>
                {
                    await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, barkod.UrunId, ct);
                    barkod.FirmaId = firmaId;

                    var id = await kapsam.SkalerAsync<int>(
                        """
                        INSERT INTO "UrunBarkod"
                            ("FirmaId", "UrunId", "Barkod", "BarkodTipi", "AktifMi", "OlusturmaTarihi")
                        VALUES
                            (@FirmaId, @UrunId, @Barkod, @BarkodTipi, @AktifMi, COALESCE(@OlusturmaTarihi, NOW()))
                        RETURNING "Id"
                        """,
                        new
                        {
                            barkod.FirmaId,
                            barkod.UrunId,
                            barkod.Barkod,
                            barkod.BarkodTipi,
                            barkod.AktifMi,
                            barkod.OlusturmaTarihi
                        },
                        ct);

                    barkod.Id = id;
                    return id;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(UrunKurallari.BarkodTekrarMesaji);
        }
    }

    public async Task<bool> BarkodGuncelleAsync(
        int firmaId,
        UrunBarkod barkod,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(barkod);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(barkod.UrunId);
        if (barkod.Id <= 0)
        {
            throw new ArgumentException("Barkod Id geçersiz.", nameof(barkod));
        }

        try
        {
            return await CalistirIslemAsync(
                IslemBarkodGuncelle,
                async (kapsam, ct) =>
                {
                    var etkilenen = await kapsam.YurutAsync(
                        """
                        UPDATE "UrunBarkod" b
                        SET "Barkod" = @Barkod,
                            "BarkodTipi" = @BarkodTipi,
                            "AktifMi" = @AktifMi
                        FROM "Urun" u
                        WHERE b."Id" = @Id
                          AND b."UrunId" = @UrunId
                          AND b."FirmaId" = @firmaId
                          AND u."Id" = b."UrunId"
                          AND u."FirmaId" = @firmaId
                        """,
                        new
                        {
                            barkod.Id,
                            barkod.UrunId,
                            firmaId,
                            barkod.Barkod,
                            barkod.BarkodTipi,
                            barkod.AktifMi
                        },
                        ct);
                    return etkilenen > 0;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(UrunKurallari.BarkodTekrarMesaji);
        }
    }

    public Task<bool> BarkodPasifYapAsync(
        int firmaId,
        int urunId,
        int barkodId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (barkodId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemBarkodPasif,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunBarkod" b
                    SET "AktifMi" = FALSE
                    FROM "Urun" u
                    WHERE b."Id" = @barkodId
                      AND b."UrunId" = @urunId
                      AND b."FirmaId" = @firmaId
                      AND u."Id" = b."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, barkodId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> BarkodSilAsync(
        int firmaId,
        int urunId,
        int barkodId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (barkodId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemBarkodSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunBarkod" b
                    USING "Urun" u
                    WHERE b."Id" = @barkodId
                      AND b."UrunId" = @urunId
                      AND b."FirmaId" = @firmaId
                      AND u."Id" = b."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, barkodId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task BarkodlariDegistirAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunBarkod> barkodlar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(barkodlar);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        try
        {
            await CalistirIslemAsync(
                IslemBarkodDegistir,
                async (kapsam, ct) =>
                {
                    await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, urunId, ct);

                    await kapsam.YurutAsync(
                        """
                        DELETE FROM "UrunBarkod"
                        WHERE "UrunId" = @urunId AND "FirmaId" = @firmaId
                        """,
                        new { urunId, firmaId },
                        ct);

                    foreach (var barkod in barkodlar)
                    {
                        await kapsam.YurutAsync(
                            """
                            INSERT INTO "UrunBarkod"
                                ("FirmaId", "UrunId", "Barkod", "BarkodTipi", "AktifMi", "OlusturmaTarihi")
                            VALUES
                                (@FirmaId, @UrunId, @Barkod, @BarkodTipi, @AktifMi, COALESCE(@OlusturmaTarihi, NOW()))
                            """,
                            new
                            {
                                FirmaId = firmaId,
                                UrunId = urunId,
                                barkod.Barkod,
                                barkod.BarkodTipi,
                                AktifMi = barkod.AktifMi,
                                barkod.OlusturmaTarihi
                            },
                            ct);
                    }

                    return true;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(UrunKurallari.BarkodTekrarMesaji);
        }
    }

    // —— Taş ——

    public async Task<IReadOnlyList<UrunTas>> TaslariGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<UrunTas>(
            """
            SELECT t."Id", t."UrunId", t."TasId", t."Adet", t."Karat",
                   t."Renk", t."Berraklik", t."Kesim", t."Aciklama", t."BirimMaliyet"
            FROM "UrunTas" t
            INNER JOIN "Urun" u ON u."Id" = t."UrunId"
            WHERE t."UrunId" = @urunId AND u."FirmaId" = @firmaId
            ORDER BY t."Id"
            """,
            new { firmaId, urunId },
            iptalToken);
    }

    public Task<int> TasEkleAsync(
        int firmaId,
        UrunTas urunTas,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(urunTas);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunTas.UrunId);

        return CalistirIslemAsync(
            IslemTasEkle,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, urunTas.UrunId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "UrunTas"
                        ("UrunId", "TasId", "Adet", "Karat", "Renk", "Berraklik", "Kesim", "Aciklama", "BirimMaliyet")
                    VALUES
                        (@UrunId, @TasId, @Adet, @Karat, @Renk, @Berraklik, @Kesim, @Aciklama, @BirimMaliyet)
                    RETURNING "Id"
                    """,
                    new
                    {
                        urunTas.UrunId,
                        urunTas.TasId,
                        urunTas.Adet,
                        urunTas.Karat,
                        urunTas.Renk,
                        urunTas.Berraklik,
                        urunTas.Kesim,
                        urunTas.Aciklama,
                        urunTas.BirimMaliyet
                    },
                    ct);

                urunTas.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> TasGuncelleAsync(
        int firmaId,
        UrunTas urunTas,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(urunTas);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunTas.UrunId);
        if (urunTas.Id <= 0)
        {
            throw new ArgumentException("Ürün taş Id geçersiz.", nameof(urunTas));
        }

        return CalistirIslemAsync(
            IslemTasGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunTas" t
                    SET "TasId" = @TasId,
                        "Adet" = @Adet,
                        "Karat" = @Karat,
                        "Renk" = @Renk,
                        "Berraklik" = @Berraklik,
                        "Kesim" = @Kesim,
                        "Aciklama" = @Aciklama,
                        "BirimMaliyet" = @BirimMaliyet
                    FROM "Urun" u
                    WHERE t."Id" = @Id
                      AND t."UrunId" = @UrunId
                      AND u."Id" = t."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new
                    {
                        urunTas.Id,
                        urunTas.UrunId,
                        firmaId,
                        urunTas.TasId,
                        urunTas.Adet,
                        urunTas.Karat,
                        urunTas.Renk,
                        urunTas.Berraklik,
                        urunTas.Kesim,
                        urunTas.Aciklama,
                        urunTas.BirimMaliyet
                    },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> TasSilAsync(
        int firmaId,
        int urunId,
        int urunTasId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (urunTasId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemTasSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunTas" t
                    USING "Urun" u
                    WHERE t."Id" = @urunTasId
                      AND t."UrunId" = @urunId
                      AND u."Id" = t."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, urunTasId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task TaslariGuncelleAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunTas> taslar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(taslar);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        return CalistirIslemAsync(
            IslemTasDegistir,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, urunId, ct);

                await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunTas" t
                    USING "Urun" u
                    WHERE t."UrunId" = @urunId
                      AND u."Id" = t."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { urunId, firmaId },
                    ct);

                foreach (var satir in taslar)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "UrunTas"
                            ("UrunId", "TasId", "Adet", "Karat", "Renk", "Berraklik", "Kesim", "Aciklama", "BirimMaliyet")
                        VALUES
                            (@UrunId, @TasId, @Adet, @Karat, @Renk, @Berraklik, @Kesim, @Aciklama, @BirimMaliyet)
                        """,
                        new
                        {
                            UrunId = urunId,
                            satir.TasId,
                            satir.Adet,
                            satir.Karat,
                            satir.Renk,
                            satir.Berraklik,
                            satir.Kesim,
                            satir.Aciklama,
                            satir.BirimMaliyet
                        },
                        ct);
                }

                return true;
            },
            iptalToken: iptalToken);
    }

    // —— Taş dışı bileşenler (altın dışı metal / diğer malzeme) ——

    public async Task<IReadOnlyList<UrunBilesen>> BilesenleriGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<UrunBilesen>(
            """
            SELECT bl."Id", bl."FirmaId", bl."UrunId", bl."BilesenTuru", bl."Aciklama",
                   bl."Agirlik", bl."Adet", bl."BirimId", bl."BirimMaliyet",
                   bl."AktifMi", bl."OlusturmaTarihi"
            FROM "UrunBilesen" bl
            INNER JOIN "Urun" u ON u."Id" = bl."UrunId"
            WHERE bl."UrunId" = @urunId AND u."FirmaId" = @firmaId
            ORDER BY bl."Id"
            """,
            new { firmaId, urunId },
            iptalToken);
    }

    public Task<int> BilesenEkleAsync(
        int firmaId,
        UrunBilesen bilesen,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(bilesen);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(bilesen.UrunId);

        return CalistirIslemAsync(
            IslemBilesenEkle,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, bilesen.UrunId, ct);

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "UrunBilesen"
                        ("FirmaId", "UrunId", "BilesenTuru", "Aciklama", "Agirlik", "Adet",
                         "BirimId", "BirimMaliyet", "AktifMi", "OlusturmaTarihi")
                    VALUES
                        (@FirmaId, @UrunId, @BilesenTuru, @Aciklama, @Agirlik, @Adet,
                         @BirimId, @BirimMaliyet, @AktifMi, COALESCE(@OlusturmaTarihi, NOW()))
                    RETURNING "Id"
                    """,
                    new
                    {
                        bilesen.FirmaId,
                        bilesen.UrunId,
                        bilesen.BilesenTuru,
                        bilesen.Aciklama,
                        bilesen.Agirlik,
                        bilesen.Adet,
                        bilesen.BirimId,
                        bilesen.BirimMaliyet,
                        bilesen.AktifMi,
                        bilesen.OlusturmaTarihi
                    },
                    ct);

                bilesen.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> BilesenGuncelleAsync(
        int firmaId,
        UrunBilesen bilesen,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(bilesen);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(bilesen.UrunId);
        if (bilesen.Id <= 0)
        {
            throw new ArgumentException("Ürün bileşen Id geçersiz.", nameof(bilesen));
        }

        return CalistirIslemAsync(
            IslemBilesenGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunBilesen" bl
                    SET "BilesenTuru" = @BilesenTuru,
                        "Aciklama" = @Aciklama,
                        "Agirlik" = @Agirlik,
                        "Adet" = @Adet,
                        "BirimId" = @BirimId,
                        "BirimMaliyet" = @BirimMaliyet,
                        "AktifMi" = @AktifMi
                    FROM "Urun" u
                    WHERE bl."Id" = @Id
                      AND bl."UrunId" = @UrunId
                      AND u."Id" = bl."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new
                    {
                        bilesen.Id,
                        bilesen.UrunId,
                        firmaId,
                        bilesen.BilesenTuru,
                        bilesen.Aciklama,
                        bilesen.Agirlik,
                        bilesen.Adet,
                        bilesen.BirimId,
                        bilesen.BirimMaliyet,
                        bilesen.AktifMi
                    },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> BilesenSilAsync(
        int firmaId,
        int urunId,
        int bilesenId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (bilesenId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemBilesenSil,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunBilesen" bl
                    USING "Urun" u
                    WHERE bl."Id" = @bilesenId
                      AND bl."UrunId" = @urunId
                      AND u."Id" = bl."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, bilesenId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task BilesenleriGuncelleAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunBilesen> bilesenler,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(bilesenler);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        return CalistirIslemAsync(
            IslemBilesenDegistir,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, urunId, ct);

                await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunBilesen" bl
                    USING "Urun" u
                    WHERE bl."UrunId" = @urunId
                      AND u."Id" = bl."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { urunId, firmaId },
                    ct);

                foreach (var satir in bilesenler)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "UrunBilesen"
                            ("FirmaId", "UrunId", "BilesenTuru", "Aciklama", "Agirlik", "Adet",
                             "BirimId", "BirimMaliyet", "AktifMi", "OlusturmaTarihi")
                        VALUES
                            (@FirmaId, @UrunId, @BilesenTuru, @Aciklama, @Agirlik, @Adet,
                             @BirimId, @BirimMaliyet, @AktifMi, NOW())
                        """,
                        new
                        {
                            FirmaId = firmaId,
                            UrunId = urunId,
                            satir.BilesenTuru,
                            satir.Aciklama,
                            satir.Agirlik,
                            satir.Adet,
                            satir.BirimId,
                            satir.BirimMaliyet,
                            satir.AktifMi
                        },
                        ct);
                }

                return true;
            },
            iptalToken: iptalToken);
    }

    // —— Sertifika ——

    public async Task<IReadOnlyList<UrunSertifika>> SertifikalariGetirAsync(
        int firmaId,
        int urunId,
        bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<UrunSertifika>(
            """
            SELECT s."Id", s."FirmaId", s."UrunId", s."SertifikaNo", s."SertifikaTuru",
                   s."SertifikaKurumu", s."SertifikaTarihi", s."Aciklama",
                   s."DosyaId", s."BelgeAdi", s."AktifMi", s."OlusturmaTarihi"
            FROM "UrunSertifika" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId"
            WHERE s."UrunId" = @urunId
              AND s."FirmaId" = @firmaId
              AND u."FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR s."AktifMi" = @aktifMi)
            ORDER BY s."SertifikaTarihi" DESC NULLS LAST, s."Id" DESC
            """,
            new { firmaId, urunId, aktifMi },
            iptalToken);
    }

    public async Task<UrunSertifika?> SertifikaGetirAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (sertifikaId <= 0)
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<UrunSertifika>(
            """
            SELECT s."Id", s."FirmaId", s."UrunId", s."SertifikaNo", s."SertifikaTuru",
                   s."SertifikaKurumu", s."SertifikaTarihi", s."Aciklama",
                   s."DosyaId", s."BelgeAdi", s."AktifMi", s."OlusturmaTarihi"
            FROM "UrunSertifika" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId"
            WHERE s."Id" = @sertifikaId
              AND s."UrunId" = @urunId
              AND s."FirmaId" = @firmaId
              AND u."FirmaId" = @firmaId
            LIMIT 1
            """,
            new { firmaId, urunId, sertifikaId },
            iptalToken);
    }

    public Task<int> SertifikaEkleAsync(
        int firmaId,
        UrunSertifika sertifika,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(sertifika);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(sertifika.UrunId);

        return CalistirIslemAsync(
            IslemSertifikaEkle,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, sertifika.UrunId, ct);
                sertifika.FirmaId = firmaId;

                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "UrunSertifika"
                        ("FirmaId", "UrunId", "SertifikaNo", "SertifikaTuru", "SertifikaKurumu",
                         "SertifikaTarihi", "Aciklama", "DosyaId", "BelgeAdi", "AktifMi", "OlusturmaTarihi")
                    VALUES
                        (@FirmaId, @UrunId, @SertifikaNo, @SertifikaTuru, @SertifikaKurumu,
                         @SertifikaTarihi, @Aciklama, @DosyaId, @BelgeAdi, @AktifMi,
                         COALESCE(@OlusturmaTarihi, NOW()))
                    RETURNING "Id"
                    """,
                    new
                    {
                        sertifika.FirmaId,
                        sertifika.UrunId,
                        sertifika.SertifikaNo,
                        sertifika.SertifikaTuru,
                        sertifika.SertifikaKurumu,
                        sertifika.SertifikaTarihi,
                        sertifika.Aciklama,
                        sertifika.DosyaId,
                        sertifika.BelgeAdi,
                        sertifika.AktifMi,
                        sertifika.OlusturmaTarihi
                    },
                    ct);

                sertifika.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> SertifikaGuncelleAsync(
        int firmaId,
        UrunSertifika sertifika,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(sertifika);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(sertifika.UrunId);
        if (sertifika.Id <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemSertifikaGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunSertifika" s
                    SET "SertifikaNo" = @SertifikaNo,
                        "SertifikaTuru" = @SertifikaTuru,
                        "SertifikaKurumu" = @SertifikaKurumu,
                        "SertifikaTarihi" = @SertifikaTarihi,
                        "Aciklama" = @Aciklama,
                        "DosyaId" = @DosyaId,
                        "BelgeAdi" = @BelgeAdi
                    FROM "Urun" u
                    WHERE s."Id" = @Id
                      AND s."UrunId" = @UrunId
                      AND s."FirmaId" = @firmaId
                      AND u."Id" = s."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new
                    {
                        firmaId,
                        sertifika.Id,
                        sertifika.UrunId,
                        sertifika.SertifikaNo,
                        sertifika.SertifikaTuru,
                        sertifika.SertifikaKurumu,
                        sertifika.SertifikaTarihi,
                        sertifika.Aciklama,
                        sertifika.DosyaId,
                        sertifika.BelgeAdi
                    },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> SertifikaPasifYapAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (sertifikaId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemSertifikaPasif,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunSertifika" s
                    SET "AktifMi" = FALSE
                    FROM "Urun" u
                    WHERE s."Id" = @sertifikaId
                      AND s."UrunId" = @urunId
                      AND s."FirmaId" = @firmaId
                      AND u."Id" = s."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, sertifikaId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> SertifikaAktifeAlAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);
        if (sertifikaId <= 0)
        {
            return Task.FromResult(false);
        }

        return CalistirIslemAsync(
            IslemSertifikaAktif,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "UrunSertifika" s
                    SET "AktifMi" = TRUE
                    FROM "Urun" u
                    WHERE s."Id" = @sertifikaId
                      AND s."UrunId" = @urunId
                      AND s."FirmaId" = @firmaId
                      AND u."Id" = s."UrunId"
                      AND u."FirmaId" = @firmaId
                    """,
                    new { firmaId, urunId, sertifikaId },
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public Task SertifikalariDegistirAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunSertifika> sertifikalar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(sertifikalar);
        FirmaIdDogrula(firmaId);
        UrunIdDogrula(urunId);

        return CalistirIslemAsync(
            IslemSertifikaDegistir,
            async (kapsam, ct) =>
            {
                await UrunFirmaAidiyetiDogrulaAsync(kapsam, firmaId, urunId, ct);

                await kapsam.YurutAsync(
                    """
                    DELETE FROM "UrunSertifika" s
                    USING "Urun" u
                    WHERE s."UrunId" = @urunId
                      AND u."Id" = s."UrunId"
                      AND u."FirmaId" = @firmaId
                      AND s."FirmaId" = @firmaId
                    """,
                    new { urunId, firmaId },
                    ct);

                foreach (var satir in sertifikalar)
                {
                    await kapsam.YurutAsync(
                        """
                        INSERT INTO "UrunSertifika"
                            ("FirmaId", "UrunId", "SertifikaNo", "SertifikaTuru", "SertifikaKurumu",
                             "SertifikaTarihi", "Aciklama", "DosyaId", "BelgeAdi", "AktifMi", "OlusturmaTarihi")
                        VALUES
                            (@FirmaId, @UrunId, @SertifikaNo, @SertifikaTuru, @SertifikaKurumu,
                             @SertifikaTarihi, @Aciklama, @DosyaId, @BelgeAdi, @AktifMi,
                             COALESCE(@OlusturmaTarihi, NOW()))
                        """,
                        new
                        {
                            FirmaId = firmaId,
                            UrunId = urunId,
                            satir.SertifikaNo,
                            satir.SertifikaTuru,
                            satir.SertifikaKurumu,
                            satir.SertifikaTarihi,
                            satir.Aciklama,
                            satir.DosyaId,
                            satir.BelgeAdi,
                            satir.AktifMi,
                            satir.OlusturmaTarihi
                        },
                        ct);
                }

                return true;
            },
            iptalToken: iptalToken);
    }

    // —— Tanımlar ——

    public async Task<IReadOnlyList<UrunGrubu>> UrunGruplariniGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<UrunGrubu>(
            """
            SELECT "Id", "FirmaId", "UstGrupId", "Kod", "Ad", "SiraNo", "AktifMi", "OlusturmaTarihi"
            FROM "UrunGrubu"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "SiraNo", "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    public async Task<UrunGrubu?> UrunGrubuGetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<UrunGrubu>(
            """
            SELECT "Id", "FirmaId", "UstGrupId", "Kod", "Ad", "SiraNo", "AktifMi", "OlusturmaTarihi"
            FROM "UrunGrubu"
            WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id },
            iptalToken);
    }

    public async Task<bool> UrunGrubuKullaniliyorMuAsync(
        int firmaId,
        int urunGrubuId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (urunGrubuId <= 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Urun"
            WHERE "FirmaId" = @firmaId AND "UrunGrubuId" = @urunGrubuId
            """,
            new { firmaId, urunGrubuId },
            iptalToken);
        return adet > 0;
    }

    public async Task<bool> UrunGrubuKodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var k = (kod ?? string.Empty).Trim();
        if (k.Length == 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "UrunGrubu"
            WHERE "FirmaId" = @firmaId
              AND LOWER(TRIM("Kod")) = LOWER(@kod)
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, kod = k, haricId },
            iptalToken);
        return adet > 0;
    }

    public async Task<int> UrunGrubuEkleAsync(UrunGrubu kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        try
        {
            return await CalistirIslemAsync(
                "UrunGrubuEkle",
                async (kapsam, ct) =>
                {
                    var id = await kapsam.SkalerAsync<int>(
                        """
                        INSERT INTO "UrunGrubu"
                            ("FirmaId", "UstGrupId", "Kod", "Ad", "SiraNo", "AktifMi", "OlusturmaTarihi")
                        VALUES
                            (@FirmaId, @UstGrupId, @Kod, @Ad, @SiraNo, @AktifMi, @OlusturmaTarihi)
                        RETURNING "Id"
                        """,
                        kayit,
                        ct);
                    kayit.Id = id;
                    return id;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(UrunGrubuKurallari.KodTekrarMesaji);
        }
    }

    public async Task<bool> UrunGrubuGuncelleAsync(UrunGrubu kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        try
        {
            return await CalistirIslemAsync(
                "UrunGrubuGuncelle",
                async (kapsam, ct) =>
                {
                    var n = await kapsam.YurutAsync(
                        """
                        UPDATE "UrunGrubu"
                        SET "UstGrupId" = @UstGrupId,
                            "Kod" = @Kod,
                            "Ad" = @Ad,
                            "SiraNo" = @SiraNo,
                            "AktifMi" = @AktifMi
                        WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                        """,
                        kayit,
                        ct);
                    return n > 0;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(UrunGrubuKurallari.KodTekrarMesaji);
        }
    }

    public async Task<IReadOnlyList<Maden>> MadenleriGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Maden>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "Maden"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    public async Task<IReadOnlyList<Ayar>> AyarlariGetirAsync(
        int firmaId,
        int? madenId = null,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Ayar>(
            """
            SELECT "Id", "FirmaId", "MadenId", "Kod", "Ad", "Milyem",
                   "Aciklama", "VarsayilanMi", "AktifMi", "OlusturmaTarihi"
            FROM "Ayar"
            WHERE "FirmaId" = @firmaId
              AND (@madenId IS NULL OR "MadenId" = @madenId)
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "MadenId", "Kod", "Id"
            """,
            new { firmaId, madenId, aktifMi },
            iptalToken);
    }

    public async Task<Ayar?> AyarGetirAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<Ayar>(
            """
            SELECT "Id", "FirmaId", "MadenId", "Kod", "Ad", "Milyem",
                   "Aciklama", "VarsayilanMi", "AktifMi", "OlusturmaTarihi"
            FROM "Ayar"
            WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id },
            iptalToken);
    }

    public async Task<bool> AyarKoduVarMiAsync(
        int firmaId, int madenId, string kod, int? haricId = null, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "Ayar"
                WHERE "FirmaId" = @firmaId AND "MadenId" = @madenId AND LOWER("Kod") = LOWER(@kod)
                  AND (@haricId IS NULL OR "Id" <> @haricId)
            )
            """,
            new { firmaId, madenId, kod, haricId },
            iptalToken);
    }

    public async Task<int> AyarOlusturAsync(Ayar ayar, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(ayar);
        FirmaIdDogrula(ayar.FirmaId);

        return await CalistirIslemAsync(
            "AyarOlustur",
            async (kapsam, ct) =>
            {
                if (ayar.VarsayilanMi)
                {
                    await VarsayilaniTemizleAsync(kapsam, ayar.FirmaId, ayar.MadenId, haricId: null, ct);
                }

                return await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Ayar" ("FirmaId", "MadenId", "Kod", "Ad", "Milyem", "Aciklama", "VarsayilanMi", "AktifMi", "OlusturmaTarihi")
                    VALUES (@FirmaId, @MadenId, @Kod, @Ad, @Milyem, @Aciklama, @VarsayilanMi, @AktifMi, @OlusturmaTarihi)
                    RETURNING "Id"
                    """,
                    ayar,
                    ct);
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> AyarGuncelleAsync(Ayar ayar, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(ayar);
        FirmaIdDogrula(ayar.FirmaId);

        return await CalistirIslemAsync(
            "AyarGuncelle",
            async (kapsam, ct) =>
            {
                if (ayar.VarsayilanMi)
                {
                    await VarsayilaniTemizleAsync(kapsam, ayar.FirmaId, ayar.MadenId, haricId: ayar.Id, ct);
                }

                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Ayar"
                    SET "MadenId" = @MadenId, "Kod" = @Kod, "Ad" = @Ad, "Milyem" = @Milyem,
                        "Aciklama" = @Aciklama, "VarsayilanMi" = @VarsayilanMi, "AktifMi" = @AktifMi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    ayar,
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    private static Task VarsayilaniTemizleAsync(
        Aurix.Application.Interfaces.IFirmaDbIslemKapsami kapsam, int firmaId, int madenId, int? haricId, CancellationToken ct) =>
        kapsam.YurutAsync(
            """
            UPDATE "Ayar" SET "VarsayilanMi" = FALSE
            WHERE "FirmaId" = @firmaId AND "MadenId" = @madenId AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, madenId, haricId },
            ct);

    public async Task<IReadOnlyList<Birim>> BirimleriGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Birim>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "Birim"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    public async Task<IReadOnlyList<Marka>> MarkalariGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Marka>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "Marka"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    public async Task<Marka?> MarkaGetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<Marka>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "Marka"
            WHERE "FirmaId" = @firmaId AND "Id" = @id
            """,
            new { firmaId, id },
            iptalToken);
    }

    public async Task<bool> MarkaKullaniliyorMuAsync(
        int firmaId,
        int markaId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (markaId <= 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Urun"
            WHERE "FirmaId" = @firmaId AND "MarkaId" = @markaId
            """,
            new { firmaId, markaId },
            iptalToken);
        return adet > 0;
    }

    public async Task<bool> MarkaKodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        var k = (kod ?? string.Empty).Trim();
        if (k.Length == 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Marka"
            WHERE "FirmaId" = @firmaId
              AND LOWER(TRIM("Kod")) = LOWER(@kod)
              AND (@haricId IS NULL OR "Id" <> @haricId)
            """,
            new { firmaId, kod = k, haricId },
            iptalToken);
        return adet > 0;
    }

    public async Task<int> MarkaEkleAsync(Marka kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        try
        {
            return await CalistirIslemAsync(
                "MarkaEkle",
                async (kapsam, ct) =>
                {
                    var id = await kapsam.SkalerAsync<int>(
                        """
                        INSERT INTO "Marka" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                        VALUES (@FirmaId, @Kod, @Ad, @AktifMi, @OlusturmaTarihi)
                        RETURNING "Id"
                        """,
                        kayit,
                        ct);
                    kayit.Id = id;
                    return id;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(MarkaKurallari.KodTekrarMesaji);
        }
    }

    public async Task<bool> MarkaGuncelleAsync(Marka kayit, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        try
        {
            return await CalistirIslemAsync(
                "MarkaGuncelle",
                async (kapsam, ct) =>
                {
                    var n = await kapsam.YurutAsync(
                        """
                        UPDATE "Marka"
                        SET "Kod" = @Kod, "Ad" = @Ad, "AktifMi" = @AktifMi
                        WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                        """,
                        kayit,
                        ct);
                    return n > 0;
                },
                iptalToken: iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException(MarkaKurallari.KodTekrarMesaji);
        }
    }

    public async Task<IReadOnlyList<Tas>> TasTurleriniGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.SorgulaAsync<Tas>(
            """
            SELECT "Id", "FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi"
            FROM "Tas"
            WHERE "FirmaId" = @firmaId
              AND (@aktifMi IS NULL OR "AktifMi" = @aktifMi)
            ORDER BY "Ad", "Id"
            """,
            new { firmaId, aktifMi },
            iptalToken);
    }

    // —— yardımcılar ——

    private static async Task UrunFirmaAidiyetiDogrulaAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int urunId,
        CancellationToken iptalToken)
    {
        var sayi = await kapsam.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Urun"
            WHERE "Id" = @urunId AND "FirmaId" = @firmaId
            """,
            new { urunId, firmaId },
            iptalToken);

        if (sayi == 0)
        {
            throw new InvalidOperationException(
                "Ürün kartı bulunamadı veya firmaya ait değil.");
        }
    }

    private static void UrunIdDogrula(int urunId)
    {
        if (urunId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(urunId), "UrunId geçersiz.");
        }
    }

}
