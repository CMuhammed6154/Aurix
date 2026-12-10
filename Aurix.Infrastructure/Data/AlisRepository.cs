using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Infrastructure.Muhasebe;

namespace Aurix.Infrastructure.Data;

public sealed class AlisRepository : FirmaDbRepositoryTemeli, IAlisRepository
{
    private const string IslemAlisOlustur = FirmaDbKritikIslemler.Alis;
    private const string IslemAlisGuncelle = "AlisGuncelle";
    private const string IslemAlisTamamla = "AlisTamamla";
    private const string IslemAlisIptal = "AlisIptal";

    private readonly IKurRepository _kurRepository;

    public AlisRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi,
        IKurRepository kurRepository)
        : base(baglantiFabrikasi, transactionServisi)
    {
        _kurRepository = kurRepository;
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
                   s."GenelToplam", s."ParaBirimi", s."Durum", s."OlusturanKullaniciId",
                   s."AlisTuru", s."HurdaSahibiAdi"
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
                   s."OlusturmaTarihi", s."GuncellemeTarihi",
                   s."AlisTuru", s."HurdaSahibiAdi", s."HurdaSahibiKimlikNo", s."HurdaSahibiTelefon"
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
            SELECT k."Id", k."UrunId", u."UrunNo", u."UrunAdi",
                   k."Miktar", k."Gram", k."HasGram", k."BirimFiyat",
                   k."IndirimTutari", k."KdvOrani", k."IscilikTutari",
                   k."TasMaliyeti", k."DigerMaliyet", k."SatirToplami", k."SiraNo",
                   k."AyarId", a."Ad" AS "AyarAdi", k."Milyem", k."BrutGram", k."TasGram",
                   k."FireMiktari", k."AltinKuru", k."DovizKuru"
            FROM "AlisKalem" k
            INNER JOIN "Alis" s ON s."Id" = k."AlisId"
            INNER JOIN "Urun" u ON u."Id" = k."UrunId"
            LEFT JOIN "Ayar" a ON a."Id" = k."AyarId"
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
                   o."Tutar", o."ParaBirimi", o."KasaParaBirimi", o."KasaTutari", o."KurDegeri", o."Aciklama"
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
                    await MuhasebeKuyrukYardimcisi.EkleAsync(
                        kapsam, alis.FirmaId, MuhasebeHareketTipleri.Alis, id, ct);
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
                        "HurdaSahibiAdi" = @HurdaSahibiAdi,
                        "HurdaSahibiKimlikNo" = @HurdaSahibiKimlikNo,
                        "HurdaSahibiTelefon" = @HurdaSahibiTelefon,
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
                await MuhasebeKuyrukYardimcisi.EkleAsync(
                    kapsam, firmaId, MuhasebeHareketTipleri.Alis, alisId, ct);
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
                var urunler = await SatisAlisOrtakYardimcisi.UrunOzetleriniYukleAsync(kapsam, firmaId, urunIds, ct);
                var stokOnbellek = await SatisAlisOrtakYardimcisi.StoklariKilitleAsync(
                    kapsam, firmaId, alis.SubeId, urunIds, ct);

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
                    await SatisAlisOrtakYardimcisi.StokHareketUygulaKapsamAsync(
                        kapsam, hareket, stokOnbellek, ct, "Şubede stok kaydı yok; alış iptali (stok çıkışı) yapılamaz.");
                }

                var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
                var kasaOnbellek = await SatisAlisOrtakYardimcisi.KasalariKilitleAsync(kapsam, firmaId, kasaIds, ct);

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
                        odeme.KasaTutari,
                        odeme.KasaParaBirimi,
                        DateTime.UtcNow,
                        kullaniciId,
                        alis.CariId,
                        $"Alış iptal {alis.AlisNo}",
                        KasaHareketKaynakTipleri.Alis,
                        alis.Id);
                    await SatisAlisOrtakYardimcisi.KasaHareketUygulaKapsamAsync(
                        kapsam, kasaHareket, kasaOnbellek, ct,
                        "Kasa şube bilgisi alış şubesi ile uyuşmuyor.", cariEtkiTutari: odeme.Tutar);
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

    /// <summary>
    /// Alış para biriminde bir satır tutarını TRY'ye çevirir (kur null ise zaten TRY'dir).
    /// Yabancı → TRY dönüşümünde <see cref="KurKurallari.ParaBirimiCevir"/> ile aynı kural
    /// (alış kuru) kullanılır; sıfır/negatif tutarlarda doğrudan 0 döner.
    /// </summary>
    private static decimal TryCevir(decimal tutar, string kaynakParaBirimi, decimal? yabanciAlisKuru)
    {
        if (tutar <= 0)
        {
            return 0;
        }

        if (yabanciAlisKuru is null)
        {
            return AlisKurallari.Yuvarla(tutar);
        }

        var (sonuc, _) = KurKurallari.ParaBirimiCevir(
            tutar, kaynakParaBirimi, KasaParaBirimleri.Try, yabanciAlisKuru.Value, yabanciAlisKuru.Value);
        return sonuc;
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
                "AlisTuru", "HurdaSahibiAdi", "HurdaSahibiKimlikNo", "HurdaSahibiTelefon",
                "OlusturanKullaniciId", "OlusturmaTarihi"
            )
            VALUES
            (
                @FirmaId, @SubeId, @AlisNo, @CariId, @AlisTarihi,
                @AraToplam, @IndirimTutari, @GenelToplam, @ParaBirimi,
                @Aciklama, @Durum, @AktifMi,
                @AlisTuru, @HurdaSahibiAdi, @HurdaSahibiKimlikNo, @HurdaSahibiTelefon,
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
                    "BirimFiyat", "IndirimTutari", "KdvOrani", "IscilikTutari",
                    "TasMaliyeti", "DigerMaliyet", "SatirToplami", "SiraNo",
                    "AyarId", "Milyem", "BrutGram", "TasGram", "FireMiktari", "AltinKuru", "DovizKuru"
                )
                VALUES
                (
                    @AlisId, @UrunId, @Miktar, @Gram, @HasGram,
                    @BirimFiyat, @IndirimTutari, @KdvOrani, @IscilikTutari,
                    @TasMaliyeti, @DigerMaliyet, @SatirToplami, @SiraNo,
                    @AyarId, @Milyem, @BrutGram, @TasGram, @FireMiktari, @AltinKuru, @DovizKuru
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
                ("AlisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi",
                 "KasaParaBirimi", "KasaTutari", "KurDegeri", "Aciklama")
                VALUES
                (@AlisId, @OdemeTipi, @KasaId, @Tutar, @ParaBirimi,
                 @KasaParaBirimi, @KasaTutari, @KurDegeri, @Aciklama)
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
                   "BirimFiyat", "IndirimTutari", "KdvOrani", "IscilikTutari",
                   "TasMaliyeti", "DigerMaliyet", "SatirToplami", "SiraNo",
                   "AyarId", "Milyem", "BrutGram", "TasGram", "FireMiktari", "AltinKuru", "DovizKuru"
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
            SELECT "Id", "AlisId", "OdemeTipi", "KasaId", "Tutar", "ParaBirimi",
                   "KasaParaBirimi", "KasaTutari", "KurDegeri", "Aciklama"
            FROM "AlisOdeme" WHERE "AlisId" = @alisId ORDER BY "Id"
            """,
            new { alisId },
            ct);
        return liste.ToList();
    }

    private async Task StokVeKasaUygulaAsync(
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
        var urunler = await SatisAlisOrtakYardimcisi.UrunOzetleriniYukleAsync(kapsam, alis.FirmaId, urunIds, ct);
        var stokOnbellek = await SatisAlisOrtakYardimcisi.StoklariKilitleAsync(
            kapsam, alis.FirmaId, alis.SubeId, urunIds, ct);

        // Dövizli alışta TRY'ye çevrim için işlem anındaki kur bir kez alınır (C-18 madde 13).
        decimal? kurDegeriTry = null;
        if (!string.Equals(alis.ParaBirimi, KasaParaBirimleri.Try, StringComparison.Ordinal))
        {
            var kur = await _kurRepository.GuncelGetirAsync(
                alis.FirmaId, alis.ParaBirimi, KurTurleri.Doviz, alis.AlisTarihi, ct);
            if (kur is null)
            {
                throw new InvalidOperationException(
                    $"{alis.ParaBirimi} için geçerli bir kur bulunamadı; stok maliyeti hesaplanamıyor.");
            }

            kurDegeriTry = kur.Alis;
        }

        foreach (var kalem in kalemler)
        {
            if (!urunler.TryGetValue(kalem.UrunId, out var urun))
            {
                throw new InvalidOperationException($"Ürün bulunamadı (Id={kalem.UrunId}).");
            }

            var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
                kalem.Miktar, kalem.Gram, kalem.HasGram, urun.Gram, urun.HasGram);

            // Has/altın maliyeti = BirimFiyat (bu veri modelinde kuyumcu alışında mal bedeli has/altın
            // değerini taşır); taş/diğer ayrı bileşenlerdir. Hepsi satır toplamı (miktar×birim) TRY.
            var hasMaliyetiTry = TryCevir(kalem.Miktar * kalem.BirimFiyat, alis.ParaBirimi, kurDegeriTry);
            var iscilikMaliyetiTry = TryCevir(kalem.Miktar * kalem.IscilikTutari, alis.ParaBirimi, kurDegeriTry);
            var tasMaliyetiTry = TryCevir(kalem.Miktar * kalem.TasMaliyeti, alis.ParaBirimi, kurDegeriTry);
            var digerMaliyetTry = TryCevir(kalem.Miktar * kalem.DigerMaliyet, alis.ParaBirimi, kurDegeriTry);
            var (birimMaliyet, _) = StokMaliyetKurallari.GirisMaliyetiHesapla(
                kalem.Miktar, hasMaliyetiTry, iscilikMaliyetiTry, tasMaliyetiTry, digerMaliyetTry);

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
                ayarId: urun.AyarId,
                birimMaliyet: birimMaliyet,
                hasMaliyeti: hasMaliyetiTry,
                iscilikMaliyeti: iscilikMaliyetiTry,
                tasMaliyeti: tasMaliyetiTry,
                digerMaliyet: digerMaliyetTry,
                kurDegeri: kurDegeriTry);
            await SatisAlisOrtakYardimcisi.StokHareketUygulaKapsamAsync(
                kapsam, hareket, stokOnbellek, ct, "Şubede stok kaydı yok; alış iptali (stok çıkışı) yapılamaz.");
        }

        await AlisBelgeCariYazAsync(kapsam, alis, kullaniciId, iptalMi: false, ct);

        var kasaIds = odemeler.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
        var kasaOnbellek = await SatisAlisOrtakYardimcisi.KasalariKilitleAsync(kapsam, alis.FirmaId, kasaIds, ct);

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
                odeme.KasaTutari,
                odeme.KasaParaBirimi,
                alis.AlisTarihi,
                kullaniciId,
                alis.CariId,
                $"Alış {alis.AlisNo}",
                KasaHareketKaynakTipleri.Alis,
                alis.Id);
            // Cari her zaman alış para biriminde (odeme.Tutar) etkilenir; kasa hareketi kendi para biriminde (odeme.KasaTutari).
            await SatisAlisOrtakYardimcisi.KasaHareketUygulaKapsamAsync(
                kapsam, kasaHareket, kasaOnbellek, ct,
                "Kasa şube bilgisi alış şubesi ile uyuşmuyor.", cariEtkiTutari: odeme.Tutar);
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

}
