using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class AlisRepository : FirmaDbRepositoryTemeli, IAlisRepository
{
    private const string IslemAlisOlustur = FirmaDbKritikIslemler.Alis;
    private const string IslemAlisGuncelle = "AlisGuncelle";
    private const string IslemAlisTamamla = "AlisTamamla";
    private const string IslemAlisIptal = "AlisIptal";

    public AlisRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<(IReadOnlyList<AlisListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? alisNo = null,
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
            return (Array.Empty<AlisListeSatir>(), 0);
        }

        var (lim, off) = LimitOffsetNormalize(limit, offset);
        var aramaMetin = NormalizeArama(arama);
        var no = string.IsNullOrWhiteSpace(alisNo) ? null : alisNo.Trim();
        var dr = string.IsNullOrWhiteSpace(durum) ? null : durum.Trim();

        await using var oturum = await OturumAcAsync(iptalToken);
        const string where =
            """
            WHERE s."FirmaId" = @firmaId
              AND s."SubeId" = ANY(@yetkili)
              AND (@subeId IS NULL OR s."SubeId" = @subeId)
              AND (@cariId IS NULL OR s."CariId" = @cariId)
              AND (@durum IS NULL OR s."Durum" = @durum)
              AND (@alisNo IS NULL OR s."AlisNo" ILIKE @alisNo)
              AND (@arama IS NULL OR s."AlisNo" ILIKE @arama OR COALESCE(c."Unvan", '') ILIKE @arama)
              AND (@baslangicTarihi::timestamp IS NULL OR s."AlisTarihi" >= @baslangicTarihi::timestamp)
              AND (@bitisTarihi::timestamp IS NULL OR s."AlisTarihi" < @bitisTarihi::timestamp)
            """;
        var p = new
        {
            firmaId, yetkili, subeId, cariId, durum = dr,
            alisNo = no is null ? null : $"%{no}%",
            arama = aramaMetin, baslangicTarihi, bitisTarihi,
            limit = lim, offset = off
        };
        var toplam = await oturum.SkalerAsync<int>(
            $"""
            SELECT COUNT(*)::int FROM "Alis" s
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            {where}
            """,
            p,
            iptalToken);
        var liste = await oturum.SorgulaAsync<AlisListeSatir>(
            $"""
            SELECT s."Id", s."AlisNo", s."AlisTarihi", s."SubeId", sb."SubeAdi",
                   s."CariId", c."Unvan" AS "CariAdi",
                   s."GenelToplam", s."ParaBirimi", s."Durum", s."OlusturanKullaniciId"
            FROM "Alis" s
            LEFT JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            {where}
            ORDER BY s."AlisTarihi" DESC, s."Id" DESC
            LIMIT @limit OFFSET @offset
            """,
            p,
            iptalToken);
        return (liste.ToList(), toplam);
    }

    public async Task<AlisDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        if (id <= 0) return null;
        await using var oturum = await OturumAcAsync(iptalToken);
        return await oturum.TekVeyaVarsayilanAsync<AlisDetaySatir>(
            """
            SELECT s."Id", s."FirmaId", s."SubeId", sb."SubeAdi", s."AlisNo",
                   s."CariId", c."Unvan" AS "CariAdi", s."AlisTarihi",
                   s."AraToplam", s."IndirimTutari", s."GenelToplam", s."ParaBirimi",
                   s."Aciklama", s."Durum", s."OlusturanKullaniciId",
                   s."OlusturmaTarihi", s."GuncellemeTarihi"
            FROM "Alis" s
            LEFT JOIN "Subeler" sb ON sb."Id" = s."SubeId"
            LEFT JOIN "Cari" c ON c."Id" = s."CariId"
            WHERE s."Id" = @id AND s."FirmaId" = @firmaId
            """,
            new { id, firmaId },
            iptalToken);
    }

    public async Task<IReadOnlyList<AlisKalemSatir>> KalemleriGetirAsync(
        int firmaId, int alisId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<AlisKalemSatir>(
            """
            SELECT k."Id", k."UrunId", u."UrunNo", u."UrunAdi", u."AyarId",
                   k."Miktar", k."Gram", k."HasGram", k."BirimFiyat",
                   k."IndirimTutari", k."KdvOrani", k."SatirToplami", k."SiraNo"
            FROM "AlisKalem" k
            INNER JOIN "Alis" s ON s."Id" = k."AlisId"
            INNER JOIN "Urun" u ON u."Id" = k."UrunId"
            WHERE k."AlisId" = @alisId AND s."FirmaId" = @firmaId
            ORDER BY k."SiraNo", k."Id"
            """,
            new { alisId, firmaId },
            iptalToken);
        return liste.ToList();
    }

    public async Task<IReadOnlyList<AlisOdemeSatir>> OdemeleriGetirAsync(
        int firmaId, int alisId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        await using var oturum = await OturumAcAsync(iptalToken);
        var liste = await oturum.SorgulaAsync<AlisOdemeSatir>(
            """
            SELECT o."Id", o."OdemeTipi", o."KasaId", ka."KasaAdi",
                   o."Tutar", o."ParaBirimi", o."Aciklama"
            FROM "AlisOdeme" o
            INNER JOIN "Alis" s ON s."Id" = o."AlisId"
            LEFT JOIN "Kasa" ka ON ka."Id" = o."KasaId"
            WHERE o."AlisId" = @alisId AND s."FirmaId" = @firmaId
            ORDER BY o."Id"
            """,
            new { alisId, firmaId },
            iptalToken);
        return liste.ToList();
    }

    public Task<int> OlusturAsync(
        Alis alis,
        IReadOnlyList<AlisKalem> kalemler,
        IReadOnlyList<AlisOdeme> odemeler,
        bool tamamla,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(alis);
        ArgumentNullException.ThrowIfNull(kalemler);
        ArgumentNullException.ThrowIfNull(odemeler);
        FirmaIdDogrula(alis.FirmaId);

        return CalistirIslemAsync(
            IslemAlisOlustur,
            async (kapsam, ct) =>
            {
                await AlisNoAtaAsync(kapsam, alis, ct);
                ToplamlariUygula(alis, kalemler);
                if (tamamla)
                {
                    AlisKurallari.OdemeToplamiDogrula(
                        alis.GenelToplam,
                        odemeler.Sum(o => o.Tutar),
                        alis.CariId);
                }

                var id = await AlisInsertAsync(kapsam, alis, ct);
                alis.Id = id;
                await KalemleriYazAsync(kapsam, id, kalemler, ct);
                await OdemeleriYazAsync(kapsam, id, odemeler, ct);

                if (tamamla)
                {
                    await StokVeKasaUygulaAsync(kapsam, alis, kalemler, odemeler, ct);
                    alis.Tamamla(alis.OlusturanKullaniciId!.Value);
                    await DurumGuncelleAsync(kapsam, alis, ct);
                }

                return id;
            },
            iptalToken: iptalToken);
    }

    public Task GuncelleAsync(
        Alis alis,
        IReadOnlyList<AlisKalem> kalemler,
        IReadOnlyList<AlisOdeme> odemeler,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(alis);
        ArgumentNullException.ThrowIfNull(kalemler);
        ArgumentNullException.ThrowIfNull(odemeler);
        FirmaIdDogrula(alis.FirmaId);

        return CalistirIslemAsync(
            IslemAlisGuncelle,
            async (kapsam, ct) =>
            {
                var mevcut = await AlisKilitleAsync(kapsam, alis.FirmaId, alis.Id, ct)
                    ?? throw new InvalidOperationException("Alış bulunamadı.");
                if (!AlisDurumlari.DuzenlenebilirMi(mevcut.Durum))
                {
                    throw new InvalidOperationException("Yalnızca taslak alış düzenlenebilir.");
                }

                ToplamlariUygula(alis, kalemler);
                await kapsam.YurutAsync(
                    """
                    UPDATE "Alis" SET
                        "CariId" = @CariId,
                        "AlisTarihi" = @AlisTarihi,
                        "AraToplam" = @AraToplam,
                        "IndirimTutari" = @IndirimTutari,
                        "GenelToplam" = @GenelToplam,
                        "Aciklama" = @Aciklama,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    alis,
                    ct);

                await kapsam.YurutAsync(
                    """DELETE FROM "AlisOdeme" WHERE "AlisId" = @id""",
                    new { id = alis.Id },
                    ct);
                await kapsam.YurutAsync(
                    """DELETE FROM "AlisKalem" WHERE "AlisId" = @id""",
                    new { id = alis.Id },
                    ct);
                await KalemleriYazAsync(kapsam, alis.Id, kalemler, ct);
                await OdemeleriYazAsync(kapsam, alis.Id, odemeler, ct);
                return true;
            },
            iptalToken: iptalToken);
    }

    public Task TamamlaAsync(int firmaId, int alisId, int kullaniciId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            IslemAlisTamamla,
            async (kapsam, ct) =>
            {
                var alis = await AlisKilitleAsync(kapsam, firmaId, alisId, ct)
                    ?? throw new InvalidOperationException("Alış bulunamadı.");
                if (!AlisDurumlari.TamamlanabilirMi(alis.Durum))
                {
                    throw new InvalidOperationException("Yalnızca taslak alış tamamlanabilir.");
                }

                var kalemler = (await KalemleriOkuAsync(kapsam, alisId, ct)).ToList();
                var odemeler = (await OdemeleriOkuAsync(kapsam, alisId, ct)).ToList();
                ToplamlariUygula(alis, kalemler);
                AlisKurallari.OdemeToplamiDogrula(
                    alis.GenelToplam,
                    odemeler.Sum(o => o.Tutar),
                    alis.CariId);

                await StokVeKasaUygulaAsync(kapsam, alis, kalemler, odemeler, ct);
                alis.Tamamla(kullaniciId);
                await kapsam.YurutAsync(
                    """
                    UPDATE "Alis" SET
                        "AraToplam" = @AraToplam,
                        "IndirimTutari" = @IndirimTutari,
                        "GenelToplam" = @GenelToplam,
                        "Durum" = @Durum,
                        "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                        "GuncellemeTarihi" = @GuncellemeTarihi
                    WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                    """,
                    alis,
                    ct);
                return true;
            },
            iptalToken: iptalToken);
    }

    public Task IptalEtAsync(int firmaId, int alisId, int kullaniciId, CancellationToken iptalToken = default)
    {
        FirmaIdDogrula(firmaId);
        return CalistirIslemAsync(
            IslemAlisIptal,
            async (kapsam, ct) =>
            {
                var alis = await AlisKilitleAsync(kapsam, firmaId, alisId, ct)
                    ?? throw new InvalidOperationException("Alış bulunamadı.");
                if (alis.Durum == AlisDurumlari.Iptal)
                {
                    throw new InvalidOperationException("Alış zaten iptal edilmiş.");
                }

                if (!AlisDurumlari.IptalEdilebilirMi(alis.Durum))
                {
                    throw new InvalidOperationException("Yalnızca tamamlanmış alış iptal edilebilir.");
                }

                var kalemler = await KalemleriOkuAsync(kapsam, alisId, ct);
                var odemeler = await OdemeleriOkuAsync(kapsam, alisId, ct);

                var urunIds = kalemler.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
                var urunler = await UrunOzetleriniYukleAsync(kapsam, firmaId, urunIds, ct);
                var stokOnbellek = await StoklariKilitleAsync(kapsam, firmaId, alis.SubeId, urunIds, ct);

                foreach (var kalem in kalemler)
                {
                    urunler.TryGetValue(kalem.UrunId, out var urun);
                    var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
                        kalem.Miktar, kalem.Gram, kalem.HasGram, urun?.Gram, urun?.HasGram);
                    var hareket = StokHareket.Olustur(
                        firmaId,
                        alis.SubeId,
                        kalem.UrunId,
                        StokHareketTipleri.IadeCikisi,
                        kalem.Miktar,
                        DateTime.UtcNow,
                        kullaniciId,
                        gram,
                        hasGram,
                        $"Alış iptal {alis.AlisNo}",
                        StokHareketKaynakTipleri.Alis,
                        alis.Id,
                        urunAktifMi: true,
                        ayarId: urun?.AyarId);
                    await StokHareketUygulaKapsamAsync(kapsam, hareket, stokOnbellek, ct);
                }

                var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
                var kasaOnbellek = await KasalarıKilitleAsync(kapsam, firmaId, kasaIds, ct);

                foreach (var odeme in odemeler)
                {
                    var tersTip = alis.CariId is > 0
                        ? KasaHareketTipleri.IadeOdeme
                        : KasaHareketTipleri.KasaGirisi;
                    var kasaHareket = KasaHareket.Olustur(
                        firmaId,
                        alis.SubeId,
                        odeme.KasaId,
                        tersTip,
                        odeme.Tutar,
                        odeme.ParaBirimi,
                        DateTime.UtcNow,
                        kullaniciId,
                        alis.CariId,
                        $"Alış iptal {alis.AlisNo}",
                        KasaHareketKaynakTipleri.Alis,
                        alis.Id);
                    await KasaHareketUygulaKapsamAsync(kapsam, kasaHareket, kasaOnbellek, ct);
                }

                await AlisBelgeCariYazAsync(kapsam, alis, kullaniciId, iptalMi: true, ct);

                alis.IptalEt(kullaniciId);
                await DurumGuncelleAsync(kapsam, alis, ct);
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

    private static void ToplamlariUygula(Alis alis, IReadOnlyList<AlisKalem> kalemler)
    {
        var (ara, genel) = AlisKurallari.BelgeToplamiHesapla(
            kalemler.Select(k => k.SatirToplami).ToList(),
            alis.IndirimTutari);
        alis.ToplamlariAta(ara, genel);
    }

    private static async Task AlisNoAtaAsync(IFirmaDbIslemKapsami kapsam, Alis alis, CancellationToken ct)
    {
        await kapsam.YurutAsync("""LOCK TABLE "Alis" IN SHARE ROW EXCLUSIVE MODE""", null, ct);
        var sira = await kapsam.SkalerAsync<int>(
            """
            SELECT COALESCE(MAX(
                CASE
                    WHEN "AlisNo" ~ '^AL[0-9]+$'
                    THEN CAST(SUBSTRING("AlisNo" FROM 3) AS INTEGER)
                    ELSE 0
                END
            ), 0) + 1
            FROM "Alis"
            WHERE "FirmaId" = @firmaId
            """,
            new { firmaId = alis.FirmaId },
            ct);
        alis.AlisNoAta(AlisKurallari.AlisNoBicimle(sira));
    }

    private static async Task<int> AlisInsertAsync(IFirmaDbIslemKapsami kapsam, Alis alis, CancellationToken ct) =>
        await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "Alis"
            (
                "FirmaId", "SubeId", "AlisNo", "CariId", "AlisTarihi",
                "AraToplam", "IndirimTutari", "GenelToplam", "ParaBirimi",
                "Aciklama", "Durum", "AktifMi",
                "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @FirmaId, @SubeId, @AlisNo, @CariId, @AlisTarihi,
                @AraToplam, @IndirimTutari, @GenelToplam, @ParaBirimi,
                @Aciklama, @Durum, @AktifMi,
                @OlusturanKullaniciId, @OlusturmaTarihi
            )
            RETURNING "Id"
            """,
            alis,
            ct);

    private static async Task KalemleriYazAsync(
        IFirmaDbIslemKapsami kapsam, int alisId, IReadOnlyList<AlisKalem> kalemler, CancellationToken ct)
    {
        var sira = 1;
        foreach (var k in kalemler)
        {
            k.AlisId = alisId;
            k.SiraNo = sira++;
            await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "AlisKalem"
                (
                    "AlisId", "UrunId", "Miktar", "Gram", "HasGram",
                    "BirimFiyat", "IndirimTutari", "KdvOrani", "SatirToplami", "SiraNo"
                )
                VALUES
                (
                    @AlisId, @UrunId, @Miktar, @Gram, @HasGram,
                    @BirimFiyat, @IndirimTutari, @KdvOrani, @SatirToplami, @SiraNo
                )
                RETURNING "Id"
                """,
                k,
                ct);
        }
    }

    private static async Task OdemeleriYazAsync(
        IFirmaDbIslemKapsami kapsam, int alisId, IReadOnlyList<AlisOdeme> odemeler, CancellationToken ct)
    {
        foreach (var o in odemeler)
        {
            o.AlisId = alisId;
            await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "AlisOdeme"
                ("AlisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi", "Aciklama")
                VALUES
                (@AlisId, @OdemeTipi, @KasaId, @Tutar, @ParaBirimi, @Aciklama)
                RETURNING "Id"
                """,
                o,
                ct);
        }
    }

    private static async Task<Alis?> AlisKilitleAsync(
        IFirmaDbIslemKapsami kapsam, int firmaId, int id, CancellationToken ct) =>
        await kapsam.TekVeyaVarsayilanAsync<Alis>(
            """
            SELECT "Id", "FirmaId", "SubeId", "AlisNo", "CariId", "AlisTarihi",
                   "AraToplam", "IndirimTutari", "GenelToplam", "ParaBirimi",
                   "Aciklama", "Durum", "AktifMi",
                   "OlusturanKullaniciId", "OlusturmaTarihi",
                   "GuncelleyenKullaniciId", "GuncellemeTarihi"
            FROM "Alis"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            FOR UPDATE
            """,
            new { id, firmaId },
            ct);

    private static async Task DurumGuncelleAsync(IFirmaDbIslemKapsami kapsam, Alis alis, CancellationToken ct) =>
        await kapsam.YurutAsync(
            """
            UPDATE "Alis" SET
                "Durum" = @Durum,
                "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                "GuncellemeTarihi" = @GuncellemeTarihi
            WHERE "Id" = @Id AND "FirmaId" = @FirmaId
            """,
            alis,
            ct);

    private static async Task<IReadOnlyList<AlisKalem>> KalemleriOkuAsync(
        IFirmaDbIslemKapsami kapsam, int alisId, CancellationToken ct)
    {
        var liste = await kapsam.SorgulaAsync<AlisKalem>(
            """
            SELECT "Id", "AlisId", "UrunId", "Miktar", "Gram", "HasGram",
                   "BirimFiyat", "IndirimTutari", "KdvOrani", "SatirToplami", "SiraNo"
            FROM "AlisKalem" WHERE "AlisId" = @alisId ORDER BY "SiraNo", "Id"
            """,
            new { alisId },
            ct);
        return liste.ToList();
    }

    private static async Task<IReadOnlyList<AlisOdeme>> OdemeleriOkuAsync(
        IFirmaDbIslemKapsami kapsam, int alisId, CancellationToken ct)
    {
        var liste = await kapsam.SorgulaAsync<AlisOdeme>(
            """
            SELECT "Id", "AlisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi", "Aciklama"
            FROM "AlisOdeme" WHERE "AlisId" = @alisId ORDER BY "Id"
            """,
            new { alisId },
            ct);
        return liste.ToList();
    }

    private static async Task StokVeKasaUygulaAsync(
        IFirmaDbIslemKapsami kapsam,
        Alis alis,
        IReadOnlyList<AlisKalem> kalemler,
        IReadOnlyList<AlisOdeme> odemeler,
        CancellationToken ct)
    {
        var kullaniciId = alis.OlusturanKullaniciId
            ?? alis.GuncelleyenKullaniciId
            ?? throw new InvalidOperationException("Kullanıcı kimliği yok.");

        var urunIds = kalemler.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
        var urunler = await UrunOzetleriniYukleAsync(kapsam, alis.FirmaId, urunIds, ct);
        var stokOnbellek = await StoklariKilitleAsync(kapsam, alis.FirmaId, alis.SubeId, urunIds, ct);

        foreach (var kalem in kalemler)
        {
            if (!urunler.TryGetValue(kalem.UrunId, out var urun))
            {
                throw new InvalidOperationException($"Ürün bulunamadı (Id={kalem.UrunId}).");
            }

            var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
                kalem.Miktar, kalem.Gram, kalem.HasGram, urun.Gram, urun.HasGram);
            var hareket = StokHareket.Olustur(
                alis.FirmaId,
                alis.SubeId,
                kalem.UrunId,
                StokHareketTipleri.AlisGirisi,
                kalem.Miktar,
                alis.AlisTarihi,
                kullaniciId,
                gram,
                hasGram,
                $"Alış {alis.AlisNo}",
                StokHareketKaynakTipleri.Alis,
                alis.Id,
                urunAktifMi: urun.AktifMi,
                ayarId: urun.AyarId);
            await StokHareketUygulaKapsamAsync(kapsam, hareket, stokOnbellek, ct);
        }

        await AlisBelgeCariYazAsync(kapsam, alis, kullaniciId, iptalMi: false, ct);

        var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
        var kasaOnbellek = await KasalarıKilitleAsync(kapsam, alis.FirmaId, kasaIds, ct);

        foreach (var odeme in odemeler)
        {
            if (!string.Equals(odeme.ParaBirimi, alis.ParaBirimi, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Ödeme para birimi alış para birimi ile aynı olmalıdır.");
            }

            var kasaTip = alis.CariId is > 0
                ? KasaHareketTipleri.Odeme
                : KasaHareketTipleri.KasaCikisi;
            var kasaHareket = KasaHareket.Olustur(
                alis.FirmaId,
                alis.SubeId,
                odeme.KasaId,
                kasaTip,
                odeme.Tutar,
                odeme.ParaBirimi,
                alis.AlisTarihi,
                kullaniciId,
                alis.CariId,
                $"Alış {alis.AlisNo}",
                KasaHareketKaynakTipleri.Alis,
                alis.Id);
            await KasaHareketUygulaKapsamAsync(kapsam, kasaHareket, kasaOnbellek, ct);
        }
    }

    private static async Task AlisBelgeCariYazAsync(
        IFirmaDbIslemKapsami kapsam,
        Alis alis,
        int kullaniciId,
        bool iptalMi,
        CancellationToken ct)
    {
        if (alis.CariId is not > 0 || alis.GenelToplam <= 0)
        {
            return;
        }

        var (tip, borc, alacak) = iptalMi
            ? CariBelgeKurallari.AlisBelgeIptalHareketi(alis.GenelToplam)
            : CariBelgeKurallari.AlisBelgeHareketi(alis.GenelToplam);

        var hareket = CariHareket.Olustur(
            alis.FirmaId,
            alis.SubeId,
            alis.CariId.Value,
            iptalMi ? DateTime.UtcNow : alis.AlisTarihi,
            tip,
            borc,
            alacak,
            kullaniciId,
            iptalMi ? $"Alış iptal {alis.AlisNo}" : $"Alış {alis.AlisNo}",
            CariBelgeKurallari.KaynakAlis,
            alis.Id);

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
                throw new InvalidOperationException("Şubede stok kaydı yok; alış iptali (stok çıkışı) yapılamaz.");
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
            throw new InvalidOperationException("Kasa şube bilgisi alış şubesi ile uyuşmuyor.");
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
