using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

/// <summary>Firma DB read-only rapor sorguları. Şube filtresi yetkili id listesi ile zorunlu.</summary>
public sealed class RaporRepository : FirmaDbRepositoryTemeli, IRaporRepository
{
    private static readonly string[] KasaGirisTipleri =
    [
        KasaHareketTipleri.Tahsilat,
        KasaHareketTipleri.KasaGirisi,
        KasaHareketTipleri.TransferGirisi,
        KasaHareketTipleri.IadeOdeme,
        KasaHareketTipleri.AcilisBakiyesi,
        KasaHareketTipleri.Duzeltme
    ];

    public RaporRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<RaporOzetDto> OzetGetirAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bugunBas,
        DateTime bugunBit,
        DateTime seriBas,
        CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0)
        {
            return new RaporOzetDto();
        }

        await using var oturum = await OturumAcAsync(ct);
        var p = new { firmaId, yetkili, bugunBas, bugunBit, seriBas };

        var satis = await oturum.TekVeyaVarsayilanAsync<BelgeGunOzet>(
            """
            SELECT COUNT(*)::int AS "Adet", COALESCE(SUM(s."GenelToplam"), 0) AS "Tutar"
            FROM "Satis" s
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili)
              AND s."Durum" = 'Tamamlandi'
              AND s."SatisTarihi" >= @bugunBas AND s."SatisTarihi" <= @bugunBit
            """, p, ct) ?? new BelgeGunOzet();

        var alis = await oturum.TekVeyaVarsayilanAsync<BelgeGunOzet>(
            """
            SELECT COUNT(*)::int AS "Adet", COALESCE(SUM(a."GenelToplam"), 0) AS "Tutar"
            FROM "Alis" a
            WHERE a."FirmaId" = @firmaId AND a."SubeId" = ANY(@yetkili)
              AND a."Durum" = 'Tamamlandi'
              AND a."AlisTarihi" >= @bugunBas AND a."AlisTarihi" <= @bugunBit
            """, p, ct) ?? new BelgeGunOzet();

        var tahsilat = await oturum.SkalerAsync<decimal>(
            """
            SELECT COALESCE(SUM(h."Tutar"), 0) FROM "KasaHareket" h
            WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTipi" = 'Tahsilat'
              AND h."HareketTarihi" >= @bugunBas AND h."HareketTarihi" <= @bugunBit
            """, p, ct);

        var odeme = await oturum.SkalerAsync<decimal>(
            """
            SELECT COALESCE(SUM(h."Tutar"), 0) FROM "KasaHareket" h
            WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTipi" = 'Odeme'
              AND h."HareketTarihi" >= @bugunBas AND h."HareketTarihi" <= @bugunBit
            """, p, ct);

        var kasaBakiye = await oturum.SkalerAsync<decimal>(
            """
            SELECT COALESCE(SUM(k."Bakiye"), 0) FROM "Kasa" k
            WHERE k."FirmaId" = @firmaId AND k."SubeId" = ANY(@yetkili) AND k."AktifMi" = TRUE
            """, p, ct);

        var cariSayisi = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Cari" WHERE "FirmaId" = @firmaId AND "AktifMi" = TRUE""",
            p, ct);

        var urunSayisi = await oturum.SkalerAsync<int>(
            """SELECT COUNT(*)::int FROM "Urun" WHERE "FirmaId" = @firmaId AND "AktifMi" = TRUE""",
            p, ct);

        var sifirStok = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(DISTINCT s."UrunId")::int FROM "Stok" s
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili)
              AND s."AktifMi" = TRUE AND s."Miktar" <= 0
            """, p, ct);

        var acikTamir = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM "Tamir" t
            WHERE t."FirmaId" = @firmaId AND t."SubeId" = ANY(@yetkili) AND t."AktifMi" = TRUE
              AND t."Durum" NOT IN ('TeslimEdildi', 'Iptal')
            """, p, ct);

        var satisSeri = (await oturum.SorgulaAsync<RaporGunlukSeriDto>(
            """
            SELECT date_trunc('day', s."SatisTarihi")::timestamp AS "Tarih",
                   COALESCE(SUM(s."GenelToplam"), 0) AS "Tutar",
                   COUNT(*)::int AS "Adet"
            FROM "Satis" s
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili)
              AND s."Durum" = 'Tamamlandi'
              AND s."SatisTarihi" >= @seriBas
            GROUP BY 1 ORDER BY 1
            """, p, ct)).ToList();

        var alisSeri = (await oturum.SorgulaAsync<RaporGunlukSeriDto>(
            """
            SELECT date_trunc('day', a."AlisTarihi")::timestamp AS "Tarih",
                   COALESCE(SUM(a."GenelToplam"), 0) AS "Tutar",
                   COUNT(*)::int AS "Adet"
            FROM "Alis" a
            WHERE a."FirmaId" = @firmaId AND a."SubeId" = ANY(@yetkili)
              AND a."Durum" = 'Tamamlandi'
              AND a."AlisTarihi" >= @seriBas
            GROUP BY 1 ORDER BY 1
            """, p, ct)).ToList();

        return new RaporOzetDto
        {
            BugunSatisToplam = satis.Tutar,
            BugunSatisAdet = satis.Adet,
            BugunAlisToplam = alis.Tutar,
            BugunAlisAdet = alis.Adet,
            BugunTahsilat = tahsilat,
            BugunOdeme = odeme,
            KasaToplamBakiye = kasaBakiye,
            CariSayisi = cariSayisi,
            UrunSayisi = urunSayisi,
            SifirStokluUrunSayisi = sifirStok,
            AcikTamirSayisi = acikTamir,
            Son7GunSatis = satisSeri,
            Son7GunAlis = alisSeri
        };
    }

    public Task<(RaporBelgeOzetDto Ozet, IReadOnlyList<RaporBelgeSatirDto> Liste, int Toplam, IReadOnlyList<RaporGunlukSeriDto> Seri)>
        SatisRaporuAsync(
            int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
            int? subeId, int? cariId, int? kullaniciId, string? durum, string? paraBirimi,
            int limit, int offset, CancellationToken ct = default) =>
        BelgeRaporuAsync(
            "Satis", "SatisNo", "SatisTarihi", firmaId, yetkiliSubeIdleri, bas, bit,
            subeId, cariId, kullaniciId, durum, paraBirimi, limit, offset, ct);

    public Task<(RaporBelgeOzetDto Ozet, IReadOnlyList<RaporBelgeSatirDto> Liste, int Toplam, IReadOnlyList<RaporGunlukSeriDto> Seri)>
        AlisRaporuAsync(
            int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
            int? subeId, int? cariId, int? kullaniciId, string? durum, string? paraBirimi,
            int limit, int offset, CancellationToken ct = default) =>
        BelgeRaporuAsync(
            "Alis", "AlisNo", "AlisTarihi", firmaId, yetkiliSubeIdleri, bas, bit,
            subeId, cariId, kullaniciId, durum, paraBirimi, limit, offset, ct);

    private async Task<(RaporBelgeOzetDto Ozet, IReadOnlyList<RaporBelgeSatirDto> Liste, int Toplam, IReadOnlyList<RaporGunlukSeriDto> Seri)>
        BelgeRaporuAsync(
            string tablo, string noKolon, string tarihKolon,
            int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
            int? subeId, int? cariId, int? kullaniciId, string? durum, string? paraBirimi,
            int limit, int offset, CancellationToken ct)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0)
        {
            return (new RaporBelgeOzetDto(), Array.Empty<RaporBelgeSatirDto>(), 0, Array.Empty<RaporGunlukSeriDto>());
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var pb = string.IsNullOrWhiteSpace(paraBirimi) ? null : paraBirimi.Trim().ToUpperInvariant();
        var dur = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim();

        await using var oturum = await OturumAcAsync(ct);
        var where = $"""
            WHERE b."FirmaId" = @firmaId
              AND b."SubeId" = ANY(@yetkili)
              AND b."{tarihKolon}" >= @bas AND b."{tarihKolon}" <= @bit
              AND (@subeId IS NULL OR b."SubeId" = @subeId)
              AND (@cariId IS NULL OR b."CariId" = @cariId)
              AND (@kullaniciId IS NULL OR b."OlusturanKullaniciId" = @kullaniciId)
              AND (@durum IS NULL OR b."Durum" = @durum)
              AND (@paraBirimi IS NULL OR b."ParaBirimi" = @paraBirimi)
            """;
        var p = new
        {
            firmaId, yetkili, bas, bit, subeId, cariId, kullaniciId, durum = dur, paraBirimi = pb,
            limit = lim, offset = off
        };

        var ozet = await oturum.TekVeyaVarsayilanAsync<RaporBelgeOzetDto>(
            $"""
            SELECT COUNT(*)::int AS "BelgeSayisi",
                   COALESCE(SUM(b."GenelToplam" + b."IndirimTutari"), 0) AS "ToplamTutar",
                   COALESCE(SUM(b."IndirimTutari"), 0) AS "IndirimToplami",
                   COALESCE(SUM(b."GenelToplam"), 0) AS "NetToplam",
                   CASE WHEN COUNT(*) = 0 THEN 0
                        ELSE ROUND(COALESCE(SUM(b."GenelToplam"), 0) / COUNT(*), 2) END AS "OrtalamaTutar"
            FROM "{tablo}" b
            {where}
            """, p, ct) ?? new RaporBelgeOzetDto();

        var toplam = ozet.BelgeSayisi;

        var liste = (await oturum.SorgulaAsync<RaporBelgeSatirDto>(
            $"""
            SELECT b."Id", b."{noKolon}" AS "BelgeNo", b."{tarihKolon}" AS "Tarih",
                   b."SubeId", sb."SubeAdi",
                   b."CariId",
                   CASE WHEN c."CariTipi" = 'Firma' THEN NULLIF(c."FirmaAdi", '') ELSE NULLIF(c."AdSoyad", '') END AS "CariAdi",
                   b."OlusturanKullaniciId" AS "KullaniciId",
                   u."AdSoyad" AS "KullaniciAdi",
                   b."GenelToplam", b."IndirimTutari", b."ParaBirimi", b."Durum"
            FROM "{tablo}" b
            LEFT JOIN "Subeler" sb ON sb."Id" = b."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = b."CariId"
            LEFT JOIN "Kullanici" u ON u."Id" = b."OlusturanKullaniciId"
            {where}
            ORDER BY b."{tarihKolon}" DESC, b."Id" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();

        var seri = (await oturum.SorgulaAsync<RaporGunlukSeriDto>(
            $"""
            SELECT date_trunc('day', b."{tarihKolon}")::timestamp AS "Tarih",
                   COALESCE(SUM(b."GenelToplam"), 0) AS "Tutar",
                   COUNT(*)::int AS "Adet"
            FROM "{tablo}" b
            {where}
            GROUP BY 1 ORDER BY 1
            """, p, ct)).ToList();

        return (ozet, liste, toplam, seri);
    }

    public async Task<(RaporKasaOzetDto Ozet, IReadOnlyList<RaporKasaHareketSatirDto> Liste, int Toplam,
            IReadOnlyList<RaporGunlukSeriDto> GirisSeri, IReadOnlyList<RaporGunlukSeriDto> CikisSeri)>
        KasaRaporuAsync(
            int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
            int? subeId, int? kasaId, string? hareketTipi, int? cariId, string? paraBirimi,
            int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0)
        {
            return (new RaporKasaOzetDto(), Array.Empty<RaporKasaHareketSatirDto>(), 0,
                Array.Empty<RaporGunlukSeriDto>(), Array.Empty<RaporGunlukSeriDto>());
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();
        var pb = string.IsNullOrWhiteSpace(paraBirimi) ? null : paraBirimi.Trim().ToUpperInvariant();
        var girisTipleri = KasaGirisTipleri;

        await using var oturum = await OturumAcAsync(ct);
        const string where = """
            WHERE h."FirmaId" = @firmaId
              AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTarihi" >= @bas AND h."HareketTarihi" <= @bit
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@kasaId IS NULL OR h."KasaId" = @kasaId)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
              AND (@cariId IS NULL OR h."CariId" = @cariId)
              AND (@paraBirimi IS NULL OR h."ParaBirimi" = @paraBirimi)
            """;
        var p = new
        {
            firmaId, yetkili, bas, bit, subeId, kasaId, hareketTipi = tip, cariId, paraBirimi = pb,
            girisTipleri, limit = lim, offset = off
        };

        var giris = await oturum.SkalerAsync<decimal>(
            $"""
            SELECT COALESCE(SUM(h."Tutar"), 0) FROM "KasaHareket" h
            {where} AND h."HareketTipi" = ANY(@girisTipleri)
            """, p, ct);
        var cikis = await oturum.SkalerAsync<decimal>(
            $"""
            SELECT COALESCE(SUM(h."Tutar"), 0) FROM "KasaHareket" h
            {where} AND NOT (h."HareketTipi" = ANY(@girisTipleri))
            """, p, ct);

        var acilis = await oturum.SkalerAsync<decimal?>(
            $"""
            SELECT h."OncekiBakiye" FROM "KasaHareket" h
            {where}
            ORDER BY h."HareketTarihi", h."Id"
            LIMIT 1
            """, p, ct) ?? 0m;

        var kapanis = await oturum.SkalerAsync<decimal?>(
            $"""
            SELECT h."SonrakiBakiye" FROM "KasaHareket" h
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT 1
            """, p, ct) ?? (acilis + giris - cikis);

        var toplam = await oturum.SkalerAsync<int>(
            $"""SELECT COUNT(*)::int FROM "KasaHareket" h {where}""", p, ct);

        var liste = (await oturum.SorgulaAsync<RaporKasaHareketSatirDto>(
            $"""
            SELECT h."Id", h."HareketTarihi", h."KasaId", k."KasaAdi", h."HareketTipi",
                   h."CariId",
                   CASE WHEN c."CariTipi" = 'Firma' THEN NULLIF(c."FirmaAdi", '') ELSE NULLIF(c."AdSoyad", '') END AS "CariAdi",
                   h."Tutar", h."OncekiBakiye", h."SonrakiBakiye",
                   h."KaynakTipi", h."KaynakId", u."AdSoyad" AS "KullaniciAdi", h."ParaBirimi"
            FROM "KasaHareket" h
            LEFT JOIN "Kasa" k ON k."Id" = h."KasaId"
            LEFT JOIN "Cari" c ON c."Id" = h."CariId"
            LEFT JOIN "Kullanici" u ON u."Id" = h."OlusturanKullaniciId"
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();

        var girisSeri = (await oturum.SorgulaAsync<RaporGunlukSeriDto>(
            $"""
            SELECT date_trunc('day', h."HareketTarihi")::timestamp AS "Tarih",
                   COALESCE(SUM(h."Tutar"), 0) AS "Tutar", COUNT(*)::int AS "Adet"
            FROM "KasaHareket" h
            {where} AND h."HareketTipi" = ANY(@girisTipleri)
            GROUP BY 1 ORDER BY 1
            """, p, ct)).ToList();

        var cikisSeri = (await oturum.SorgulaAsync<RaporGunlukSeriDto>(
            $"""
            SELECT date_trunc('day', h."HareketTarihi")::timestamp AS "Tarih",
                   COALESCE(SUM(h."Tutar"), 0) AS "Tutar", COUNT(*)::int AS "Adet"
            FROM "KasaHareket" h
            {where} AND NOT (h."HareketTipi" = ANY(@girisTipleri))
            GROUP BY 1 ORDER BY 1
            """, p, ct)).ToList();

        var ozet = new RaporKasaOzetDto
        {
            AcilisBakiyesi = acilis,
            ToplamGiris = giris,
            ToplamCikis = cikis,
            NetHareket = giris - cikis,
            KapanisBakiyesi = kapanis
        };
        return (ozet, liste, toplam, girisSeri, cikisSeri);
    }

    public async Task<(IReadOnlyList<RaporStokDurumSatirDto> Liste, int Toplam)> StokDurumAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, int? subeId, int? urunId,
        int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0) return (Array.Empty<RaporStokDurumSatirDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        await using var oturum = await OturumAcAsync(ct);
        const string where = """
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili) AND s."AktifMi" = TRUE
              AND (@subeId IS NULL OR s."SubeId" = @subeId)
              AND (@urunId IS NULL OR s."UrunId" = @urunId)
            """;
        var p = new { firmaId, yetkili, subeId, urunId, limit = lim, offset = off };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"Stok\" s {where}", p, ct);
        var liste = (await oturum.SorgulaAsync<RaporStokDurumSatirDto>(
            $"""
            SELECT s."UrunId", u."UrunNo", u."UrunAdi", s."SubeId", sb."SubeAdi",
                   s."Miktar", s."Gram", s."HasGram", a."Ad" AS "AyarAd"
            FROM "Stok" s
            LEFT JOIN "Urun" u ON u."Id" = s."UrunId"
            LEFT JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            LEFT JOIN "Ayar" a ON a."Id" = u."AyarId"
            {where}
            ORDER BY sb."SubeAdi", u."UrunAdi"
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();
        return (liste, toplam);
    }

    public async Task<(IReadOnlyList<RaporStokHareketSatirDto> Liste, int Toplam)> StokHareketAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
        int? subeId, int? urunId, string? hareketTipi, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0) return (Array.Empty<RaporStokHareketSatirDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var tip = string.IsNullOrWhiteSpace(hareketTipi) ? null : hareketTipi.Trim();
        await using var oturum = await OturumAcAsync(ct);
        const string where = """
            WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTarihi" >= @bas AND h."HareketTarihi" <= @bit
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@urunId IS NULL OR h."UrunId" = @urunId)
              AND (@hareketTipi IS NULL OR h."HareketTipi" = @hareketTipi)
            """;
        var p = new { firmaId, yetkili, bas, bit, subeId, urunId, hareketTipi = tip, limit = lim, offset = off };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"StokHareket\" h {where}", p, ct);
        var ham = (await oturum.SorgulaAsync<StokHareketHam>(
            $"""
            SELECT h."Id", h."HareketTarihi", h."UrunId", u."UrunNo", u."UrunAdi",
                   h."SubeId", sb."SubeAdi", h."HareketTipi", h."Miktar", h."Gram",
                   h."KaynakTipi", h."KaynakId"
            FROM "StokHareket" h
            LEFT JOIN "Urun" u ON u."Id" = h."UrunId"
            LEFT JOIN "Subeler" sb ON sb."Id" = h."SubeId"
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();

        var liste = ham.Select(h => new RaporStokHareketSatirDto
        {
            Id = h.Id,
            HareketTarihi = h.HareketTarihi,
            UrunId = h.UrunId,
            UrunNo = h.UrunNo,
            UrunAdi = h.UrunAdi,
            SubeId = h.SubeId,
            SubeAdi = h.SubeAdi,
            HareketTipi = h.HareketTipi,
            GirisMi = StokHareketTipleri.BakiyeArtirirMi(h.HareketTipi),
            Miktar = h.Miktar,
            Gram = h.Gram,
            KaynakTipi = h.KaynakTipi,
            KaynakId = h.KaynakId
        }).ToList();
        return (liste, toplam);
    }

    public async Task<(IReadOnlyList<RaporCariOzetSatirDto> Liste, int Toplam)> CariOzetAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
        int? subeId, int? cariId, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0) return (Array.Empty<RaporCariOzetSatirDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        await using var oturum = await OturumAcAsync(ct);
        var p = new { firmaId, yetkili, bas, bit, subeId, cariId, limit = lim, offset = off };

        var toplam = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM (
              SELECT h."CariId"
              FROM "CariHareket" h
              WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
                AND h."HareketTarihi" >= @bas AND h."HareketTarihi" <= @bit
                AND (@subeId IS NULL OR h."SubeId" = @subeId)
                AND (@cariId IS NULL OR h."CariId" = @cariId)
              GROUP BY h."CariId"
            ) x
            """, p, ct);

        var liste = (await oturum.SorgulaAsync<RaporCariOzetSatirDto>(
            """
            SELECT h."CariId", c."CariNo",
                   CASE WHEN c."CariTipi" = 'Firma' THEN NULLIF(c."FirmaAdi", '') ELSE NULLIF(c."AdSoyad", '') END AS "CariAdi",
                   COALESCE(SUM(h."Borc"), 0) AS "Borc",
                   COALESCE(SUM(h."Alacak"), 0) AS "Alacak",
                   COALESCE(SUM(h."Borc" - h."Alacak"), 0) AS "Bakiye",
                   COALESCE(SUM(CASE WHEN h."HareketTipi" IN ('Tahsilat', 'IadeTahsilat') THEN h."Alacak" ELSE 0 END), 0) AS "Tahsilat",
                   COALESCE(SUM(CASE WHEN h."HareketTipi" IN ('Odeme', 'IadeOdeme') THEN h."Borc" ELSE 0 END), 0) AS "Odeme"
            FROM "CariHareket" h
            INNER JOIN "Cari" c ON c."Id" = h."CariId"
            WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTarihi" >= @bas AND h."HareketTarihi" <= @bit
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@cariId IS NULL OR h."CariId" = @cariId)
            GROUP BY h."CariId", c."CariNo", c."CariTipi", c."FirmaAdi", c."AdSoyad"
            ORDER BY "Bakiye" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();
        return (liste, toplam);
    }

    public async Task<(IReadOnlyList<RaporCariHareketSatirDto> Liste, int Toplam)> CariHareketAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
        int? subeId, int? cariId, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0) return (Array.Empty<RaporCariHareketSatirDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        await using var oturum = await OturumAcAsync(ct);
        const string where = """
            WHERE h."FirmaId" = @firmaId AND h."SubeId" = ANY(@yetkili)
              AND h."HareketTarihi" >= @bas AND h."HareketTarihi" <= @bit
              AND (@subeId IS NULL OR h."SubeId" = @subeId)
              AND (@cariId IS NULL OR h."CariId" = @cariId)
            """;
        var p = new { firmaId, yetkili, bas, bit, subeId, cariId, limit = lim, offset = off };
        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"CariHareket\" h {where}", p, ct);
        var liste = (await oturum.SorgulaAsync<RaporCariHareketSatirDto>(
            $"""
            SELECT h."Id", h."CariId",
                   CASE WHEN c."CariTipi" = 'Firma' THEN NULLIF(c."FirmaAdi", '') ELSE NULLIF(c."AdSoyad", '') END AS "CariAdi",
                   h."HareketTarihi", h."HareketTipi", h."Borc", h."Alacak",
                   SUM(h."Borc" - h."Alacak") OVER (
                     PARTITION BY h."CariId" ORDER BY h."HareketTarihi", h."Id"
                     ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
                   ) AS "Bakiye",
                   h."SubeId", sb."SubeAdi"
            FROM "CariHareket" h
            LEFT JOIN "Cari" c ON c."Id" = h."CariId"
            LEFT JOIN "Subeler" sb ON sb."Id" = h."SubeId"
            {where}
            ORDER BY h."HareketTarihi" DESC, h."Id" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();
        return (liste, toplam);
    }

    public async Task<(IReadOnlyList<RaporUrunSatirDto> Liste, int Toplam)> UrunSatisAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
        int? subeId, int? urunId, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0) return (Array.Empty<RaporUrunSatirDto>(), 0);
        var (lim, off) = LimitOffsetNormalize(limit, offset);
        await using var oturum = await OturumAcAsync(ct);
        var p = new { firmaId, yetkili, bas, bit, subeId, urunId, limit = lim, offset = off };

        var toplam = await oturum.SkalerAsync<int>(
            """
            SELECT COUNT(*)::int FROM (
              SELECT k."UrunId"
              FROM "SatisKalem" k
              INNER JOIN "Satis" s ON s."Id" = k."SatisId"
              WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili)
                AND s."Durum" = 'Tamamlandi'
                AND s."SatisTarihi" >= @bas AND s."SatisTarihi" <= @bit
                AND (@subeId IS NULL OR s."SubeId" = @subeId)
                AND (@urunId IS NULL OR k."UrunId" = @urunId)
              GROUP BY k."UrunId"
            ) x
            """, p, ct);

        var liste = (await oturum.SorgulaAsync<RaporUrunSatirDto>(
            """
            SELECT k."UrunId", u."UrunNo", u."UrunAdi",
                   COALESCE(SUM(k."Miktar"), 0) AS "SatisMiktari",
                   COALESCE(SUM(k."SatirToplami"), 0) AS "SatisToplami",
                   COUNT(DISTINCT s."Id")::int AS "SatisSayisi"
            FROM "SatisKalem" k
            INNER JOIN "Satis" s ON s."Id" = k."SatisId"
            LEFT JOIN "Urun" u ON u."Id" = k."UrunId"
            WHERE s."FirmaId" = @firmaId AND s."SubeId" = ANY(@yetkili)
              AND s."Durum" = 'Tamamlandi'
              AND s."SatisTarihi" >= @bas AND s."SatisTarihi" <= @bit
              AND (@subeId IS NULL OR s."SubeId" = @subeId)
              AND (@urunId IS NULL OR k."UrunId" = @urunId)
            GROUP BY k."UrunId", u."UrunNo", u."UrunAdi"
            ORDER BY "SatisToplami" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();
        return (liste, toplam);
    }

    public async Task<(RaporTamirOzetDto Ozet, IReadOnlyList<RaporTamirSatirDto> Liste, int Toplam)> TamirRaporuAsync(
        int firmaId, IReadOnlyList<int> yetkiliSubeIdleri, DateTime bas, DateTime bit,
        int? subeId, int? cariId, string? durum, int limit, int offset, CancellationToken ct = default)
    {
        FirmaIdDogrula(firmaId);
        var yetkili = YetkiliNormalize(yetkiliSubeIdleri);
        if (yetkili.Length == 0)
        {
            return (new RaporTamirOzetDto(), Array.Empty<RaporTamirSatirDto>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var dur = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim();
        await using var oturum = await OturumAcAsync(ct);
        const string where = """
            WHERE t."FirmaId" = @firmaId AND t."SubeId" = ANY(@yetkili) AND t."AktifMi" = TRUE
              AND t."KabulTarihi" >= @bas AND t."KabulTarihi" <= @bit
              AND (@subeId IS NULL OR t."SubeId" = @subeId)
              AND (@cariId IS NULL OR t."CariId" = @cariId)
              AND (@durum IS NULL OR t."Durum" = @durum)
            """;
        var p = new { firmaId, yetkili, bas, bit, subeId, cariId, durum = dur, limit = lim, offset = off };

        var ozet = await oturum.TekVeyaVarsayilanAsync<RaporTamirOzetDto>(
            $"""
            SELECT
              COUNT(*) FILTER (WHERE t."Durum" NOT IN ('TeslimEdildi','Iptal'))::int AS "AcikSayisi",
              COUNT(*) FILTER (WHERE t."Durum" IN ('Tamamlandi','TeslimeHazir'))::int AS "TamamlananSayisi",
              COUNT(*) FILTER (WHERE t."Durum" = 'TeslimEdildi')::int AS "TeslimEdilenSayisi",
              COUNT(*) FILTER (WHERE t."Durum" = 'Iptal')::int AS "IptalSayisi",
              COUNT(*)::int AS "ToplamSayisi"
            FROM "Tamir" t
            {where}
            """, p, ct) ?? new RaporTamirOzetDto();

        var toplam = await oturum.SkalerAsync<int>($"SELECT COUNT(*)::int FROM \"Tamir\" t {where}", p, ct);
        var liste = (await oturum.SorgulaAsync<RaporTamirSatirDto>(
            $"""
            SELECT t."Id", t."TamirNo", t."KabulTarihi", t."SubeId", sb."SubeAdi",
                   t."CariId",
                   CASE WHEN c."CariTipi" = 'Firma' THEN NULLIF(c."FirmaAdi", '') ELSE NULLIF(c."AdSoyad", '') END AS "CariAdi",
                   t."Durum", t."MusteriFiyati"
            FROM "Tamir" t
            LEFT JOIN "Subeler" sb ON sb."Id" = t."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = t."CariId"
            {where}
            ORDER BY t."KabulTarihi" DESC, t."Id" DESC
            LIMIT @limit OFFSET @offset
            """, p, ct)).ToList();
        return (ozet, liste, toplam);
    }

    private static void FirmaIdDogrula(int firmaId)
    {
        if (firmaId <= 0) throw new ArgumentOutOfRangeException(nameof(firmaId));
    }

    private static int[] YetkiliNormalize(IReadOnlyList<int> yetkili) =>
        yetkili?.Where(id => id > 0).Distinct().ToArray() ?? [];

    private static (int Limit, int Offset) LimitOffsetNormalize(int limit, int offset)
    {
        var lim = limit <= 0 ? 50 : Math.Min(limit, 200);
        var off = offset < 0 ? 0 : offset;
        return (lim, off);
    }

    private sealed class BelgeGunOzet
    {
        public int Adet { get; set; }
        public decimal Tutar { get; set; }
    }

    private sealed class StokHareketHam
    {
        public int Id { get; set; }
        public DateTime HareketTarihi { get; set; }
        public int UrunId { get; set; }
        public string? UrunNo { get; set; }
        public string? UrunAdi { get; set; }
        public int SubeId { get; set; }
        public string? SubeAdi { get; set; }
        public string HareketTipi { get; set; } = string.Empty;
        public decimal Miktar { get; set; }
        public decimal? Gram { get; set; }
        public string? KaynakTipi { get; set; }
        public int? KaynakId { get; set; }
    }
}
