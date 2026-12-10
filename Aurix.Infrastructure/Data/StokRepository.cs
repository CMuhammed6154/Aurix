using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB şube bazlı stok bakiyesi ve stok hareketleri (Dapper).</summary>
public sealed class StokRepository : FirmaDbRepositoryTemeli, IStokRepository
{
    private const string IslemStokOlustur = "StokOlustur";
    private const string IslemStokGuncelle = "StokGuncelle";
    private const string IslemStokHareketUygula = "StokHareketUygula";
    private const string IslemStokTransfer = "StokTransfer";

    public StokRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<StokListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        int? subeId = null,
        int? urunId = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (yetkiliSubeIdleri is null || yetkiliSubeIdleri.Count == 0)
        {
            return (Array.Empty<StokListeSatir>(), 0);
        }

        var yetkili = yetkiliSubeIdleri.Where(id => id > 0).Distinct().ToArray();
        if (yetkili.Length == 0)
        {
            return (Array.Empty<StokListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE s."FirmaId" = @firmaId
              AND s."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR s."SubeId" = @subeId)
              AND (@urunId IS NULL OR s."UrunId" = @urunId)
              AND (
                    @arama IS NULL
                    OR u."UrunNo" ILIKE @arama
                    OR u."UrunAdi" ILIKE @arama
                    OR sub."SubeAdi" ILIKE @arama
                  )
            """;

        var parametre = new
        {
            firmaId,
            yetkili,
            subeId,
            urunId,
            arama = aramaMetin,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""
            SELECT COUNT(*)::int
            FROM "Stok" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId" AND u."FirmaId" = s."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = s."SubeId"
            {where}
            """,
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<StokListeSatir>(
            $"""
            SELECT s."Id", s."UrunId", u."UrunNo", u."UrunAdi",
                   s."SubeId", sub."SubeAdi",
                   s."Miktar", s."Gram", s."HasGram", s."BirimMaliyet", u."KritikStokMiktari"
            FROM "Stok" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId" AND u."FirmaId" = s."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = s."SubeId"
            {where}
            ORDER BY u."UrunNo", s."SubeId", s."Id"
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<StokDetaySatir?> GetirAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<StokDetaySatir>(
            """
            SELECT s."Id", s."FirmaId", s."SubeId", sub."SubeAdi",
                   s."UrunId", u."UrunNo", u."UrunAdi", u."AktifMi" AS "UrunAktifMi",
                   s."Miktar", s."Gram", s."HasGram", s."BirimMaliyet", s."AktifMi",
                   s."OlusturmaTarihi", s."GuncellemeTarihi"
            FROM "Stok" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId" AND u."FirmaId" = s."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = s."SubeId"
            WHERE s."Id" = @id AND s."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<Stok?> GetirEntityAsync(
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
        return await oturum.TekVeyaVarsayilanAsync<Stok>(
            """
            SELECT "Id", "FirmaId", "SubeId", "UrunId",
                   "Miktar", "Gram", "HasGram", "BirimMaliyet", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Stok"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<Stok?> GetirSubeUrunAsync(
        int firmaId,
        int subeId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (subeId <= 0 || urunId <= 0)
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<Stok>(
            """
            SELECT "Id", "FirmaId", "SubeId", "UrunId",
                   "Miktar", "Gram", "HasGram", "BirimMaliyet", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Stok"
            WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId AND "UrunId" = @urunId
            """,
            new { firmaId, subeId, urunId },
            iptalToken);
    }

    public Task<int> OlusturAsync(Stok stok, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(stok);
        FirmaIdDogrula(stok.FirmaId);
        if (stok.OlusturanKullaniciId is null or <= 0)
        {
            throw new ArgumentException("OlusturanKullaniciId geçersiz.", nameof(stok));
        }

        return CalistirIslemAsync(
            IslemStokOlustur,
            async (kapsam, ct) =>
            {
                var id = await kapsam.SkalerAsync<int>(
                    """
                    INSERT INTO "Stok"
                    (
                        "FirmaId", "SubeId", "UrunId",
                        "Miktar", "Gram", "HasGram", "BirimMaliyet",
                        "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi"
                    )
                    VALUES
                    (
                        @FirmaId, @SubeId, @UrunId,
                        @Miktar, @Gram, @HasGram, @BirimMaliyet,
                        @AktifMi, @OlusturanKullaniciId, @OlusturmaTarihi
                    )
                    RETURNING "Id"
                    """,
                    stok,
                    ct);
                stok.Id = id;
                return id;
            },
            iptalToken: iptalToken);
    }

    public Task<bool> GuncelleAsync(Stok stok, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(stok);
        FirmaIdDogrula(stok.FirmaId);
        if (stok.Id <= 0)
        {
            throw new ArgumentException("Id geçersiz.", nameof(stok));
        }

        return CalistirIslemAsync(
            IslemStokGuncelle,
            async (kapsam, ct) =>
            {
                var etkilenen = await kapsam.YurutAsync(
                    """
                    UPDATE "Stok" SET
                        "Miktar" = @Miktar,
                        "Gram" = @Gram,
                        "HasGram" = @HasGram,
                        "BirimMaliyet" = @BirimMaliyet,
                        "AktifMi" = @AktifMi,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    stok,
                    ct);
                return etkilenen > 0;
            },
            iptalToken: iptalToken);
    }

    public async Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default)
    {
        if (subeId <= 0)
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Subeler" WHERE "Id" = @subeId AND "AktifMi" = TRUE""",
            new { subeId },
            iptalToken);
        return adet > 0;
    }

    public async Task<(IReadOnlyList<StokHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? urunId = null,
        int? subeId = null,
        string? hareketTipi = null,
        string? kaynakTipi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (yetkiliSubeIdleri is null || yetkiliSubeIdleri.Count == 0)
        {
            return (Array.Empty<StokHareketListeSatir>(), 0);
        }

        var yetkili = yetkiliSubeIdleri.Where(id => id > 0).Distinct().ToArray();
        if (yetkili.Length == 0)
        {
            return (Array.Empty<StokHareketListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();
        var kaynak = string.IsNullOrWhiteSpace(kaynakTipi) ? null : kaynakTipi.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);

        const string where =
            """
            WHERE h."FirmaId" = @firmaId
              AND h."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@urunId IS NULL OR h."UrunId" = @urunId)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
              AND (@kaynakTipi IS NULL OR h."KaynakTipi" = @kaynakTipi)
              AND (@baslangicTarihi::timestamp IS NULL OR h."HareketTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR h."HareketTarihi" < @bitisTarihi::timestamp)
            """;

        var parametre = new
        {
            firmaId,
            yetkili,
            subeId,
            urunId,
            hareketTipi = tip,
            kaynakTipi = kaynak,
            baslangicTarihi,
            bitisTarihi,
            limit = lim,
            offset = off
        };

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "StokHareket" h {where}""",
            parametre,
            iptalToken);

        var liste = await oturum.SorgulaAsync<StokHareketListeSatir>(
            $"""
            SELECT h."Id", h."UrunId", u."UrunNo", u."UrunAdi",
                   h."SubeId", sub."SubeAdi",
                   h."HareketTipi", h."Miktar", h."Gram", h."HasGram",
                   h."AyarId", ay."Ad" AS "AyarAdi",
                   h."OncekiStok", h."SonrakiStok", h."IlgiliHareketId",
                   h."HareketTarihi", h."KaynakTipi", h."KaynakId", h."Aciklama",
                   h."OlusturanKullaniciId",
                   h."BirimMaliyet", h."ToplamMaliyet", h."HasMaliyeti", h."IscilikMaliyeti",
                   h."TasMaliyeti", h."DigerMaliyet", h."KurDegeri"
            FROM "StokHareket" h
            INNER JOIN "Urun" u ON u."Id" = h."UrunId" AND u."FirmaId" = h."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = h."SubeId"
            LEFT JOIN "Ayar" ay ON ay."Id" = h."AyarId"
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            parametre,
            iptalToken);

        return (liste, toplam);
    }

    public async Task<StokHareketDetaySatir?> HareketGetirAsync(
        int firmaId,
        int hareketId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (hareketId <= 0)
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<StokHareketDetaySatir>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", sub."SubeAdi",
                   h."UrunId", u."UrunNo", u."UrunAdi",
                   h."HareketTipi", h."Miktar", h."Gram", h."HasGram",
                   h."AyarId", ay."Ad" AS "AyarAdi",
                   h."OncekiStok", h."SonrakiStok", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama", h."KaynakTipi", h."KaynakId",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi",
                   h."BirimMaliyet", h."ToplamMaliyet", h."HasMaliyeti", h."IscilikMaliyeti",
                   h."TasMaliyeti", h."DigerMaliyet", h."KurDegeri"
            FROM "StokHareket" h
            INNER JOIN "Urun" u ON u."Id" = h."UrunId" AND u."FirmaId" = h."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = h."SubeId"
            LEFT JOIN "Ayar" ay ON ay."Id" = h."AyarId"
            WHERE h."Id" = @hareketId AND h."FirmaId" = @firmaId
            """,
            new { hareketId, firmaId },
            iptalToken);
    }

    public Task<int> HareketUygulaAsync(StokHareket hareket, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(hareket);
        FirmaIdDogrula(hareket.FirmaId);

        return CalistirIslemAsync(
            IslemStokHareketUygula,
            async (kapsam, ct) => await HareketUygulaKapsamAsync(kapsam, hareket, ct),
            iptalToken: iptalToken);
    }

    public Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        StokHareket cikisHareket,
        StokHareket girisHareket,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(cikisHareket);
        ArgumentNullException.ThrowIfNull(girisHareket);
        FirmaIdDogrula(cikisHareket.FirmaId);

        return CalistirIslemAsync(
            IslemStokTransfer,
            async (kapsam, ct) =>
            {
                // Deadlock önleme: her iki şube satırını SubeId artan sırada kilitle
                var ilkSube = Math.Min(cikisHareket.SubeId, girisHareket.SubeId);
                var ikinciSube = Math.Max(cikisHareket.SubeId, girisHareket.SubeId);
                await StokKilitleAsync(kapsam, cikisHareket.FirmaId, ilkSube, cikisHareket.UrunId, ct);
                await StokKilitleAsync(kapsam, cikisHareket.FirmaId, ikinciSube, girisHareket.UrunId, ct);

                var cikisId = await HareketUygulaKapsamAsync(kapsam, cikisHareket, ct);
                var girisId = await HareketUygulaKapsamAsync(kapsam, girisHareket, ct);
                await IlgiliHareketBaglaAsync(kapsam, cikisId, girisId, cikisHareket.FirmaId, ct);
                await IlgiliHareketBaglaAsync(kapsam, girisId, cikisId, girisHareket.FirmaId, ct);
                return (cikisId, girisId);
            },
            iptalToken: iptalToken);
    }

    private static async Task StokKilitleAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int subeId,
        int urunId,
        CancellationToken ct)
    {
        await kapsam.TekVeyaVarsayilanAsync<Stok>(
            """
            SELECT "Id", "FirmaId", "SubeId", "UrunId",
                   "Miktar", "Gram", "HasGram", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Stok"
            WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId AND "UrunId" = @urunId
            FOR UPDATE
            """,
            new { firmaId, subeId, urunId },
            ct);
    }

    public async Task<bool> KaynakHareketVarMiAsync(
        int firmaId,
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (kaynakId <= 0 || string.IsNullOrWhiteSpace(kaynakTipi) || string.IsNullOrWhiteSpace(hareketTipi))
        {
            return false;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var adet = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "StokHareket"
            WHERE "FirmaId" = @firmaId
              AND "KaynakTipi" = @kaynakTipi
              AND "KaynakId" = @kaynakId
              AND "HareketTipi" = @hareketTipi
            """,
            new { firmaId, kaynakTipi, kaynakId, hareketTipi },
            iptalToken);
        return adet > 0;
    }

    public async Task<StokHareketDetaySatir?> KaynakHareketGetirAsync(
        int firmaId,
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (kaynakId <= 0 || string.IsNullOrWhiteSpace(kaynakTipi) || string.IsNullOrWhiteSpace(hareketTipi))
        {
            return null;
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<StokHareketDetaySatir>(
            """
            SELECT h."Id", h."FirmaId", h."SubeId", sub."SubeAdi",
                   h."UrunId", u."UrunNo", u."UrunAdi",
                   h."HareketTipi", h."Miktar", h."Gram", h."HasGram",
                   h."AyarId", ay."Ad" AS "AyarAdi",
                   h."OncekiStok", h."SonrakiStok", h."IlgiliHareketId",
                   h."HareketTarihi", h."Aciklama", h."KaynakTipi", h."KaynakId",
                   h."OlusturanKullaniciId", h."OlusturmaTarihi",
                   h."BirimMaliyet", h."ToplamMaliyet", h."HasMaliyeti", h."IscilikMaliyeti",
                   h."TasMaliyeti", h."DigerMaliyet", h."KurDegeri"
            FROM "StokHareket" h
            INNER JOIN "Urun" u ON u."Id" = h."UrunId" AND u."FirmaId" = h."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = h."SubeId"
            LEFT JOIN "Ayar" ay ON ay."Id" = h."AyarId"
            WHERE h."FirmaId" = @firmaId
              AND h."KaynakTipi" = @kaynakTipi
              AND h."KaynakId" = @kaynakId
              AND h."HareketTipi" = @hareketTipi
            ORDER BY h."Id"
            LIMIT 1
            """,
            new { firmaId, kaynakTipi, kaynakId, hareketTipi },
            iptalToken);
    }

    public async Task<bool> KritikEsikGuncelleAsync(
        int firmaId,
        int urunId,
        decimal? kritikStokMiktari,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var etkilenen = await oturum.YurutAsync(
            """
            UPDATE "Urun" SET "KritikStokMiktari" = @kritikStokMiktari
            WHERE "Id" = @urunId AND "FirmaId" = @firmaId
            """,
            new { firmaId, urunId, kritikStokMiktari },
            iptalToken);
        return etkilenen > 0;
    }

    public async Task<IReadOnlyList<StokListeSatir>> UrunSubeBakiyeleriAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int urunId,
        CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (urunId <= 0 || yetkiliSubeIdleri is null || yetkiliSubeIdleri.Count == 0)
        {
            return Array.Empty<StokListeSatir>();
        }

        var yetkili = yetkiliSubeIdleri.Where(id => id > 0).Distinct().ToArray();
        if (yetkili.Length == 0)
        {
            return Array.Empty<StokListeSatir>();
        }

        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<StokListeSatir>(
            """
            SELECT s."Id", s."UrunId", u."UrunNo", u."UrunAdi",
                   s."SubeId", sub."SubeAdi",
                   s."Miktar", s."Gram", s."HasGram", s."BirimMaliyet", u."KritikStokMiktari"
            FROM "Stok" s
            INNER JOIN "Urun" u ON u."Id" = s."UrunId" AND u."FirmaId" = s."FirmaId"
            LEFT JOIN "Subeler" sub ON sub."Id" = s."SubeId"
            WHERE s."FirmaId" = @firmaId
              AND s."UrunId" = @urunId
              AND s."SubeId" = ANY(@yetkili)
            ORDER BY sub."SubeAdi", s."Id"
            """,
            new { firmaId, urunId, yetkili },
            iptalToken);
        return liste.ToList();
    }

    private static async Task IlgiliHareketBaglaAsync(
        IFirmaDbIslemKapsami kapsam,
        int hareketId,
        int ilgiliHareketId,
        int firmaId,
        CancellationToken ct)
    {
        await kapsam.YurutAsync(
            """
            UPDATE "StokHareket"
            SET "IlgiliHareketId" = @ilgiliHareketId
            WHERE "Id" = @hareketId AND "FirmaId" = @firmaId
            """,
            new { hareketId, ilgiliHareketId, firmaId },
            ct);
    }

    private static async Task<int> HareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam,
        StokHareket hareket,
        CancellationToken ct)
    {
        var stok = await kapsam.TekVeyaVarsayilanAsync<Stok>(
            """
            SELECT "Id", "FirmaId", "SubeId", "UrunId",
                   "Miktar", "Gram", "HasGram", "BirimMaliyet", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Stok"
            WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId AND "UrunId" = @urunId
            FOR UPDATE
            """,
            new
            {
                firmaId = hareket.FirmaId,
                subeId = hareket.SubeId,
                urunId = hareket.UrunId
            },
            ct);

        decimal onceki;
        decimal? uygulananBirimMaliyet;
        if (stok is null)
        {
            if (StokHareketTipleri.BakiyeAzaltirMi(hareket.HareketTipi))
            {
                throw new InvalidOperationException(
                    "Şubede stok kaydı yok; çıkış yapılamaz.");
            }

            onceki = 0;
            stok = Stok.Olustur(
                hareket.FirmaId,
                hareket.SubeId,
                hareket.UrunId,
                hareket.OlusturanKullaniciId,
                miktar: 0,
                gram: null,
                hasGram: null,
                urunAktifMi: true);

            uygulananBirimMaliyet = stok.MaliyetliHareketUygula(
                hareket.HareketTipi,
                hareket.Miktar,
                hareket.Gram,
                hareket.HasGram,
                hareket.BirimMaliyet,
                hareket.OlusturanKullaniciId);

            var yeniId = await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "Stok"
                (
                    "FirmaId", "SubeId", "UrunId",
                    "Miktar", "Gram", "HasGram", "BirimMaliyet",
                    "AktifMi", "OlusturanKullaniciId", "OlusturmaTarihi",
                    "GuncelleyenKullaniciId", "GuncellemeTarihi"
                )
                VALUES
                (
                    @FirmaId, @SubeId, @UrunId,
                    @Miktar, @Gram, @HasGram, @BirimMaliyet,
                    @AktifMi, @OlusturanKullaniciId, @OlusturmaTarihi,
                    @GuncelleyenKullaniciId, @GuncellemeTarihi
                )
                RETURNING "Id"
                """,
                stok,
                ct);
            stok.Id = yeniId;
        }
        else
        {
            onceki = stok.Miktar;
            uygulananBirimMaliyet = stok.MaliyetliHareketUygula(
                hareket.HareketTipi,
                hareket.Miktar,
                hareket.Gram,
                hareket.HasGram,
                hareket.BirimMaliyet,
                hareket.OlusturanKullaniciId);

            await kapsam.YurutAsync(
                """
                UPDATE "Stok" SET
                    "Miktar" = @Miktar,
                    "Gram" = @Gram,
                    "HasGram" = @HasGram,
                    "BirimMaliyet" = @BirimMaliyet,
                    "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                    "GuncellemeTarihi" = @GuncellemeTarihi
                WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                """,
                stok,
                ct);
        }

        hareket.BakiyeAnliklariniAta(onceki, stok.Miktar);
        hareket.MaliyetSonucunuAta(uygulananBirimMaliyet);

        var hareketId = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "StokHareket"
            (
                "FirmaId", "SubeId", "UrunId", "HareketTipi",
                "Miktar", "Gram", "HasGram", "AyarId",
                "OncekiStok", "SonrakiStok", "IlgiliHareketId",
                "HareketTarihi", "Aciklama", "KaynakTipi", "KaynakId",
                "OlusturanKullaniciId", "OlusturmaTarihi",
                "BirimMaliyet", "ToplamMaliyet", "HasMaliyeti", "IscilikMaliyeti",
                "TasMaliyeti", "DigerMaliyet", "KurDegeri"
            )
            VALUES
            (
                @FirmaId, @SubeId, @UrunId, @HareketTipi,
                @Miktar, @Gram, @HasGram, @AyarId,
                @OncekiStok, @SonrakiStok, @IlgiliHareketId,
                @HareketTarihi, @Aciklama, @KaynakTipi, @KaynakId,
                @OlusturanKullaniciId, @OlusturmaTarihi,
                @BirimMaliyet, @ToplamMaliyet, @HasMaliyeti, @IscilikMaliyeti,
                @TasMaliyeti, @DigerMaliyet, @KurDegeri
            )
            RETURNING "Id"
            """,
            hareket,
            ct);

        hareket.Id = hareketId;
        return hareketId;
    }

}
