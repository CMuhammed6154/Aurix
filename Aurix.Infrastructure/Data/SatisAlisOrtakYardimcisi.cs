using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Infrastructure.Data;

/// <summary>
/// Satış ve Alış repository'lerinde birebir aynı şekilde yazılmış stok/kasa hareket uygulama
/// yardımcıları (C-8 denetiminde tespit edilen en büyük kod tekrarı). Metotlar domain-agnostiktir;
/// tek fark olan hata mesajı metinleri çağıran repository tarafından parametre olarak verilir.
/// </summary>
internal static class SatisAlisOrtakYardimcisi
{
    internal sealed class UrunOzet
    {
        public int Id { get; set; }
        public int? AyarId { get; set; }
        public bool AktifMi { get; set; }
        public decimal? Gram { get; set; }
        public decimal? HasGram { get; set; }
    }

    internal static async Task<Dictionary<int, UrunOzet>> UrunOzetleriniYukleAsync(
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

    internal static async Task<Dictionary<int, Stok>> StoklariKilitleAsync(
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
                   "Miktar", "Gram", "HasGram", "BirimMaliyet", "AktifMi",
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

    internal static async Task<Dictionary<int, Kasa>> KasalariKilitleAsync(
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

    internal static async Task StokHareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam,
        StokHareket hareket,
        Dictionary<int, Stok> stokOnbellek,
        CancellationToken ct,
        string stokYokHatasi)
    {
        stokOnbellek.TryGetValue(hareket.UrunId, out var stok);

        decimal onceki;
        decimal? uygulananBirimMaliyet;
        if (stok is null)
        {
            if (StokHareketTipleri.BakiyeAzaltirMi(hareket.HareketTipi))
            {
                throw new InvalidOperationException(stokYokHatasi);
            }

            onceki = 0;
            stok = Stok.Olustur(
                hareket.FirmaId, hareket.SubeId, hareket.UrunId, hareket.OlusturanKullaniciId,
                0, null, null, true);
            uygulananBirimMaliyet = stok.MaliyetliHareketUygula(
                hareket.HareketTipi, hareket.Miktar, hareket.Gram, hareket.HasGram,
                hareket.BirimMaliyet, hareket.OlusturanKullaniciId);
            stok.Id = await kapsam.SkalerAsync<int>(
                """
                INSERT INTO "Stok"
                ("FirmaId","SubeId","UrunId","Miktar","Gram","HasGram","BirimMaliyet","AktifMi",
                 "OlusturanKullaniciId","OlusturmaTarihi","GuncelleyenKullaniciId","GuncellemeTarihi")
                VALUES
                (@FirmaId,@SubeId,@UrunId,@Miktar,@Gram,@HasGram,@BirimMaliyet,@AktifMi,
                 @OlusturanKullaniciId,@OlusturmaTarihi,@GuncelleyenKullaniciId,@GuncellemeTarihi)
                RETURNING "Id"
                """,
                stok, ct);
        }
        else
        {
            onceki = stok.Miktar;
            uygulananBirimMaliyet = stok.MaliyetliHareketUygula(
                hareket.HareketTipi, hareket.Miktar, hareket.Gram, hareket.HasGram,
                hareket.BirimMaliyet, hareket.OlusturanKullaniciId);
            await kapsam.YurutAsync(
                """
                UPDATE "Stok" SET
                    "Miktar" = @Miktar, "Gram" = @Gram, "HasGram" = @HasGram,
                    "BirimMaliyet" = @BirimMaliyet,
                    "GuncelleyenKullaniciId" = @GuncelleyenKullaniciId,
                    "GuncellemeTarihi" = @GuncellemeTarihi
                WHERE "Id" = @Id AND "FirmaId" = @FirmaId
                """,
                stok, ct);
        }

        stokOnbellek[hareket.UrunId] = stok;
        hareket.BakiyeAnliklariniAta(onceki, stok.Miktar);
        hareket.MaliyetSonucunuAta(uygulananBirimMaliyet);
        hareket.Id = await kapsam.SkalerAsync<int>(
            """
            INSERT INTO "StokHareket"
            ("FirmaId","SubeId","UrunId","HareketTipi","Miktar","Gram","HasGram","AyarId",
             "OncekiStok","SonrakiStok","IlgiliHareketId","HareketTarihi","Aciklama",
             "KaynakTipi","KaynakId","OlusturanKullaniciId","OlusturmaTarihi",
             "BirimMaliyet","ToplamMaliyet","HasMaliyeti","IscilikMaliyeti","TasMaliyeti","DigerMaliyet","KurDegeri")
            VALUES
            (@FirmaId,@SubeId,@UrunId,@HareketTipi,@Miktar,@Gram,@HasGram,@AyarId,
             @OncekiStok,@SonrakiStok,@IlgiliHareketId,@HareketTarihi,@Aciklama,
             @KaynakTipi,@KaynakId,@OlusturanKullaniciId,@OlusturmaTarihi,
             @BirimMaliyet,@ToplamMaliyet,@HasMaliyeti,@IscilikMaliyeti,@TasMaliyeti,@DigerMaliyet,@KurDegeri)
            RETURNING "Id"
            """,
            hareket, ct);
    }

    internal static async Task KasaHareketUygulaKapsamAsync(
        IFirmaDbIslemKapsami kapsam,
        KasaHareket hareket,
        Dictionary<int, Kasa> kasaOnbellek,
        CancellationToken ct,
        string subeUyumsuzlukHatasi,
        decimal? cariEtkiTutari = null)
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
            throw new InvalidOperationException(subeUyumsuzlukHatasi);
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
            var cariTutar = cariEtkiTutari ?? hareket.Tutar;
            decimal borc = 0, alacak = 0;
            string cariTip;
            if (hareket.HareketTipi is KasaHareketTipleri.Tahsilat or KasaHareketTipleri.IadeOdeme)
            {
                cariTip = CariHareketTipleri.Tahsilat;
                alacak = cariTutar;
            }
            else
            {
                cariTip = CariHareketTipleri.Odeme;
                borc = cariTutar;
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
}
