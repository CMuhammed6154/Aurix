using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class SatisRepository : FirmaDbRepositoryTemeli, ISatisRepository
{
    private const string IslemSatisOlustur = FirmaDbKritikIslemler.Satis;
    private const string IslemSatisGuncelle = "SatisGuncelle";
    private const string IslemSatisTamamla = "SatisTamamla";
    private const string IslemSatisIptal = "SatisIptal";

    public SatisRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<SatisListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? satisNo = null,
        int? cariId = null,
        int? subeId = null,
        string? durum = null,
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
            return (Array.Empty<SatisListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var no = string.IsNullOrWhiteSpace(satisNo) ? null : satisNo.Trim();
        var dr = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);
        const string where =
            """
            WHERE s."FirmaId" = @firmaId
              AND s."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR s."SubeId" = @subeId)
              AND (@cariId IS NULL OR s."CariId" = @cariId)
              AND (@durum IS NULL OR s."Durum" = @durum)
              AND (@satisNo IS NULL OR s."SatisNo" ILIKE @satisNo)
              AND (@arama IS NULL OR s."SatisNo" ILIKE @arama OR COALESCE(c."Unvan", '') ILIKE @arama)
              AND (@baslangicTarihi::timestamp IS NULL OR s."SatisTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR s."SatisTarihi" < @bitisTarihi::timestamp)
            """;
        var p = new
        {
            firmaId, yetkili, subeId, cariId, durum = dr,
            satisNo = no is null ? null : $"%{no}%",
            arama = aramaMetin, baslangicTarihi, bitisTarihi,
            limit = lim, offset = off
        };
        var toplam = await oturum.SkalerAsync<int>(
            $"""
            SELECT COUNT(*)::int FROM "Satis" s
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            {where}
            """,
            p,
            iptalToken);
        var liste = await oturum.SorgulaAsync<SatisListeSatir>(
            $"""
            SELECT s."Id", s."SatisNo", s."SatisTarihi", s."SubeId", sb."SubeAdi",
                   s."CariId", c."Unvan" AS "CariAdi",
                   s."GenelToplam", s."ParaBirimi", s."Durum", s."OlusturanKullaniciId"
            FROM "Satis" s
            LEFT JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            {where}
            ORDER BY s."SatisTarihi" DESC, s."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            p,
            iptalToken);
        return (liste.ToList(), toplam);
    }

    public async Task<SatisDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<SatisDetaySatir>(
            """
            SELECT s."Id", s."FirmaId", s."SubeId", sb."SubeAdi", s."SatisNo",
                   s."CariId", c."Unvan" AS "CariAdi", s."SatisTarihi",
                   s."AraToplam", s."IndirimTutari", s."GenelToplam", s."ParaBirimi",
                   s."Aciklama", s."Durum", s."OlusturanKullaniciId",
                   s."OlusturmaTarihi", s."GuncellemeTarihi"
            FROM "Satis" s
            LEFT JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            WHERE s."Id" = @id AND s."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<IReadOnlyList<SatisKalemSatir>> KalemleriGetirAsync(
        int firmaId, int satisId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<SatisKalemSatir>(
            """
            SELECT k."Id", k."UrunId", u."UrunNo", u."UrunAdi", u."AyarId",
                   k."Miktar", k."Gram", k."HasGram", k."BirimFiyat",
                   k."IndirimTutari", k."KdvOrani", k."SatirToplami", k."SiraNo"
            FROM "SatisKalem" k
            INNER JOIN "Satis" s ON s."Id" = k."SatisId"
            INNER JOIN "Urun" u ON u."Id" = k."UrunId"
            WHERE k."SatisId" = @satisId AND s."FirmaId" = @firmaId
            ORDER BY k."SiraNo", k."Id"
            """,
            new { satisId, firmaId },
            iptalToken);
        return liste.ToList();
    }

    public async Task<IReadOnlyList<SatisOdemeSatir>> OdemeleriGetirAsync(
        int firmaId, int satisId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<SatisOdemeSatir>(
            """
            SELECT o."Id", o."OdemeTipi", o."KasaId", ka."KasaAdi",
                   o."Tutar", o."ParaBirimi", o."Aciklama"
            FROM "SatisOdeme" o
            INNER JOIN "Satis" s ON s."Id" = o."SatisId"
            LEFT JOIN "Kasa" ka ON ka."Id" = o."KasaId"
            WHERE o."SatisId" = @satisId AND s."FirmaId" = @firmaId
            ORDER BY o."Id"
            """,
            new { satisId, firmaId },
            iptalToken);
        return liste.ToList();
    }

    public Task<int> OlusturAsync(
        Satis satis,
        IReadOnlyList<SatisKalem> kalemler,
        IReadOnlyList<SatisOdeme> odemeler,
        bool tamamla,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(satis);
        ArgumentNullException.ThrowIfNull(kalemler);
        ArgumentNullException.ThrowIfNull(odemeler);
        FirmaIdDogrula(satis.FirmaId);

        return CalistirIslemAsync(
            IslemSatisOlustur,
            async (kapsam, ct) =>
            {
                await SatisNoAtaAsync(kapsam, satis, ct);
                ToplamlariUygula(satis, kalemler);
                if (tamamla)
                {
                    SatisKurallari.OdemeToplamiDogrula(
                        satis.GenelToplam,
                        odemeler.Sum(o => o.Tutar),
                        satis.CariId);
                }

                var id = await SatisInsertAsync(kapsam, satis, ct);
                satis.Id = id;
                await KalemleriYazAsync(kapsam, id, kalemler, ct);
                await OdemeleriYazAsync(kapsam, id, odemeler, ct);

                if (tamamla)
                {
                    await StokVeKasaUygulaAsync(kapsam, satis, kalemler, odemeler, ct);
                    satis.Tamamla(satis.OlusturanKullaniciId!.Value);
                    await DurumGuncelleAsync(kapsam, satis, ct);
                }

                return id;
            },
            iptalToken: iptalToken);
    }

    public Task GuncelleAsync(
        Satis satis,
        IReadOnlyList<SatisKalem> kalemler,
        IReadOnlyList<SatisOdeme> odemeler,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(satis);
        ArgumentNullException.ThrowIfNull(kalemler);
        ArgumentNullException.ThrowIfNull(odemeler);
        FirmaIdDogrula(satis.FirmaId);

        return CalistirIslemAsync(
            IslemSatisGuncelle,
            async (kapsam, ct) =>
            {
                var mevcut = await SatisKilitleAsync(kapsam, satis.FirmaId, satis.Id, ct)
                    ?? throw new InvalidOperationException("Satış bulunamadı.");
                if (!SatisDurumlari.DuzenlenebilirMi(mevcut.Durum))
                {
                    throw new InvalidOperationException("Yalnızca taslak satış düzenlenebilir.");
                }

                ToplamlariUygula(satis, kalemler);
                await kapsam.YurutAsync(
                    """
                    UPDATE "Satis" SET
                        "CariId" = @CariId,
                        "SatisTarihi" = @SatisTarihi,
                        "AraToplam" = @AraToplam,
                        "IndirimTutari" = @IndirimTutari,
                        "GenelToplam" = @GenelToplam,
                        "Aciklama" = @Aciklama,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    satis,
                    ct);

                await kapsam.YurutAsync(
                    """DELETE FROM "SatisOdeme" WHERE "SatisId" = @id""",
                    new { id = satis.Id },
                    ct);
                await kapsam.YurutAsync(
                    """DELETE FROM "SatisKalem" WHERE "SatisId" = @id""",
                    new { id = satis.Id },
                    ct);
                await KalemleriYazAsync(kapsam, satis.Id, kalemler, ct);
                await OdemeleriYazAsync(kapsam, satis.Id, odemeler, ct);
                return true;
            },
            iptalToken: iptalToken);
    }

    public Task TamamlaAsync(int firmaId, int satisId, int kullaniciId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            IslemSatisTamamla,
            async (kapsam, ct) =>
            {
                var satis = await SatisKilitleAsync(kapsam, firmaId, satisId, ct)
                    ?? throw new InvalidOperationException("Satış bulunamadı.");
                if (!SatisDurumlari.TamamlanabilirMi(satis.Durum))
                {
                    throw new InvalidOperationException("Yalnızca taslak satış tamamlanabilir.");
                }

                var kalemler = (await KalemleriOkuAsync(kapsam, satisId, ct)).ToList();
                var odemeler = (await OdemeleriOkuAsync(kapsam, satisId, ct)).ToList();
                ToplamlariUygula(satis, kalemler);
                SatisKurallari.OdemeToplamiDogrula(
                    satis.GenelToplam,
                    odemeler.Sum(o => o.Tutar),
                    satis.CariId);

                await StokVeKasaUygulaAsync(kapsam, satis, kalemler, odemeler, ct);
                satis.Tamamla(kullaniciId);
                await kapsam.YurutAsync(
                    """
                    UPDATE "Satis" SET
                        "AraToplam" = @AraToplam,
                        "IndirimTutari" = @IndirimTutari,
                        "GenelToplam" = @GenelToplam,
                        "Durum" = @Durum,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    satis,
                    ct);
                return true;
            },
            iptalToken: iptalToken);
    }

    public Task IptalEtAsync(int firmaId, int satisId, int kullaniciId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            IslemSatisIptal,
            async (kapsam, ct) =>
            {
                var satis = await SatisKilitleAsync(kapsam, firmaId, satisId, ct)
                    ?? throw new InvalidOperationException("Satış bulunamadı.");
                if (satis.Durum == SatisDurumlari.Iptal)
                {
                    throw new InvalidOperationException("Satış zaten iptal edilmiş.");
                }

                if (!SatisDurumlari.IptalEdilebilirMi(satis.Durum))
                {
                    throw new InvalidOperationException("Yalnızca tamamlanmış satış iptal edilebilir.");
                }

                var kalemler = await KalemleriOkuAsync(kapsam, satisId, ct);
                var odemeler = await OdemeleriOkuAsync(kapsam, satisId, ct);

                var urunIds = kalemler.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
                var urunler = await UrunOzetleriniYukleAsync(kapsam, firmaId, urunIds, ct);
                var stokOnbellek = await StoklariKilitleAsync(kapsam, firmaId, satis.SubeId, urunIds, ct);

                foreach (var kalem in kalemler)
                {
                    urunler.TryGetValue(kalem.UrunId, out var urun);
                    var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
                        kalem.Miktar, kalem.Gram, kalem.HasGram, urun?.Gram, urun?.HasGram);
                    var hareket = StokHareket.Olustur(
                        firmaId,
                        satis.SubeId,
                        kalem.UrunId,
                        StokHareketTipleri.IadeGirisi,
                        kalem.Miktar,
                        DateTime.UtcNow,
                        kullaniciId,
                        gram,
                        hasGram,
                        $"Satış iptal {satis.SatisNo}",
                        StokHareketKaynakTipleri.Satis,
                        satis.Id,
                        urunAktifMi: true,
                        ayarId: urun?.AyarId);
                    await StokHareketUygulaKapsamAsync(kapsam, hareket, stokOnbellek, ct);
                }

                var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
                var kasaOnbellek = await KasalarıKilitleAsync(kapsam, firmaId, kasaIds, ct);

                foreach (var odeme in odemeler)
                {
                    var tersTip = satis.CariId is > 0
                        ? KasaHareketTipleri.IadeTahsilat
                        : KasaHareketTipleri.KasaCikisi;
                    var kasaHareket = KasaHareket.Olustur(
                        firmaId,
                        satis.SubeId,
                        odeme.KasaId,
                        tersTip,
                        odeme.Tutar,
                        odeme.ParaBirimi,
                        DateTime.UtcNow,
                        kullaniciId,
                        satis.CariId,
                        $"Satış iptal {satis.SatisNo}",
                        KasaHareketKaynakTipleri.Satis,
                        satis.Id);
                    await KasaHareketUygulaKapsamAsync(kapsam, kasaHareket, kasaOnbellek, ct);
                }

                await SatisBelgeCariYazAsync(kapsam, satis, kullaniciId, iptalMi: true, ct);

                satis.IptalEt(kullaniciId);
                await DurumGuncelleAsync(kapsam, satis, ct);
                return true;
            },
            iptalToken: iptalToken);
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

    private static void ToplamlariUygula(Satis satis, IReadOnlyList<SatisKalem> kalemler)
    {
        var (ara, genel) = SatisKurallari.BelgeToplamiHesapla(
            kalemler.Select(k => k.SatirToplami).ToList(),
            satis.IndirimTutari);
        satis.ToplamlariAta(ara, genel);
    }

    private static async Task SatisNoAtaAsync(IFirmaDbIslemKapsami kapsam, Satis satis, CancellationToken ct)
    {
        await kapsam.YurutAsync("""LOCK TABLE "Satis" IN SHARE ROW EXCLUSIVE MODE""", null, ct);
        var sira = await kapsam.SkalerAsync<int>(
            """
            SELECT COALESCE(MAX(
                CASE
                    WHEN "SatisNo" ~ '^SF[0-9]+$'
                    THEN CAST(SUBSTRING("SatisNo" FROM 3) AS INTEGER)
                    ELSE 0
                END
            ), 0) + 1
            FROM "Satis"
            WHERE "FirmaId" = @firmaId
            """,
            new { firmaId = satis.FirmaId },
            ct);
        satis.SatisNoAta(SatisKurallari.SatisNoBicimle(sira));
    }

    private static async Task<int> SatisInsertAsync(IFirmaDbIslemKapsami kapsam, Satis satis, CancellationToken ct) =>
        await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "Satis"
            (
                "FirmaId", "SubeId", "SatisNo", "CariId", "SatisTarihi",
                "AraToplam", "IndirimTutari", "GenelToplam", "ParaBirimi",
                "Aciklama", "Durum", "AktifMi",
                "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @FirmaId, @SubeId, @SatisNo, @CariId, @SatisTarihi,
                @AraToplam, @IndirimTutari, @GenelToplam, @ParaBirimi,
                @Aciklama, @Durum, @AktifMi,
                @OlusturanKullaniciId, @OlusturmaTarihi
            )
            RETURNING "Id"
            """,
            satis,
            ct);

    private static async Task KalemleriYazAsync(
        IFirmaDbIslemKapsami kapsam, int satisId, IReadOnlyList<SatisKalem> kalemler, CancellationToken ct)
    {
        var sira = 1;
        foreach (var k in kalemler)
        {
            k.SatisId = satisId;
            k.SiraNo = sira++;
            await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "SatisKalem"
                (
                    "SatisId", "UrunId", "Miktar", "Gram", "HasGram",
                    "BirimFiyat", "IndirimTutari", "KdvOrani", "SatirToplami", "SiraNo"
                )
                VALUES
                (
                    @SatisId, @UrunId, @Miktar, @Gram, @HasGram,
                    @BirimFiyat, @IndirimTutari, @KdvOrani, @SatirToplami, @SiraNo
                )
                RETURNING "Id"
                """,
                k,
                ct);
        }
    }

    private static async Task OdemeleriYazAsync(
        IFirmaDbIslemKapsami kapsam, int satisId, IReadOnlyList<SatisOdeme> odemeler, CancellationToken ct)
    {
        foreach (var o in odemeler)
        {
            o.SatisId = satisId;
            await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "SatisOdeme"
                ("SatisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi", "Aciklama")
                VALUES
                (@SatisId, @OdemeTipi, @KasaId, @Tutar, @ParaBirimi, @Aciklama)
                RETURNING "Id"
                """,
                o,
                ct);
        }
    }

    private static async Task<Satis?> SatisKilitleAsync(
        IFirmaDbIslemKapsami kapsam, int firmaId, int id, CancellationToken ct) =>
        await kapsam.TekVeyaVarsayilanAsync<Satis>(
            """
            SELECT "Id", "FirmaId", "SubeId", "SatisNo", "CariId", "SatisTarihi",
                   "AraToplam", "IndirimTutari", "GenelToplam", "ParaBirimi",
                   "Aciklama", "Durum", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Satis"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { id, firmaId },
            ct);

    private static async Task DurumGuncelleAsync(IFirmaDbIslemKapsami kapsam, Satis satis, CancellationToken ct) =>
        await kapsam.YurutAsync(
            """
            UPDATE "Satis" SET
                "Durum" = @Durum,
                "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                "GuncellemeTarihi" = @GuncellemeTarihi
            WHERE "Id" = @Id AND "FirmaId" = @FirmaId
            """,
            satis,
            ct);

    private static async Task<IReadOnlyList<SatisKalem>> KalemleriOkuAsync(
        IFirmaDbIslemKapsami kapsam, int satisId, CancellationToken ct)
    {
        var liste = await kapsam.SorgulaAsync<SatisKalem>(
            """
            SELECT "Id", "SatisId", "UrunId", "Miktar", "Gram", "HasGram",
                   "BirimFiyat", "IndirimTutari", "KdvOrani", "SatirToplami", "SiraNo"
            FROM "SatisKalem" WHERE "SatisId" = @satisId ORDER BY "SiraNo", "Id"
            """,
            new { satisId },
            ct);
        return liste.ToList();
    }

    private static async Task<IReadOnlyList<SatisOdeme>> OdemeleriOkuAsync(
        IFirmaDbIslemKapsami kapsam, int satisId, CancellationToken ct)
    {
        var liste = await kapsam.SorgulaAsync<SatisOdeme>(
            """
            SELECT "Id", "SatisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi", "Aciklama"
            FROM "SatisOdeme" WHERE "SatisId" = @satisId ORDER BY "Id"
            """,
            new { satisId },
            ct);
        return liste.ToList();
    }

    private static async Task StokVeKasaUygulaAsync(
        IFirmaDbIslemKapsami kapsam,
        Satis satis,
        IReadOnlyList<SatisKalem> kalemler,
        IReadOnlyList<SatisOdeme> odemeler,
        CancellationToken ct)
    {
        var kullaniciId = satis.OlusturanKullaniciId
            ?? satis.GuncelleyenKullaniciId
            ?? throw new InvalidOperationException("Kullanıcı kimliği yok.");

        var urunIds = kalemler.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
        var urunler = await UrunOzetleriniYukleAsync(kapsam, satis.FirmaId, urunIds, ct);
        var stokOnbellek = await StoklariKilitleAsync(kapsam, satis.FirmaId, satis.SubeId, urunIds, ct);

        foreach (var kalem in kalemler)
        {
            if (!urunler.TryGetValue(kalem.UrunId, out var urun))
            {
                throw new InvalidOperationException($"Ürün bulunamadı (Id={kalem.UrunId}).");
            }

            var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
                kalem.Miktar, kalem.Gram, kalem.HasGram, urun.Gram, urun.HasGram);
            var hareket = StokHareket.Olustur(
                satis.FirmaId,
                satis.SubeId,
                kalem.UrunId,
                StokHareketTipleri.SatisCikisi,
                kalem.Miktar,
                satis.SatisTarihi,
                kullaniciId,
                gram,
                hasGram,
                $"Satış {satis.SatisNo}",
                StokHareketKaynakTipleri.Satis,
                satis.Id,
                urunAktifMi: urun.AktifMi,
                ayarId: urun.AyarId);
            await StokHareketUygulaKapsamAsync(kapsam, hareket, stokOnbellek, ct);
        }

        // Belge cari etkisi (ödemeden ayrı): Cari varsa GenelToplam kadar Borç
        await SatisBelgeCariYazAsync(kapsam, satis, kullaniciId, iptalMi: false, ct);

        var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
        var kasaOnbellek = await KasalarıKilitleAsync(kapsam, satis.FirmaId, kasaIds, ct);

        foreach (var odeme in odemeler)
        {
            if (!string.Equals(odeme.ParaBirimi, satis.ParaBirimi, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Ödeme para birimi satış para birimi ile aynı olmalıdır.");
            }

            var kasaTip = satis.CariId is > 0
                ? KasaHareketTipleri.Tahsilat
                : KasaHareketTipleri.KasaGirisi;
            var kasaHareket = KasaHareket.Olustur(
                satis.FirmaId,
                satis.SubeId,
                odeme.KasaId,
                kasaTip,
                odeme.Tutar,
                odeme.ParaBirimi,
                satis.SatisTarihi,
                kullaniciId,
                satis.CariId,
                $"Satış {satis.SatisNo}",
                KasaHareketKaynakTipleri.Satis,
                satis.Id);
            await KasaHareketUygulaKapsamAsync(kapsam, kasaHareket, kasaOnbellek, ct);
        }
    }

    private static async Task SatisBelgeCariYazAsync(
        IFirmaDbIslemKapsami kapsam,
        Satis satis,
        int kullaniciId,
        bool iptalMi,
        CancellationToken ct)
    {
        if (satis.CariId is not > 0 || satis.GenelToplam <= 0)
        {
            return;
        }

        var (tip, borc, alacak) = iptalMi
            ? CariBelgeKurallari.SatisBelgeIptalHareketi(satis.GenelToplam)
            : CariBelgeKurallari.SatisBelgeHareketi(satis.GenelToplam);

        var hareket = CariHareket.Olustur(
            satis.FirmaId,
            satis.SubeId,
            satis.CariId.Value,
            iptalMi ? DateTime.UtcNow : satis.SatisTarihi,
            tip,
            borc,
            alacak,
            kullaniciId,
            iptalMi ? $"Satış iptal {satis.SatisNo}" : $"Satış {satis.SatisNo}",
            CariBelgeKurallari.KaynakSatis,
            satis.Id);

        await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "CariHareket"
            ("FirmaId","SubeId","CariId","HareketTarihi","HareketTipi",
             "Aciklama","Borc","Alacak","KaynakTipi","KaynakId",
             "OlusturanKullaniciId","OlusturmaTarihi")
            VALUES
            (@FirmaId,@SubeId,@CariId,@HareketTarihi,@HareketTipi,
             @Aciklama,@Borc,@Alacak,@KaynakTipi,@KaynakId,
             @OlusturanKullaniciId,@OlusturmaTarihi)
            RETURNING "Id"
            """,
            hareket,
            ct);
    }

    private sealed class UrunOzet
    {
        public int Id { get; set; }
        public int? AyarId { get; set; }
        public bool AktifMi { get; set; }
        public decimal? Gram { get; set; }
        public decimal? HasGram { get; set; }
    }

    private static async Task<Dictionary<int, UrunOzet>> UrunOzetleriniYukleAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int[] urunIds,
        CancellationToken ct)
    {
        if (urunIds.Length == 0)
        {
            return new Dictionary<int, UrunOzet>();
        }

        var liste = await kapsam.SorgulaAsync<UrunOzet>(
            """
            SELECT "Id", "AyarId", "AktifMi", "Gram", "HasGram"
            FROM "Urun"
            WHERE "FirmaId" = @firmaId AND "Id" = ANY(@urunIds)
            """,
            new { firmaId, urunIds },
            ct);
        return liste.ToDictionary(u => u.Id);
    }

    private static async Task<Dictionary<int, Stok>> StoklariKilitleAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int subeId,
        int[] urunIds,
        CancellationToken ct)
    {
        if (urunIds.Length == 0)
        {
            return new Dictionary<int, Stok>();
        }

        var liste = await kapsam.SorgulaAsync<Stok>(
            """
            SELECT "Id", "FirmaId", "SubeId", "UrunId",
                   "Miktar", "Gram", "HasGram", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Stok"
            WHERE "FirmaId" = @firmaId AND "SubeId" = @subeId AND "UrunId" = ANY(@urunIds)
            FOR UPDATE
            """,
            new { firmaId, subeId, urunIds },
            ct);
        return liste.ToDictionary(s => s.UrunId);
    }

    private static async Task<Dictionary<int, Kasa>> KasalarıKilitleAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        int[] kasaIds,
        CancellationToken ct)
    {
        if (kasaIds.Length == 0)
        {
            return new Dictionary<int, Kasa>();
        }

        var liste = await kapsam.SorgulaAsync<Kasa>(
            """
            SELECT "Id", "FirmaId", "SubeId", "KasaAdi", "KasaKodu", "ParaBirimi",
                   "Aciklama", "Bakiye", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Kasa"
            WHERE "FirmaId" = @firmaId AND "Id" = ANY(@kasaIds)
            FOR UPDATE
            """,
            new { firmaId, kasaIds },
            ct);
        return liste.ToDictionary(k => k.Id);
    }

    private static async Task StokHareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam,
        StokHareket hareket,
        Dictionary<int, Stok> stokOnbellek,
        CancellationToken ct)
    {
        stokOnbellek.TryGetValue(hareket.UrunId, out var stok);

        decimal onceki;
        if (stok is null)
        {
            if (StokHareketTipleri.BakiyeAzaltirMi(hareket.HareketTipi))
            {
                throw new InvalidOperationException("Şubede stok kaydı yok; satış çıkışı yapılamaz.");
            }

            onceki = 0;
            stok = Stok.Olustur(
                hareket.FirmaId, hareket.SubeId, hareket.UrunId, hareket.OlusturanKullaniciId,
                0, null, null, true);
            stok.HareketUygula(hareket.HareketTipi, hareket.Miktar, hareket.Gram, hareket.HasGram,
                hareket.OlusturanKullaniciId);
            stok.Id = await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "Stok"
                ("FirmaId","SubeId","UrunId","Miktar","Gram","HasGram","AktifMi",
                 "OlusturanKullaniciId","OlusturmaTarihi","GuncelleyenKullaniciId","GuncellemeTarihi")
                VALUES
                (@FirmaId,@SubeId,@UrunId,@Miktar,@Gram,@HasGram,@AktifMi,
                 @OlusturanKullaniciId,@OlusturmaTarihi,@GuncelleyenKullaniciId,@GuncellemeTarihi)
                RETURNING "Id"
                """,
                stok, ct);
        }
        else
        {
            onceki = stok.Miktar;
            stok.HareketUygula(hareket.HareketTipi, hareket.Miktar, hareket.Gram, hareket.HasGram,
                hareket.OlusturanKullaniciId);
            await kapsam.YurutAsync(
                """
                UPDATE "Stok" SET
                    "Miktar" = @Miktar, "Gram" = @Gram, "HasGram" = @HasGram,
                    "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                    "GuncellemeTarihi" = @GuncellemeTarihi
                WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                """,
                stok, ct);
        }

        stokOnbellek[hareket.UrunId] = stok;
        hareket.BakiyeAnliklariniAta(onceki, stok.Miktar);
        hareket.Id = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "StokHareket"
            ("FirmaId","SubeId","UrunId","HareketTipi","Miktar","Gram","HasGram","AyarId",
             "OncekiStok","SonrakiStok","IlgiliHareketId","HareketTarihi","Aciklama",
             "KaynakTipi","KaynakId","OlusturanKullaniciId","OlusturmaTarihi")
            VALUES
            (@FirmaId,@SubeId,@UrunId,@HareketTipi,@Miktar,@Gram,@HasGram,@AyarId,
             @OncekiStok,@SonrakiStok,@IlgiliHareketId,@HareketTarihi,@Aciklama,
             @KaynakTipi,@KaynakId,@OlusturanKullaniciId,@OlusturmaTarihi)
            RETURNING "Id"
            """,
            hareket, ct);
    }

    private static async Task KasaHareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam,
        KasaHareket hareket,
        Dictionary<int, Kasa> kasaOnbellek,
        CancellationToken ct)
    {
        if (!kasaOnbellek.TryGetValue(hareket.KasaId, out var kasa))
        {
            throw new InvalidOperationException("Kasa bulunamadı.");
        }

        if (!kasa.AktifMi)
        {
            throw new InvalidOperationException("Pasif kasaya hareket yapılamaz.");
        }

        if (kasa.SubeId != hareket.SubeId)
        {
            throw new InvalidOperationException("Kasa şube bilgisi satış şubesi ile uyuşmuyor.");
        }

        KasaHareketKurallari.ParaBirimiEslesmeli(kasa.ParaBirimi, hareket.ParaBirimi);
        var onceki = kasa.Bakiye;
        kasa.HareketUygula(hareket.HareketTipi, hareket.Tutar, hareket.OlusturanKullaniciId);
        hareket.BakiyeAnliklariniAta(onceki, kasa.Bakiye);
        kasaOnbellek[hareket.KasaId] = kasa;

        await kapsam.YurutAsync(
            """
            UPDATE "Kasa" SET
                "Bakiye" = @Bakiye,
                "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                "GuncellemeTarihi" = @GuncellemeTarihi
            WHERE "Id" = @Id AND "FirmaId" = @FirmaId
            """,
            kasa, ct);

        hareket.Id = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "KasaHareket"
            ("FirmaId","SubeId","KasaId","HareketTipi","Tutar","ParaBirimi",
             "OncekiBakiye","SonrakiBakiye","CariId","KaynakTipi","KaynakId","IlgiliHareketId",
             "HareketTarihi","Aciklama","OlusturanKullaniciId","OlusturmaTarihi")
            VALUES
            (@FirmaId,@SubeId,@KasaId,@HareketTipi,@Tutar,@ParaBirimi,
             @OncekiBakiye,@SonrakiBakiye,@CariId,@KaynakTipi,@KaynakId,@IlgiliHareketId,
             @HareketTarihi,@Aciklama,@OlusturanKullaniciId,@OlusturmaTarihi)
            RETURNING "Id"
            """,
            hareket, ct);

        if (hareket.CariId is > 0 && KasaHareketTipleri.CariBaglantiliMi(hareket.HareketTipi))
        {
            decimal borc = 0, alacak = 0;
            string cariTip;
            if (hareket.HareketTipi is KasaHareketTipleri.Tahsilat or KasaHareketTipleri.IadeOdeme)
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
                ("FirmaId","SubeId","CariId","HareketTarihi","HareketTipi",
                 "Aciklama","Borc","Alacak","KaynakTipi","KaynakId",
                 "OlusturanKullaniciId","OlusturmaTarihi")
                VALUES
                (@firmaId,@subeId,@cariId,@hareketTarihi,@hareketTipi,
                 @aciklama,@borc,@alacak,@kaynakTipi,@kaynakId,
                 @kullaniciId,NOW())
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
