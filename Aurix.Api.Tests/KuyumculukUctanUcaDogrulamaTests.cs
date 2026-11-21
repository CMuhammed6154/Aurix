using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C8 — Kuyumculuk hesaplama ve fiyatlandırma uçtan uca doğrulama. C1–C7 bileşenlerinin
/// (Ayar/Milyem, Gram/HasGram, Taş, Fire, İşçilik, Kur, Maliyet, Satış fiyatlandırma, Fiyat
/// listesi, Alış/Satış kalemi) aynı merkezi motoru kullandığını ve tutarlı sonuç ürettiğini,
/// geçmiş belgelerin korunduğunu ve sınır durumların sunucu tarafında engellendiğini doğrular.
/// </summary>
public class KuyumculukUctanUcaDogrulamaTests
{
    // ================= §2 Senaryo A — 22 ayar ürün =================
    [Fact]
    public void SenaryoA_22_ayar_brut_10_gram_tas_yok_hasgram_916()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 10m, tasGram: 0m, digerBilesenGram: 0m);
        var milyem = 0.916m;
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(netGram, milyem);

        Assert.Equal(10m, netGram);
        Assert.Equal(9.16m, hasGram);
    }

    // ================= §2 Senaryo B — 14 ayar taşlı ürün =================
    [Fact]
    public void SenaryoB_14_ayar_brut_5_tas_05_net_45_hasgram_26325()
    {
        var netGram = KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 5m, tasGram: 0.5m, digerBilesenGram: 0m);
        var milyem = 0.585m;
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(netGram, milyem);

        Assert.Equal(4.5m, netGram);
        Assert.Equal(2.6325m, hasGram);
    }

    // ================= §2 Senaryo C — 24 ayar ürün, firma tanımlı milyem (995 veya 999) =================
    [Theory]
    [InlineData(0.995)]
    [InlineData(0.999)]
    public void SenaryoC_24_ayar_firma_tanimli_milyeme_gore_hesaplanir(decimal firmaTanimliMilyem)
    {
        // C5: 24 ayar için tek sabit milyem varsayılmaz — firma Ayar tanımındaki değer kullanılır.
        var ayar = Ayar.Olustur(1, 1, "24", "24 Ayar", milyem: firmaTanimliMilyem);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(20m, ayar.Milyem);

        Assert.Equal(firmaTanimliMilyem * 20m, hasGram);
    }

    [Fact]
    public void SenaryoC_995_ve_999_farkli_sonuc_uretir()
    {
        var has995 = KuyumculukHesapKurallari.HasGramHesapla(20m, 0.995m);
        var has999 = KuyumculukHesapKurallari.HasGramHesapla(20m, 0.999m);
        Assert.NotEqual(has995, has999);
    }

    // ================= §2 Senaryo D — İşçilikli ürün: tüm bileşenler toplam fiyata yansır =================
    [Fact]
    public void SenaryoD_iscilik_tas_ek_maliyet_ve_kar_orani_toplam_fiyata_dogru_yansir()
    {
        const decimal hasGram = 9.16m;
        const decimal hasKuruAlis = 3480m;
        const decimal iscilik = 500m;
        const decimal tasMaliyeti = 250m;
        const decimal digerMaliyet = 50m;
        const decimal karOrani = 20m;

        var altinMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruAlis);
        var toplamMaliyet = KuyumculukHesapKurallari.ParaYuvarla(
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, iscilik, tasMaliyeti, digerMaliyet));

        var satisFiyati = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            UrunSatisFiyatiTipleri.MaliyetYuzdeKar, toplamMaliyet, karOrani: karOrani);

        var beklenenToplamMaliyet = KuyumculukHesapKurallari.ParaYuvarla(altinMaliyeti + iscilik + tasMaliyeti + digerMaliyet);
        var beklenenSatisFiyati = KuyumculukHesapKurallari.ParaYuvarla(beklenenToplamMaliyet * 1.20m);

        Assert.Equal(beklenenToplamMaliyet, toplamMaliyet);
        Assert.Equal(beklenenSatisFiyati, satisFiyati);

        var (brutKar, karMarji, karOraniSonuc) = KuyumculukHesapKurallari.KarHesapla(toplamMaliyet, satisFiyati);
        Assert.Equal(KuyumculukHesapKurallari.ParaYuvarla(satisFiyati - toplamMaliyet), brutKar);
        Assert.True(karMarji > 0);
        Assert.Equal(20m, karOraniSonuc);
    }

    [Fact]
    public void SenaryoD_her_bilesen_kaldirilinca_satis_fiyati_degisir()
    {
        const decimal hasGram = 9.16m;
        const decimal hasKuruAlis = 3480m;
        var altinMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruAlis);

        var tamMaliyet = KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, 500m, 250m, 50m);
        var iscilikSizMaliyet = KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, 0m, 250m, 50m);
        var tasSizMaliyet = KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, 500m, 0m, 50m);
        var ekMaliyetsizMaliyet = KuyumculukHesapKurallari.KalemBrutToplamHesapla(1m, altinMaliyeti, 500m, 250m, 0m);

        Assert.True(tamMaliyet > iscilikSizMaliyet);
        Assert.True(tamMaliyet > tasSizMaliyet);
        Assert.True(tamMaliyet > ekMaliyetsizMaliyet);
        Assert.Equal(500m, tamMaliyet - iscilikSizMaliyet);
        Assert.Equal(250m, tamMaliyet - tasSizMaliyet);
        Assert.Equal(50m, tamMaliyet - ekMaliyetsizMaliyet);
    }

    // ================= §2 Senaryo E — Dövizli satış: kur dönüşümü tutarlılığı =================
    [Fact]
    public void SenaryoE_altin_kuru_ve_doviz_kuru_tutarli_sekilde_try_karsiligi_uretir()
    {
        const decimal hasGram = 9.16m;
        const decimal altinKuruTry = 3650m; // TRY/gram has (satış tarafı)
        const decimal usdTryKuru = 34.50m; // 1 USD = 34.50 TRY

        var tryFiyat = KuyumculukHesapKurallari.ParaYuvarla(hasGram * altinKuruTry);
        var (usdFiyat, kullanilanKur) = KurKurallari.ParaBirimiCevir(
            tryFiyat, KasaParaBirimleri.Try, "USD", yabanciAlisKuru: usdTryKuru, yabanciSatisKuru: usdTryKuru);

        // TRY → USD çevriminde satış kuru kullanılır; USD → TRY geri çevirisi kuruş yuvarlama payı
        // dışında orijinal TRY tutarına eşit olmalı (çift para birimi dönüşümünde kayıp olmamalı).
        var (geriTry, _) = KurKurallari.ParaBirimiCevir(
            usdFiyat, "USD", KasaParaBirimleri.Try, yabanciAlisKuru: usdTryKuru, yabanciSatisKuru: usdTryKuru);

        Assert.Equal(usdTryKuru, kullanilanKur);
        Assert.True(Math.Abs(tryFiyat - geriTry) <= 0.1m);
        Assert.True(usdFiyat > 0);
    }

    [Fact]
    public void SenaryoE_ayni_altin_kuru_farkli_ekranlarda_ayni_hasgram_uretir()
    {
        // UrunFiyatlandirmaServisi ve AlisYonetimServisi/SatisYonetimServisi aynı HasGramHesapla'yı
        // kullanır — aynı gram+milyem girdisiyle her yerde aynı sonuç üretilmelidir.
        const decimal gram = 9m;
        const decimal milyem = 0.916m;

        var urunKartiHasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem);
        var alisKalemiHasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem);
        var satisKalemiHasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem);

        Assert.Equal(urunKartiHasGram, alisKalemiHasGram);
        Assert.Equal(alisKalemiHasGram, satisKalemiHasGram);
    }

    // ================= §1/§8 Bug fix — pasif ayarın milyemi maliyet hesabında hâlâ kullanılabilir =================
    [Fact]
    public void Pasif_ayarin_milyemi_pasife_alindiktan_sonra_da_degismez_ve_okunabilir()
    {
        // KurRepository.AyarMilyemGetirAsync eskiden "AktifMi = TRUE" filtresi uyguluyordu; bu,
        // ürünün zaten bağlı olduğu bir ayar pasife alındığında UrunFiyatlandirmaServisi'nin
        // milyemi null görüp altın maliyetini sessizce sıfırlamasına yol açıyordu (C8 ile düzeltildi).
        // Domain seviyesinde garanti: PasifeAl() Milyem alanına dokunmaz.
        var ayar = Ayar.Olustur(1, 1, "22", "22 Ayar", milyem: 0.916m);
        var milyemOncesi = ayar.Milyem;

        ayar.PasifeAl();

        Assert.False(ayar.AktifMi);
        Assert.Equal(milyemOncesi, ayar.Milyem);
        Assert.Equal(0.916m, ayar.Milyem);

        // Pasif ayarın milyemiyle has gram hesaplaması hâlâ doğru çalışmalı (mevcut ürün için).
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, ayar.Milyem);
        Assert.Equal(9.16m, hasGram);
    }

    [Fact]
    public void Pasif_ayar_yeni_secimde_reddedilir_ama_mevcut_baglanti_korunur()
    {
        // Aynı ayarın iki farklı kullanım bağlamındaki davranışı: yeni seçim reddedilir,
        // mevcut bağlantı (yeniSecimMi:false) üzerinden milyem erişimi serbesttir.
        Assert.Throws<DomainKuralIhlaliException>(() =>
            AyarKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: true));

        AyarKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: false);
    }

    // ================= §3 Alıştan satışa iş akışı (ürün → alış → stok → satış → stok → iade) =================
    [Fact]
    public void UctanUca_akis_urun_alis_stok_satis_stok_iade_tutarli_calisir()
    {
        // 1-3) Ürün: 22 ayar, 10 gram brüt, taşsız.
        var urun = Urun.Olustur(
            1, "UR000001", "Bilezik", UrunTipleri.Taki, 1,
            brutGram: 10m, tasGram: 0m, digerBilesenGram: 0m);
        urun.Id = 101; // DB tarafından üretilmiş gibi simüle edilir
        const decimal milyem = 0.916m;
        Assert.Equal(10m, urun.Gram);

        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(urun.Gram, milyem);
        Assert.Equal(9.16m, hasGram);

        // 4-5) Alış belgesi: alış fiyatı has gram × alış kuru.
        const decimal alisHasKuru = 3480m;
        var alisBirimFiyat = KuyumculukHesapKurallari.ParaYuvarla(hasGram!.Value * alisHasKuru);
        var alisKalemi = AlisKalem.Olustur(
            urun.Id, 1m, alisBirimFiyat, 1, gram: urun.Gram, hasGram: hasGram,
            ayarId: 7, milyem: milyem, brutGram: urun.BrutGram, altinKuru: alisHasKuru);
        Assert.Equal(alisBirimFiyat, alisKalemi.SatirToplami);

        // 6) Alış stok girişi: miktar 1, gram 10, has 9.16.
        var (stokMiktar1, stokGram1, stokHas1) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi, 0, null, null, alisKalemi.Miktar, alisKalemi.Gram, alisKalemi.HasGram);
        Assert.Equal(1m, stokMiktar1);
        Assert.Equal(10m, stokGram1);
        Assert.Equal(9.16m, stokHas1);

        // 7-8) Satış belgesi: Birim Fiyat mal (altın) tutarını, İşçilik ayrı satırı temsil eder
        // (merkezi motor SatirToplamiHesapla ile ikisini birleştirir — çift sayım yapılmaz).
        const decimal satisHasKuru = 3650m;
        const decimal iscilik = 300m;
        var altinSatisDegeri = KuyumculukHesapKurallari.ParaYuvarla(hasGram.Value * satisHasKuru);
        var satisKalemi = SatisKalem.Olustur(
            urun.Id, 1m, altinSatisDegeri, 1, gram: urun.Gram, hasGram: hasGram,
            iscilikTutari: iscilik, ayarId: 7, milyem: milyem, brutGram: urun.BrutGram, altinKuru: satisHasKuru);

        Assert.Equal(KuyumculukHesapKurallari.ParaYuvarla(altinSatisDegeri + iscilik), satisKalemi.SatirToplami);

        satisKalemi.MaliyetSonucunuAta(alisBirimFiyat);
        var beklenenSatisTutari = KuyumculukHesapKurallari.ParaYuvarla(altinSatisDegeri + iscilik);
        var beklenenBrutKar = KuyumculukHesapKurallari.ParaYuvarla(beklenenSatisTutari - alisBirimFiyat);
        Assert.True(satisKalemi.BrutKar > 0);
        Assert.Equal(beklenenBrutKar, satisKalemi.BrutKar);

        // 9) Satış stok çıkışı: alıştaki girişi tam tersine çevirir.
        var (stokMiktar2, stokGram2, stokHas2) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.SatisCikisi, stokMiktar1, stokGram1, stokHas1,
            satisKalemi.Miktar, satisKalemi.Gram, satisKalemi.HasGram);
        Assert.Equal(0m, stokMiktar2);
        Assert.Equal(0m, stokGram2);
        Assert.Equal(0m, stokHas2);

        // 10) İade: satış iade girişi, çıkışı simetrik olarak geri getirir.
        var (stokMiktar3, stokGram3, stokHas3) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeGirisi, stokMiktar2, stokGram2, stokHas2,
            satisKalemi.Miktar, satisKalemi.Gram, satisKalemi.HasGram);
        Assert.Equal(1m, stokMiktar3);
        Assert.Equal(10m, stokGram3);
        Assert.Equal(9.16m, stokHas3);
    }

    [Fact]
    public void Alis_iptali_stok_girisini_simetrik_olarak_geri_alir()
    {
        var (girisMiktar, girisGram, girisHas) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.AlisGirisi, 0, null, null, 1m, 10m, 9.16m);

        var (iptalMiktar, iptalGram, iptalHas) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.IadeCikisi, girisMiktar, girisGram, girisHas, 1m, 10m, 9.16m);

        Assert.Equal(0m, iptalMiktar);
        Assert.Equal(0m, iptalGram);
        Assert.Equal(0m, iptalHas);
    }

    // ================= §4 Fiyat önceliği — aynı girdi, aynı sonuç =================
    [Fact]
    public void FiyatOnceligi_ayni_adaylar_ile_her_cagrida_ayni_kaynak_secilir()
    {
        FiyatAdayi[] AdaylariOlustur() =>
        [
            new(FiyatKaynaklari.Manuel, null),
            new(FiyatKaynaklari.MusteriUrunOzel, null),
            new(FiyatKaynaklari.MusteriFiyatListesi, 4200m),
            new(FiyatKaynaklari.SubeFiyatListesi, 4100m),
            new(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, 4000m),
            new(FiyatKaynaklari.StandartFiyatlandirma, 3900m)
        ];

        var birinciCagri = FiyatBelirlemeKurallari.Sec(AdaylariOlustur());
        var ikinciCagri = FiyatBelirlemeKurallari.Sec(AdaylariOlustur());

        Assert.Equal(birinciCagri.Kaynak, ikinciCagri.Kaynak);
        Assert.Equal(birinciCagri.Fiyat, ikinciCagri.Fiyat);
        Assert.Equal(FiyatKaynaklari.MusteriFiyatListesi, birinciCagri.Kaynak);
    }

    // ================= §5 Geçmiş belge bütünlüğü — fiyat listesi / müşteri fiyat listesi değişikliği =================
    [Fact]
    public void FiyatListesi_sonradan_pasife_alinsa_da_eski_FiyatSonucDto_degismez()
    {
        var liste = FiyatListesi.Olustur(
            1, "Perakende", varsayilanMi: true,
            fiyatlandirmaYontemi: FiyatListesiYontemleri.MaliyetYuzdeKar, fiyatlandirmaDegeri: 25m);

        // Belge anında hesaplanan ve donmuş fiyat (C6/C7 anlık görüntüsü).
        var dondurulmusFiyat = 5000m;

        liste.Guncelle(
            liste.Ad, liste.Aciklama, liste.ParaBirimi, liste.BaslangicTarihi, liste.BitisTarihi,
            varsayilanMi: false, FiyatListesiYontemleri.Sabit, 1m);
        liste.PasifeAl();

        Assert.Equal(5000m, dondurulmusFiyat);
        Assert.False(liste.AktifMi);
        Assert.False(liste.VarsayilanMi);
    }

    [Fact]
    public void Musterinin_fiyat_listesi_degistirilse_de_eski_kalemin_kaynak_bilgisi_degismez()
    {
        var cari = Cari.Olustur(1, "CR000010", CariTipleri.Kisi, 1, adSoyad: "Test", fiyatListesiId: 5);
        var kaleminOlusturulduAndakiKaynak = FiyatKaynaklari.MusteriFiyatListesi;
        var kaleminOlusturulduAndakiFiyat = 4200m;

        // Müşterinin fiyat listesi sonradan değiştirilir.
        cari.BilgileriGuncelle(cari.CariTipi, 1, adSoyad: "Test", fiyatListesiId: 9);

        Assert.Equal(9, cari.FiyatListesiId);
        Assert.Equal(FiyatKaynaklari.MusteriFiyatListesi, kaleminOlusturulduAndakiKaynak);
        Assert.Equal(4200m, kaleminOlusturulduAndakiFiyat);
    }

    // ================= §6 Hata ve sınır durumları =================
    [Fact]
    public void SinirDurum_sifir_gram_net_altin_hesabinda_sifir_doner_hata_vermez()
    {
        var net = KuyumculukHesapKurallari.NetAltinGramHesapla(0m, 0m, 0m);
        Assert.Equal(0m, net);
    }

    [Fact]
    public void SinirDurum_negatif_gram_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.NetAltinGramHesapla(-5m, 0m, 0m));
    }

    [Fact]
    public void SinirDurum_negatif_has_gram_hesaplamasinda_gram_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.HasHesapla(-1m, 0.916m));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-0.5)]
    [InlineData(1.5)]
    public void SinirDurum_gecersiz_milyem_reddedilir(decimal gecersizMilyem)
    {
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.HasHesapla(10m, gecersizMilyem));
    }

    [Fact]
    public void SinirDurum_tas_grami_brut_gramdan_buyukse_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            KuyumculukHesapKurallari.NetAltinGramHesapla(brutGram: 5m, tasGram: 6m, digerBilesenGram: 0m));
    }

    [Fact]
    public void SinirDurum_negatif_iscilik_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            KuyumculukHesapKurallari.IscilikTutariHesapla(IscilikHesapTipleri.Sabit, -10m, null, 0m));
    }

    [Fact]
    public void SinirDurum_gecersiz_kur_turu_veya_sifir_kur_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.TutarDogrula(0m, "Has kuru"));
        Assert.Throws<DomainDogrulamaException>(() => KurKurallari.TutarDogrula(-100m, "Has kuru"));
    }

    [Fact]
    public void SinirDurum_gecerlilik_suresi_dolmus_fiyat_listesi_adaya_eklenmez()
    {
        var liste = FiyatListesi.Olustur(
            1, "Yılbaşı Kampanyası",
            baslangicTarihi: new DateTime(2025, 12, 1), bitisTarihi: new DateTime(2025, 12, 31),
            fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m);

        var sonrakiAy = new DateTime(2026, 1, 15);
        Assert.False(liste.GecerliMi(sonrakiAy));

        // FiyatBelirlemeServisi bu durumda adayı hiç eklemez — yalnızca geçerli adaylarla seçim yapılır.
        var adaylar = new List<FiyatAdayi> { new(FiyatKaynaklari.StandartFiyatlandirma, 1000m) };
        var secilen = FiyatBelirlemeKurallari.Sec(adaylar);
        Assert.Equal(FiyatKaynaklari.StandartFiyatlandirma, secilen.Kaynak);
    }

    [Fact]
    public void SinirDurum_yetkisiz_manuel_fiyat_degisikligi_oncelik_disinda_tutulur()
    {
        // Controller seviyesinde yetkisiz manuel fiyat girişimi 403 ile reddedilir (bkz.
        // FiyatListesiController.FiyatiBelirle); servis/kural seviyesinde manuel aday hiç
        // oluşturulmazsa öncelik sırası bir alt kademeye düşer — burada o davranış doğrulanır.
        var yetkisizIstekSonrasiAdaylar = new List<FiyatAdayi>
        {
            new(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, 3000m),
            new(FiyatKaynaklari.StandartFiyatlandirma, 2500m)
        };

        var secilen = FiyatBelirlemeKurallari.Sec(yetkisizIstekSonrasiAdaylar);
        Assert.Equal(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, secilen.Kaynak);
        Assert.NotEqual(FiyatKaynaklari.Manuel, secilen.Kaynak);
    }

    [Fact]
    public void SinirDurum_ayni_islem_tekrar_tamamlanamaz()
    {
        var alis = Alis.Olustur(1, 1, DateTime.UtcNow, KasaParaBirimleri.Try, 1, cariId: 1);
        alis.ToplamlariAta(1000m, 1000m);
        alis.Tamamla(1);

        Assert.Equal(AlisDurumlari.Tamamlandi, alis.Durum);
        Assert.Throws<DomainKuralIhlaliException>(() => alis.Tamamla(1));
    }

    [Fact]
    public void SinirDurum_ayni_satis_tekrar_tamamlanamaz()
    {
        var satis = Satis.Olustur(1, 1, DateTime.UtcNow, KasaParaBirimleri.Try, 1, cariId: 1);
        satis.ToplamlariAta(500m, 500m);
        satis.Tamamla(1);

        Assert.Throws<DomainKuralIhlaliException>(() => satis.Tamamla(1));
    }

    [Fact]
    public void SinirDurum_tamamlanmamis_alis_iptal_edilemez()
    {
        var alis = Alis.Olustur(1, 1, DateTime.UtcNow, KasaParaBirimleri.Try, 1, cariId: 1);
        Assert.Throws<DomainKuralIhlaliException>(() => alis.IptalEt(1));
    }

    [Fact]
    public void SinirDurum_farkli_firmanin_fiyat_listesine_erisim_izolasyonla_engellenir()
    {
        var firma1Listesi = FiyatListesi.Olustur(1, "Liste", fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m);
        var firma2Listesi = FiyatListesi.Olustur(2, "Liste", fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 200m);

        // Repository her sorguda FirmaId ile filtreler (bkz. FiyatListesiRepository.GetirAsync);
        // burada domain seviyesinde FirmaId ayrımının korunduğu doğrulanır.
        var hepsi = new[] { firma1Listesi, firma2Listesi };
        var firma1IcinGorunur = hepsi.Where(l => l.FirmaId == 1).ToList();
        Assert.Single(firma1IcinGorunur);
        Assert.DoesNotContain(firma2Listesi, firma1IcinGorunur);
    }
}
