using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Npgsql;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB Kur — append-only geçmiş; güncel = DISTINCT ON kod.</summary>
public sealed class KurRepository : FirmaDbRepositoryTemeli, IKurRepository
{
    private const string IslemKurEkle = "KurEkle";
    private const string IslemKurPasif = "KurPasif";

    private const string SelectKolonlar =
        """
        k."Id", k."FirmaId", k."KurTuru", k."Kod", k."Ad",
        k."Alis", k."Satis", k."ParaBirimi", k."Tarih", k."Kaynak",
        k."AyarId", a."Ad" AS "AyarAd", k."AktifMi",
        k."OlusturanKullaniciId",
        u."AdSoyad" AS "OlusturanKullaniciAd",
        k."OlusturmaTarihi"
        """;

    public KurRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<KurSatir?> GetirAsync(int firmaId, int id, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<KurSatir>(
            $"""
            SELECT {SelectKolonlar}
            FROM "Kur" k
            LEFT JOIN "Ayar" a ON a."Id" = k."AyarId"
            LEFT JOIN "Kullanici" u ON u."Id" = k."OlusturanKullaniciId"
            WHERE k."FirmaId" = @firmaId AND k."Id" = @id
            """,
            new { firmaId, id },
            ct);
    }

    public async Task<IReadOnlyList<KurSatir>> GuncelListeleAsync(
        int firmaId,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var gun = (tarih ?? DateTime.UtcNow).Date;
        var tur = string.IsNullOrWhiteSpace(kurTuru) ? null : kurTuru.Trim();

        await using var oturum = await OturumAcAsync(ct);
        var liste = await oturum.SorgulaAsync<KurSatir>(
            $"""
            SELECT DISTINCT ON (k."KurTuru", k."Kod")
                   {SelectKolonlar}
            FROM "Kur" k
            LEFT JOIN "Ayar" a ON a."Id" = k."AyarId"
            LEFT JOIN "Kullanici" u ON u."Id" = k."OlusturanKullaniciId"
            WHERE k."FirmaId" = @firmaId
              AND k."AktifMi" = TRUE
              AND k."Tarih" <= @gun
              AND (@tur::text IS NULL OR k."KurTuru" = @tur::text)
            ORDER BY k."KurTuru", k."Kod", k."Tarih" DESC, k."Id" DESC
            """,
            new { firmaId, gun, tur },
            ct);
        return liste.ToList();
    }

    public async Task<KurSatir?> GuncelGetirAsync(
        int firmaId,
        string kod,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var gun = (tarih ?? DateTime.UtcNow).Date;
        var k = kod.Trim().ToUpperInvariant();
        var tur = string.IsNullOrWhiteSpace(kurTuru) ? null : kurTuru.Trim();

        await using var oturum = await OturumAcAsync(ct);
        return await oturum.TekVeyaVarsayilanAsync<KurSatir>(
            $"""
            SELECT {SelectKolonlar}
            FROM "Kur" k
            LEFT JOIN "Ayar" a ON a."Id" = k."AyarId"
            LEFT JOIN "Kullanici" u ON u."Id" = k."OlusturanKullaniciId"
            WHERE k."FirmaId" = @firmaId
              AND k."AktifMi" = TRUE
              AND k."Kod" = @k
              AND k."Tarih" <= @gun
              AND (@tur::text IS NULL OR k."KurTuru" = @tur::text)
            ORDER BY k."Tarih" DESC, k."Id" DESC
            LIMIT 1
            """,
            new { firmaId, k, gun, tur },
            ct);
    }

    public async Task<(IReadOnlyList<KurSatir> Liste, int Toplam)> GecmisListeleAsync(
        int firmaId,
        string? kurTuru,
        string? kod,
        DateTime? baslangic,
        DateTime? bitis,
        string? kaynak,
        bool? aktifMi,
        int limit,
        int offset,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tur = string.IsNullOrWhiteSpace(kurTuru) ? null : kurTuru.Trim();
        var k = string.IsNullOrWhiteSpace(kod) ? null : kod.Trim().ToUpperInvariant();
        var kay = string.IsNullOrWhiteSpace(kaynak) ? null : kaynak.Trim();
        var bas = baslangic?.Date;
        var bit = bitis?.Date;

        await using var oturum = await OturumAcAsync(ct);

        const string where =
            """
            WHERE k."FirmaId" = @firmaId
              AND (@tur::text IS NULL OR k."KurTuru" = @tur::text)
              AND (@kod::text IS NULL OR k."Kod" = @kod::text)
              AND (@kaynak::text IS NULL OR k."Kaynak" = @kaynak::text)
              AND (@aktifMi::boolean IS NULL OR k."AktifMi" = @aktifMi::boolean)
              AND (@bas::date IS NULL OR k."Tarih" >= @bas::date)
              AND (@bit::date IS NULL OR k."Tarih" <= @bit::date)
            """;

        var p = new { firmaId, tur, kod = k, kaynak = kay, aktifMi, bas, bit, lim, off };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "Kur" k {where}""",
            p,
            ct);

        var liste = await oturum.SorgulaAsync<KurSatir>(
            $"""
            SELECT {SelectKolonlar}
            FROM "Kur" k
            LEFT JOIN "Ayar" a ON a."Id" = k."AyarId"
            LEFT JOIN "Kullanici" u ON u."Id" = k."OlusturanKullaniciId"
            {where}
            ORDER BY k."Tarih" DESC, k."Id" DESC
            LIMIT @lim OFFSET @off
            """,
            p,
            ct);

        return (liste.ToList(), toplam);
    }

    public async Task<bool> AyniBusinessKeyVarMiAsync(
        int firmaId,
        string kurTuru,
        string kod,
        DateTime tarih,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var tur = kurTuru.Trim();
        var k = kod.Trim().ToUpperInvariant();
        var gun = tarih.Date;

        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM "Kur"
                WHERE "FirmaId" = @firmaId
                  AND "KurTuru" = @tur
                  AND "Kod" = @k
                  AND "Tarih" = @gun
            )
            """,
            new { firmaId, tur, k, gun },
            ct);
    }

    public async Task<int> OlusturAsync(Kur kayit, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        try
        {
            return await CalistirIslemAsync(
                IslemKurEkle,
                async (kapsam, iptal) =>
                {
                    kayit.Id = await kapsam.SkalerAsync<int>(
                        """
                        INSERT INTO "Kur"
                        ("FirmaId", "KurTuru", "Kod", "Ad", "Alis", "Satis", "ParaBirimi",
                         "Tarih", "Kaynak", "AyarId", "AktifMi",
                         "OlusturanKullaniciId", "OlusturmaTarihi")
                        VALUES
                        (@FirmaId, @KurTuru, @Kod, @Ad, @Alis, @Satis, @ParaBirimi,
                         @Tarih, @Kaynak, @AyarId, @AktifMi,
                         @OlusturanKullaniciId, @OlusturmaTarihi)
                        RETURNING "Id"
                        """,
                        kayit,
                        iptal);
                    return kayit.Id;
                },
                iptalToken: ct);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DomainKuralIhlaliException("Bu tarih için aynı kur zaten kayıtlı.");
        }
    }

    public Task PasifeAlAsync(Kur kayit, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaIdDogrula(kayit.FirmaId);
        return CalistirIslemAsync(
            IslemKurPasif,
            async (kapsam, iptal) =>
            {
                await kapsam.YurutAsync(
                    """
                    UPDATE "Kur" SET
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    kayit,
                    iptal);
            },
            iptalToken: ct);
    }

    public async Task<bool> AyarVarMiAsync(int firmaId, int ayarId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<bool>(
            """
            SELECT EXISTS(
                SELECT 1 FROM "Ayar"
                WHERE "Id" = @ayarId AND "FirmaId" = @firmaId AND "AktifMi" = TRUE)
            """,
            new { firmaId, ayarId },
            ct);
    }

    /// <summary>
    /// Bir ayarın milyemini döner — aktif/pasif farkı gözetmez. Ürünün zaten bağlı olduğu bir
    /// ayar sonradan pasife alınsa bile mevcut maliyet/fiyat hesaplamaları doğru kalmalıdır
    /// (yalnızca YENİ seçimlerde pasif ayar engellenir — bkz. AyarKurallari.SecimIcinUygunOlmali).
    /// </summary>
    public async Task<decimal?> AyarMilyemGetirAsync(int firmaId, int ayarId, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(ct);
        return await oturum.SkalerAsync<decimal?>(
            """
            SELECT "Milyem" FROM "Ayar"
            WHERE "Id" = @ayarId AND "FirmaId" = @firmaId
            """,
            new { firmaId, ayarId },
            ct);
    }

}
