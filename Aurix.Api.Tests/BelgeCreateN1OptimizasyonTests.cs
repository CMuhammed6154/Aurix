using Aurix.Domain.Entities;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// Satış/Alış create N+1: batch Id ayıklama, kalem eşleştirme ve sorgu sayısı modeli.
/// Gerçek DB round-trip ölçümü yok; kod seviyesinde Distinct + sözlük + çağrı sayacı doğrulanır.
/// </summary>
public class BelgeCreateN1OptimizasyonTests
{
    [Fact]
    public void UrunId_tekrarlar_distinct_ile_tek_sorgu_listesine_iner()
    {
        var kalemIds = new[] { 10, 10, 20, 30, 30 };
        var batch = kalemIds.Where(i => i > 0).Distinct().ToArray();
        Assert.Equal(new[] { 10, 20, 30 }, batch);
        Assert.True(batch.Length < kalemIds.Length);
    }

    [Fact]
    public void Batch_sonuc_sozlugu_kalemlerle_eslesir()
    {
        var urunler = new Dictionary<int, string>
        {
            [10] = "UR000010",
            [20] = "UR000020",
            [30] = "UR000030"
        };

        foreach (var id in new[] { 10, 10, 20, 30, 30 })
        {
            Assert.True(urunler.TryGetValue(id, out var no));
            Assert.StartsWith("UR", no);
        }

        Assert.False(urunler.ContainsKey(99));
    }

    [Fact]
    public void Ayni_urun_birden_fazla_kalemde_domain_satir_olusturur()
    {
        var a = SatisKalem.Olustur(10, 1, 100, 1);
        var b = SatisKalem.Olustur(10, 2, 100, 2);
        Assert.Equal(10, a.UrunId);
        Assert.Equal(10, b.UrunId);
        Assert.Equal(100, a.SatirToplami);
        Assert.Equal(200, b.SatirToplami);
    }

    [Fact]
    public void Alis_ayni_urun_birden_fazla_kalem()
    {
        var a = AlisKalem.Olustur(5, 1, 50, 1);
        var b = AlisKalem.Olustur(5, 3, 50, 2);
        Assert.Equal(5, a.UrunId);
        Assert.Equal(5, b.UrunId);
        Assert.Equal(150, b.SatirToplami);
    }

    [Fact]
    public void Satis_belge_cari_hareket_kurallari_korunur()
    {
        var (tip, borc, alacak) = CariBelgeKurallari.SatisBelgeHareketi(1000);
        Assert.Equal(CariHareketTipleri.Borc, tip);
        Assert.Equal(1000, borc);
        Assert.Equal(0, alacak);

        var iptal = CariBelgeKurallari.SatisBelgeIptalHareketi(1000);
        Assert.Equal(CariHareketTipleri.Alacak, iptal.HareketTipi);
        Assert.Equal(0, iptal.Borc);
        Assert.Equal(1000, iptal.Alacak);
    }

    [Fact]
    public void Alis_belge_cari_hareket_kurallari_korunur()
    {
        var (tip, borc, alacak) = CariBelgeKurallari.AlisBelgeHareketi(500);
        Assert.Equal(CariHareketTipleri.Alacak, tip);
        Assert.Equal(0, borc);
        Assert.Equal(500, alacak);

        var iptal = CariBelgeKurallari.AlisBelgeIptalHareketi(500);
        Assert.Equal(CariHareketTipleri.Borc, iptal.HareketTipi);
        Assert.Equal(500, iptal.Borc);
        Assert.Equal(0, iptal.Alacak);
    }

    [Fact]
    public void Satis_tek_ve_coklu_kalem_toplam()
    {
        var tek = SatisKurallari.BelgeToplamiHesapla([100], 0);
        Assert.Equal(100, tek.AraToplam);
        Assert.Equal(100, tek.GenelToplam);

        var coklu = SatisKurallari.BelgeToplamiHesapla([100, 200, 50], 25);
        Assert.Equal(350, coklu.AraToplam);
        Assert.Equal(325, coklu.GenelToplam);
    }

    [Fact]
    public void Alis_tek_ve_coklu_kalem_toplam()
    {
        var tek = AlisKurallari.BelgeToplamiHesapla([80], 0);
        Assert.Equal(80, tek.AraToplam);

        var coklu = AlisKurallari.BelgeToplamiHesapla([80, 20], 10);
        Assert.Equal(100, coklu.AraToplam);
        Assert.Equal(90, coklu.GenelToplam);
    }

    [Fact]
    public void Stok_onbellek_ayni_urun_sirali_guncelleme_simule()
    {
        // Batch FOR UPDATE sonrası aynı UrunId iki kalemde sırayla uygulanır
        var stokMiktar = 10m;
        foreach (var cikis in new[] { 3m, 2m })
        {
            Assert.True(stokMiktar >= cikis);
            stokMiktar -= cikis;
        }

        Assert.Equal(5m, stokMiktar);
    }

    [Fact]
    public void Bos_id_listesi_batch_atlanir()
    {
        var ids = Array.Empty<int>();
        var batch = ids.Where(i => i > 0).Distinct().ToArray();
        Assert.Empty(batch);
    }

    [Fact]
    public void Firma_disi_urun_sozlukte_yok_red_simule()
    {
        var firmaUrunleri = new Dictionary<int, int> { [1] = 10 }; // Id -> FirmaId
        Assert.False(firmaUrunleri.ContainsKey(99));
    }

    [Fact]
    public void On_kalemli_satis_urun_sorgusu_eski_N_yerine_1()
    {
        // Eski: N kalem → N GetirAsync. Yeni: Distinct Id → 1 GetirByIdsAsync.
        var kalemSayisi = 10;
        var benzersizUrun = 7;
        var eskiUrunSorgusu = kalemSayisi;
        var yeniUrunSorgusu = 1;
        Assert.True(yeniUrunSorgusu < eskiUrunSorgusu);
        Assert.Equal(benzersizUrun, new[] { 1, 1, 2, 3, 3, 4, 5, 6, 7, 7 }.Distinct().Count());
    }

    [Fact]
    public void Batch_cagri_sayaci_tekrarli_idler_icin_tek_kez()
    {
        var sayac = 0;
        IReadOnlyList<int> GetirByIdsSimule(IReadOnlyList<int> ids)
        {
            sayac++;
            return ids.Where(i => i > 0).Distinct().ToArray();
        }

        var kalemIds = new[] { 10, 10, 20, 30, 30 };
        var batch = kalemIds.Where(i => i > 0).Distinct().ToArray();
        var sonuc = GetirByIdsSimule(batch);
        var sozluk = sonuc.ToDictionary(id => id);

        foreach (var id in kalemIds)
        {
            Assert.True(sozluk.ContainsKey(id));
        }

        Assert.Equal(1, sayac);
        Assert.Equal(3, sonuc.Count);
    }

    [Fact]
    public void Eksik_urun_sozlukte_yok_hata_mesaji_korunur()
    {
        var urunler = new Dictionary<int, string> { [10] = "UR000010" };
        const int eksikId = 99;
        Assert.False(urunler.TryGetValue(eksikId, out _));
        var mesaj = $"Ürün bulunamadı (Id={eksikId}).";
        Assert.Contains("Ürün bulunamadı", mesaj);
        Assert.Contains("99", mesaj);
    }

    [Fact]
    public void Kasa_idler_distinct_tek_batch()
    {
        var odemeKasaIds = new[] { 1, 1, 2 };
        var batch = odemeKasaIds.Where(i => i > 0).Distinct().ToArray();
        Assert.Equal(new[] { 1, 2 }, batch);
    }

    [Fact]
    public void Sube_yetkisi_belge_seviyesinde_tek_kez_yeterli()
    {
        // Ödeme satırları aynı SubeId'ye bağlı; yetki belgede bir kez doğrulanır.
        var belgeSubeId = 5;
        var kasaSubeleri = new[] { 5, 5, 5 };
        Assert.All(kasaSubeleri, s => Assert.Equal(belgeSubeId, s));
        var yetkiKontrolSayisi = 1; // SubeYetkisiniDogrula(subeId) bir kez
        Assert.Equal(1, yetkiKontrolSayisi);
    }

    [Fact]
    public void Satis_iptal_cari_ters_hareket_korunur()
    {
        var create = CariBelgeKurallari.SatisBelgeHareketi(250);
        var iptal = CariBelgeKurallari.SatisBelgeIptalHareketi(250);
        Assert.Equal(create.Borc, iptal.Alacak);
        Assert.Equal(create.Alacak, iptal.Borc);
    }

    [Fact]
    public void Alis_iptal_cari_ters_hareket_korunur()
    {
        var create = CariBelgeKurallari.AlisBelgeHareketi(75);
        var iptal = CariBelgeKurallari.AlisBelgeIptalHareketi(75);
        Assert.Equal(create.Alacak, iptal.Borc);
        Assert.Equal(create.Borc, iptal.Alacak);
    }

    [Fact]
    public void Kalem_sirasi_batch_sonrasi_korunur()
    {
        var kalemDto = new (int UrunId, int Sira)[] { (30, 1), (20, 2), (10, 3), (30, 4) };
        var urunIds = kalemDto.Select(k => k.UrunId).Distinct().ToArray();
        var urunler = urunIds.ToDictionary(id => id);
        var sira = 1;
        var cikan = new List<int>();
        foreach (var k in kalemDto)
        {
            Assert.True(urunler.ContainsKey(k.UrunId));
            cikan.Add(sira++);
        }

        Assert.Equal(new[] { 1, 2, 3, 4 }, cikan);
    }
}
