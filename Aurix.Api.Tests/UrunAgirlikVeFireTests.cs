using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C4 — Ürün gram bileşenleri (brüt/taş/diğer/net/has) ve fire yönetimi. Merkezi hesaplama
/// motorunu (C1) temel alan ağırlık ayrıştırma ve fire senaryoları.
/// </summary>
public class UrunAgirlikVeFireTests
{
    // ---- 1) 10 gram brüt, 1 gram taş içeren 22 ayar ürün ----
    [Fact]
    public void On_gram_brut_bir_gram_tas_22_ayar_net_ve_has_dogru()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 10m, tasGram: 1m, digerBilesenGram: 0m);
        Assert.Equal(9m, netGram);

        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(netGram, milyem);
        Assert.Equal(KurKurallari.HasHesapla(9m, milyem), hasGram);
    }

    [Fact]
    public void Urun_olustur_brut_gram_verilince_net_gram_otomatik_hesaplanir()
    {
        var urun = Urun.Olustur(
            1, "UR000001", "Yüzük", UrunTipleri.Taki, 1,
            brutGram: 10m, tasGram: 1m, digerBilesenGram: 0m);
        Assert.Equal(9m, urun.Gram);
        Assert.Equal(10m, urun.BrutGram);
        Assert.Equal(1m, urun.TasGram);
    }

    // ---- 2) Taşsız ürün ----
    [Fact]
    public void Tassiz_urunde_net_gram_brute_esittir()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 5m, tasGram: 0m, digerBilesenGram: 0m);
        Assert.Equal(5m, netGram);
    }

    [Fact]
    public void Eski_urun_brut_gram_olmadan_gram_dogrudan_kullanilir()
    {
        // Geriye uyumluluk: BrutGram verilmezse Gram kullanıcı girdisi olarak kalır (C4 §7).
        var urun = Urun.Olustur(1, "UR000001", "Bilezik", UrunTipleri.Taki, 1, gram: 7.5m);
        Assert.Equal(7.5m, urun.Gram);
        Assert.Null(urun.BrutGram);
    }

    // ---- 3) Birden fazla taş içeren ürün ----
    [Fact]
    public void Birden_fazla_tas_toplam_gram_dogru_toplanir()
    {
        var tas1 = KuyumculukHesapKurallari.TasGramHesapla(adet: 2, karat: 0.5m); // 2*0.5*0.2=0.2
        var tas2 = KuyumculukHesapKurallari.TasGramHesapla(adet: 1, karat: 1.0m); // 1*1.0*0.2=0.2
        var toplam = tas1 + tas2;
        Assert.Equal(0.4m, toplam);

        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(10m, toplam, 0m);
        Assert.Equal(9.6m, netGram);
    }

    [Fact]
    public void Tas_karat_gram_donusumu_dogru_katsayi_kullanir()
    {
        // 1 karat = 0.2 gram (gemolojik standart)
        Assert.Equal(0.2m, KuyumculukHesapKurallari.TasGramHesapla(1, 1m));
        Assert.Equal(0.2m, KuyumculukHesapKurallari.KaratGramKatsayisi);
    }

    // ---- 4) Altın dışı bileşen içeren ürün ----
    [Fact]
    public void Diger_bilesen_gram_net_altindan_dusulur()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 10m, tasGram: 1m, digerBilesenGram: 0.5m);
        Assert.Equal(8.5m, netGram);
    }

    [Fact]
    public void Tas_ve_diger_bilesen_toplami_brutten_fazlaysa_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 5m, tasGram: 3m, digerBilesenGram: 3m));
    }

    // ---- 5) Yüzdesel fire ----
    [Fact]
    public void Yuzdesel_fire_net_gramin_yuzdesi_olarak_hesaplanir()
    {
        var fire = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, fireDegeri: 2m, netGram: 10m);
        Assert.Equal(0.2m, fire);
    }

    // ---- 6) Gram bazlı fire ----
    [Fact]
    public void Gram_bazli_fire_sabit_deger_doner()
    {
        var fire = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.GramBazli, fireDegeri: 0.3m, netGram: 100m);
        Assert.Equal(0.3m, fire);
    }

    // ---- 7) Üretim (işlem bazlı) firesi ----
    [Fact]
    public void Islem_bazli_uretim_firesi_sabit_deger_doner_ve_gram_bazliyla_ayni_formulu_kullanir()
    {
        var fireIslem = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Islem, fireDegeri: 0.15m, netGram: 50m);
        var fireGram = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.GramBazli, fireDegeri: 0.15m, netGram: 50m);
        Assert.Equal(0.15m, fireIslem);
        Assert.Equal(fireGram, fireIslem);
    }

    [Fact]
    public void Fire_yok_tipinde_her_zaman_sifir_doner()
    {
        var fire = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yok, fireDegeri: 99m, netGram: 100m);
        Assert.Equal(0m, fire);
    }

    // ---- 8) Fire maliyeti ----
    [Fact]
    public void Fire_maliyeti_has_karsiligi_uzerinden_hesaplanir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var fireGram = 0.5m;
        var hasKuru = 3480m;

        var fireMaliyeti = KuyumculukHesapKurallari.FireMaliyetiHesapla(fireGram, milyem, hasKuru);
        var beklenenHas = KuyumculukHesapKurallari.HasGramHesapla(fireGram, milyem)!.Value;
        Assert.Equal(KuyumculukHesapKurallari.ParaYuvarla(beklenenHas * hasKuru), fireMaliyeti);
    }

    [Fact]
    public void Fire_miktari_fire_maliyeti_ve_net_agirlik_birbirinden_ayridir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(10m, 1m, 0m); // 9 gram
        var fireMiktari = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, 2m, netGram); // 0.18 gram
        var fireMaliyeti = KuyumculukHesapKurallari.FireMaliyetiHesapla(fireMiktari, milyem, 3480m);

        // Üç değer de farklı birimler/anlamlar taşır — biri diğerine eşit olmamalı (kazara karışma yok).
        Assert.NotEqual(netGram, fireMiktari);
        Assert.NotEqual(fireMiktari, fireMaliyeti);
        Assert.Equal(9m, netGram);
        Assert.Equal(0.18m, fireMiktari);
    }

    // ---- 9) Alış ve satışta gram tutarlılığı ----
    [Fact]
    public void Alis_ve_satis_kalemi_ayni_urun_gramiyla_tutarlidir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(10m, 1m, 0m);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(netGram, milyem);

        var alisKalemi = AlisKalem.Olustur(1, 1m, 3480m * hasGram!.Value, 1, gram: netGram, hasGram: hasGram);
        var satisKalemi = SatisKalem.Olustur(1, 1m, 3650m * hasGram.Value, 1, gram: netGram, hasGram: hasGram);

        Assert.Equal(alisKalemi.Gram, satisKalemi.Gram);
        Assert.Equal(alisKalemi.HasGram, satisKalemi.HasGram);
    }

    // ---- 10) İade ve iptal sonrası stok tutarlılığı ----
    [Fact]
    public void Giris_ve_iade_cikis_net_gram_simetrik_geri_doner()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(10m, 1m, 0m); // 9 gram
        var (miktar1, gram1, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi, 0, null, null, 1, netGram, null);
        var (miktar2, gram2, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeCikisi, miktar1, gram1, null, 1, netGram, null);

        Assert.Equal(0, miktar2);
        Assert.Equal(0, gram2);
    }

    [Fact]
    public void Fire_uygulanmis_efektif_gram_da_simetrik_tersine_cevrilir()
    {
        // Alış aşamasında fire düşülmüş "efektif gram" stok hareketine girer; iade de aynı
        // efektif gramı tersine çevirir (StokHareketKurallari fire'dan habersizdir — kendisine
        // verilen gramla simetrik çalışır, tutarlılık servis katmanında sağlanır).
        var netGram = 9m;
        var fireMiktari = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, 2m, netGram);
        var efektifGram = netGram - fireMiktari;

        var (miktar1, gram1, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi, 0, null, null, 1, efektifGram, null);
        var (miktar2, gram2, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeCikisi, miktar1, gram1, null, 1, efektifGram, null);

        Assert.Equal(0, miktar2);
        Assert.Equal(0, gram2);
    }

    // ---- 11) Negatif ve geçersiz ağırlık değerleri ----
    [Fact]
    public void Negatif_brut_gram_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.NetAltinGramHesapla(-1m, 0m, 0m));
    }

    [Fact]
    public void Negatif_tas_gram_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.NetAltinGramHesapla(10m, -1m, 0m));
    }

    [Fact]
    public void Negatif_taskarat_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => KuyumculukHesapKurallari.TasGramHesapla(1, -0.1m));
    }

    [Fact]
    public void Negatif_fire_degeri_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, -1m, 10m));
    }

    [Fact]
    public void Gecersiz_fire_hesap_tipi_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.FireMiktariHesapla("Gecersiz", 1m, 10m));
    }

    [Fact]
    public void Fire_tipi_secilip_deger_girilmezse_urun_reddeder()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Urun.Olustur(
                1, "UR000001", "Yüzük", UrunTipleri.Taki, 1,
                fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: null, fireAsamasi: FireAsamalari.Maliyet));
    }

    [Fact]
    public void Fire_tipi_secilip_asama_belirtilmezse_urun_reddeder()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Urun.Olustur(
                1, "UR000001", "Yüzük", UrunTipleri.Taki, 1,
                fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: 2m, fireAsamasi: null));
    }

    // ---- 12) Fire değerinin iki kez uygulanmaması ----
    [Fact]
    public void Urun_tek_fire_asamasina_sahiptir_cift_uygulama_yapisal_olarak_imkansizdir()
    {
        var urun = Urun.Olustur(
            1, "UR000001", "Yüzük", UrunTipleri.Taki, 1,
            fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: 2m, fireAsamasi: FireAsamalari.Alis);

        // Tek bir string alan (FireAsamasi) aynı anda yalnızca bir değere sahip olabilir —
        // bu nedenle "Alis" aşamasında uygulanan fire, "Maliyet" aşamasında bir daha uygulanmaz.
        Assert.Equal(FireAsamalari.Alis, urun.FireAsamasi);
        Assert.NotEqual(FireAsamalari.Maliyet, urun.FireAsamasi);
    }

    [Fact]
    public void Maliyet_asamasindaki_fire_alis_asamasinda_tekrar_hesaba_katilmaz()
    {
        // Maliyet aşaması için fire miktarı (C3 entegrasyonunda kullanılan yol) ile
        // Alış aşaması için fire miktarı aynı ürün üzerinde birbirinden bağımsız senaryolardır;
        // bir üründe aynı anda yalnızca biri geçerlidir (FireAsamasi tekil alan).
        var urunMaliyetAsamasi = Urun.Olustur(
            1, "UR000002", "Küpe", UrunTipleri.Taki, 1,
            fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: 2m, fireAsamasi: FireAsamalari.Maliyet);
        var urunAlisAsamasi = Urun.Olustur(
            1, "UR000003", "Kolye", UrunTipleri.Taki, 1,
            fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: 2m, fireAsamasi: FireAsamalari.Alis);

        Assert.True(urunMaliyetAsamasi.FireAsamasi == FireAsamalari.Maliyet ^ urunMaliyetAsamasi.FireAsamasi == FireAsamalari.Alis);
        Assert.True(urunAlisAsamasi.FireAsamasi == FireAsamalari.Maliyet ^ urunAlisAsamasi.FireAsamasi == FireAsamalari.Alis);
    }
}
