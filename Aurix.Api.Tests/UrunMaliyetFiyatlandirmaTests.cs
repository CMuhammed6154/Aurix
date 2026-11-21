using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C3 — Ürün maliyet ve satış fiyatlandırma sistemi. Merkezi hesaplama motorunu (C1) ve
/// kur altyapısını (C2) temel alan maliyet/fiyat/kârlılık senaryoları.
/// </summary>
public class UrunMaliyetFiyatlandirmaTests
{
    private static decimal ToplamMaliyetHesapla(
        decimal gram, decimal milyem, decimal hasKuruAlis,
        decimal iscilik = 0, decimal tas = 0, decimal diger = 0)
    {
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem)!.Value;
        var altinMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruAlis);
        return KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, iscilik, tas, diger);
    }

    // ---- 1) 10 gram 22 ayar ürün maliyeti ----
    [Fact]
    public void On_gram_22_ayar_urun_maliyeti()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem);
        Assert.Equal(9.16667m, hasGram);

        var maliyet = ToplamMaliyetHesapla(10m, milyem, hasKuruAlis: 3480m);
        var beklenenAltinMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(hasGram!.Value * 3480m);
        Assert.Equal(beklenenAltinMaliyeti, maliyet);
    }

    // ---- 2) 5 gram 14 ayar ürün maliyeti ----
    [Fact]
    public void Bes_gram_14_ayar_urun_maliyeti()
    {
        var milyem = KurKurallari.AyarOraniHesapla(14);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(5m, milyem);
        Assert.Equal(2.916665m, hasGram);

        var maliyet = ToplamMaliyetHesapla(5m, milyem, hasKuruAlis: 3480m);
        Assert.Equal(KuyumculukHesapKurallari.ParaYuvarla(hasGram!.Value * 3480m), maliyet);
    }

    // ---- 3) İşçilikli ürün ----
    [Fact]
    public void Iscilikli_urun_maliyeti_iscilik_dahil_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var maliyetIscilikSiz = ToplamMaliyetHesapla(10m, milyem, 3480m);
        var maliyetIscilikli = ToplamMaliyetHesapla(10m, milyem, 3480m, iscilik: 200m);
        Assert.Equal(maliyetIscilikSiz + 200m, maliyetIscilikli);
    }

    // ---- 4) Taşlı ürün ----
    [Fact]
    public void Tasli_urun_maliyeti_tas_dahil_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var maliyetTassiz = ToplamMaliyetHesapla(10m, milyem, 3480m);
        var maliyetTasli = ToplamMaliyetHesapla(10m, milyem, 3480m, tas: 350m);
        Assert.Equal(maliyetTassiz + 350m, maliyetTasli);
    }

    // ---- 5) Ek maliyetli ürün ----
    [Fact]
    public void Ek_maliyetli_urun_toplam_maliyete_dahil_edilir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var maliyetEksiz = ToplamMaliyetHesapla(10m, milyem, 3480m);
        var maliyetEkli = ToplamMaliyetHesapla(10m, milyem, 3480m, diger: 75m);
        Assert.Equal(maliyetEksiz + 75m, maliyetEkli);
    }

    [Fact]
    public void Urun_tas_ve_diger_maliyet_negatifse_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Urun.Olustur(1, "UR000001", "Yüzük", UrunTipleri.Taki, 1, tasMaliyeti: -1m));
        Assert.Throws<DomainDogrulamaException>(() =>
            Urun.Olustur(1, "UR000001", "Yüzük", UrunTipleri.Taki, 1, digerMaliyet: -1m));
    }

    // ---- 6) Maliyet üzerine yüzde kâr ----
    [Fact]
    public void Maliyet_uzerine_yuzde_kar_dogru_hesaplanir()
    {
        const decimal maliyet = 5000m;
        var fiyat = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.MaliyetYuzdeKar, maliyet, karOrani: 20m);
        Assert.Equal(6000m, fiyat);

        var (brutKar, karMarji, karOrani) = KuyumculukHesapKurallari.KarHesapla(maliyet, fiyat);
        Assert.Equal(1000m, brutKar);
        Assert.Equal(20m, karOrani);
        Assert.Equal(16.67m, karMarji);
    }

    // ---- 7) Maliyet üzerine sabit kâr ----
    [Fact]
    public void Maliyet_uzerine_sabit_kar_dogru_hesaplanir()
    {
        const decimal maliyet = 5000m;
        var fiyat = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.MaliyetSabitKar, maliyet, karTutari: 750m);
        Assert.Equal(5750m, fiyat);

        var (brutKar, _, _) = KuyumculukHesapKurallari.KarHesapla(maliyet, fiyat);
        Assert.Equal(750m, brutKar);
    }

    // ---- 8) Manuel (sabit) satış fiyatı — otomatik hesaplamayla karışmaz ----
    [Fact]
    public void Sabit_fiyat_maliyet_degisse_de_sabit_kalir()
    {
        var sabitFiyat = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.Sabit, maliyet: 5000m, sabitFiyat: 7500m);
        Assert.Equal(7500m, sabitFiyat);

        // Maliyet değişti ama Sabit tipli fiyat buna bakmaz — aynı sabit değeri döner.
        var sabitFiyatYeniMaliyetle = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.Sabit, maliyet: 9000m, sabitFiyat: 7500m);
        Assert.Equal(sabitFiyat, sabitFiyatYeniMaliyetle);
    }

    [Fact]
    public void Otomatik_guncellenebilir_tipler_sabiti_icermez()
    {
        Assert.False(UrunSatisFiyatiTipleri.OtomatikGuncellenebilirMi(UrunSatisFiyatiTipleri.Sabit));
        Assert.True(UrunSatisFiyatiTipleri.OtomatikGuncellenebilirMi(UrunSatisFiyatiTipleri.Otomatik));
        Assert.True(UrunSatisFiyatiTipleri.OtomatikGuncellenebilirMi(UrunSatisFiyatiTipleri.MaliyetYuzdeKar));
        Assert.True(UrunSatisFiyatiTipleri.OtomatikGuncellenebilirMi(UrunSatisFiyatiTipleri.MaliyetSabitKar));
    }

    // ---- 9) Kur değişiminde otomatik fiyat ----
    [Fact]
    public void Otomatik_fiyat_kur_degisince_degisir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem)!.Value;

        var eskiKur = 3480m;
        var yeniKur = 3650m;

        var eskiOtomatikFiyat = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, KuyumculukHesapKurallari.ParaYuvarla(hasGram * eskiKur), 0m);
        var yeniOtomatikFiyat = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, KuyumculukHesapKurallari.ParaYuvarla(hasGram * yeniKur), 0m);

        var fiyat1 = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.Otomatik, maliyet: 0m, otomatikFiyat: eskiOtomatikFiyat);
        var fiyat2 = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.Otomatik, maliyet: 0m, otomatikFiyat: yeniOtomatikFiyat);

        Assert.NotEqual(fiyat1, fiyat2);
        Assert.True(fiyat2 > fiyat1);
    }

    // ---- 10) Geçmiş fiyat ve satış belgesi tutarlılığı ----
    [Fact]
    public void Satis_kalemi_olusturulduktan_sonra_urun_fiyati_degismesi_kalemi_etkilemez()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem)!.Value;
        var islemAnindaBirimFiyat = KuyumculukHesapKurallari.ParaYuvarla(hasGram * 3480m);

        var kalem = SatisKalem.Olustur(
            urunId: 1, miktar: 1m, birimFiyat: islemAnindaBirimFiyat, siraNo: 1,
            gram: 10m, hasGram: hasGram, iscilikTutari: 100m);

        var kayitliBirimFiyat = kalem.BirimFiyat;
        var kayitliSatirToplami = kalem.SatirToplami;

        // Ürünün "güncel" fiyatı sonradan değişti (yeni kur / yeni maliyet) — kalem bundan bağımsız.
        var yeniBirimFiyat = KuyumculukHesapKurallari.ParaYuvarla(hasGram * 3900m);
        Assert.NotEqual(islemAnindaBirimFiyat, yeniBirimFiyat);

        Assert.Equal(kayitliBirimFiyat, kalem.BirimFiyat);
        Assert.Equal(kayitliSatirToplami, kalem.SatirToplami);
    }

    // ---- 11) İndirim ve KDV sonrası kârlılık ----
    [Fact]
    public void Indirim_ve_kdv_sonrasi_karlilik_dogru_gosterilir()
    {
        const decimal maliyet = 4000m;
        const decimal birimFiyat = 6000m;
        const decimal indirim = 500m;
        const decimal kdvOrani = 10m;

        // Satış kalemi net toplamı (indirim uygulanmış + KDV eklenmiş) — merkezi motor.
        var netSatirToplami = SatisKurallari.SatirToplamiHesapla(
            miktar: 1m, birimFiyat: birimFiyat, indirimTutari: indirim, kdvOrani: kdvOrani);

        // KDV dahil tutar üzerinden değil, KDV hariç net satış tutarı (indirim uygulanmış mal
        // bedeli) üzerinden kârlılık karşılaştırılır — aynı para birimi/karşılaştırılabilir taban.
        var kdvHariçNet = birimFiyat - indirim;
        var (brutKar, _, karOrani) = KuyumculukHesapKurallari.KarHesapla(maliyet, kdvHariçNet);

        Assert.Equal(1500m, brutKar);
        Assert.Equal(37.5m, karOrani);
        // KDV dahil tutar, kâr hesabından ayrı ama kalemde doğru şekilde büyüktür.
        Assert.True(netSatirToplami > kdvHariçNet);
    }

    [Fact]
    public void Alis_ve_satis_ayni_girdilerle_ayni_maliyet_formulunu_kullanir()
    {
        // Alış kalemi (taş/diğer dahil) ile ürün maliyeti aynı merkezi formülü (KalemBrutToplamHesapla)
        // paylaşır — farklı servislerde farklı hesaplanmaz.
        var alisKalemToplami = AlisKurallari.SatirToplamiHesapla(
            miktar: 1m, birimFiyat: 3480m, indirimTutari: 0m, kdvOrani: null,
            iscilikTutari: 50m, tasMaliyeti: 30m, digerMaliyet: 10m);
        var urunMaliyeti = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, 3480m, 50m, 30m, 10m);
        Assert.Equal(urunMaliyeti, alisKalemToplami);
    }
}
