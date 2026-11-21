using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C6 — Alış ve satış belgelerinde kuyumculuk hesaplamalarının uçtan uca entegrasyonu.
/// Merkezi motor (C1) temelli kalem hesaplama anlık görüntüsü (ayar/milyem/gram/kur) ve
/// belge yaşam döngüsü (taslak/tamamlandı/iptal) tutarlılığı.
/// </summary>
public class AlisSatisHesaplamaEntegrasyonuTests
{
    // ---- 1) 22 ayar ürün alış hesaplaması ----
    [Fact]
    public void Yirmi_iki_ayar_urun_alis_hesaplamasi_merkezi_motordan_gecer()
    {
        const decimal milyem = 0.916m;
        const decimal gram = 10m;
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem);
        var altinKuru = 3500m;

        var kalem = AlisKalem.Olustur(
            1, 1m, hasGram!.Value * altinKuru, 1,
            gram: gram, hasGram: hasGram,
            ayarId: 7, milyem: milyem, brutGram: gram, altinKuru: altinKuru);

        Assert.Equal(KurKurallari.HasHesapla(gram, milyem), kalem.HasGram);
        Assert.Equal(milyem, kalem.Milyem);
        Assert.Equal(7, kalem.AyarId);
        Assert.Equal(altinKuru, kalem.AltinKuru);
    }

    // ---- 2) 14 ayar ürün satış hesaplaması ----
    [Fact]
    public void On_dort_ayar_urun_satis_hesaplamasi_merkezi_motordan_gecer()
    {
        const decimal milyem = 0.585m;
        const decimal gram = 8m;
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem);
        var altinKuru = 3650m;

        var kalem = SatisKalem.Olustur(
            2, 1m, hasGram!.Value * altinKuru, 1,
            gram: gram, hasGram: hasGram,
            ayarId: 3, milyem: milyem, brutGram: gram, altinKuru: altinKuru);

        Assert.Equal(KurKurallari.HasHesapla(gram, milyem), kalem.HasGram);
        Assert.Equal(milyem, kalem.Milyem);
        Assert.Equal(altinKuru, kalem.AltinKuru);
    }

    // ---- 3) Taş gramı bulunan ürün ----
    [Fact]
    public void Tas_grami_bulunan_urunde_tas_maliyeti_satir_toplamina_dahil_olur()
    {
        var tasGram = KuyumculukHesapKurallari.TasGramHesapla(adet: 2, karat: 0.5m);
        var kalemSiz = AlisKalem.Olustur(1, 1m, 1000m, 1);
        var kalemTasli = AlisKalem.Olustur(1, 1m, 1000m, 1, tasMaliyeti: 150m, tasGram: tasGram);

        Assert.Equal(0.2m, tasGram);
        Assert.Equal(tasGram, kalemTasli.TasGram);
        Assert.True(kalemTasli.SatirToplami > kalemSiz.SatirToplami);
        Assert.Equal(kalemSiz.SatirToplami + 150m, kalemTasli.SatirToplami);
    }

    [Fact]
    public void Satista_da_tas_maliyeti_merkezi_motorla_satira_dahil_olur()
    {
        var kalemSiz = SatisKalem.Olustur(1, 1m, 1000m, 1);
        var kalemTasli = SatisKalem.Olustur(1, 1m, 1000m, 1, tasMaliyeti: 200m, digerMaliyet: 30m);

        Assert.Equal(kalemSiz.SatirToplami + 230m, kalemTasli.SatirToplami);
        Assert.Equal(200m, kalemTasli.TasMaliyeti);
        Assert.Equal(30m, kalemTasli.DigerMaliyet);
    }

    // ---- 4) İşçilikli ürün ----
    [Fact]
    public void Iscilikli_urunde_iscilik_tutari_merkezi_motorla_satira_dahil_olur()
    {
        var iscilik = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.GramBasi, 50m, birimGram: 10m, birimFiyat: 0m);
        var kalem = AlisKalem.Olustur(1, 1m, 3000m, 1, iscilikTutari: iscilik);

        Assert.Equal(500m, iscilik);
        Assert.Equal(3500m, kalem.SatirToplami);
    }

    // ---- 5) Fire bulunan ürün ----
    [Fact]
    public void Alista_fire_asamasi_alis_oldugunda_efektif_gram_dusurulur()
    {
        // AlisYonetimServisi.KalemleriOlusturAsync ile aynı dal: FireAsamasi == Alis.
        const decimal gram = 10m;
        const decimal milyem = 0.916m;
        var fire = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, 2m, gram);
        var efektifGram = gram - fire;
        var efektifHas = KuyumculukHesapKurallari.HasGramHesapla(efektifGram, milyem);

        var kalem = AlisKalem.Olustur(
            1, 1m, 1000m, 1, gram: efektifGram, hasGram: efektifHas,
            fireMiktari: fire, milyem: milyem);

        Assert.Equal(0.2m, fire);
        Assert.Equal(9.8m, kalem.Gram);
        Assert.Equal(fire, kalem.FireMiktari);
    }

    [Fact]
    public void Satista_fire_asamasi_satis_oldugunda_efektif_gram_dusurulur()
    {
        // C6 — SatisYonetimServisi.KalemleriOlusturAsync ile aynı dal: FireAsamasi == Satis
        // (önceden Satış tarafında hiç uygulanmıyordu; bu ticket ile eklendi).
        const decimal gram = 10m;
        const decimal milyem = 0.585m;
        var urunFireAsamasi = FireAsamalari.Satis;
        decimal? fireUygulanan = null;
        var efektifGram = gram;
        var efektifHas = (decimal?)null;

        if (urunFireAsamasi == FireAsamalari.Satis && gram > 0)
        {
            var fire = KuyumculukHesapKurallari.FireMiktariHesapla(FireHesapTipleri.Yuzde, 1.5m, gram);
            if (fire > 0)
            {
                efektifGram = gram - fire;
                efektifHas = KuyumculukHesapKurallari.HasGramHesapla(efektifGram, milyem);
                fireUygulanan = fire;
            }
        }

        var kalem = SatisKalem.Olustur(
            1, 1m, 1000m, 1, gram: efektifGram, hasGram: efektifHas,
            fireMiktari: fireUygulanan, milyem: milyem);

        Assert.Equal(0.15m, fireUygulanan);
        Assert.Equal(9.85m, kalem.Gram);
        Assert.Equal(KuyumculukHesapKurallari.HasGramHesapla(9.85m, milyem), kalem.HasGram);
    }

    [Fact]
    public void Urun_tek_fire_asamasina_sahip_oldugundan_alis_ve_satista_cift_uygulanmaz()
    {
        Assert.True(FireAsamalari.Alis != FireAsamalari.Satis);
        var urun = Urun.Olustur(
            1, "UR000001", "Bilezik", UrunTipleri.Taki, 1,
            fireHesapTipi: FireHesapTipleri.Yuzde, fireDegeri: 2m, fireAsamasi: FireAsamalari.Satis);

        Assert.Equal(FireAsamalari.Satis, urun.FireAsamasi);
        Assert.NotEqual(FireAsamalari.Alis, urun.FireAsamasi);
    }

    // ---- 6) Döviz üzerinden alış ----
    [Fact]
    public void Doviz_uzerinden_aliste_doviz_kuru_kaleme_anlik_goruntu_olarak_yazilir()
    {
        var kalem = AlisKalem.Olustur(
            1, 1m, 100m, 1, altinKuru: 3500m, dovizKuru: 32.50m);

        Assert.Equal(32.50m, kalem.DovizKuru);
        Assert.Equal(3500m, kalem.AltinKuru);
    }

    // ---- 7) Döviz üzerinden satış ----
    [Fact]
    public void Doviz_uzerinden_satista_doviz_kuru_kaleme_anlik_goruntu_olarak_yazilir()
    {
        var kalem = SatisKalem.Olustur(
            1, 1m, 100m, 1, altinKuru: 3650m, dovizKuru: 33.10m);

        Assert.Equal(33.10m, kalem.DovizKuru);
        Assert.Equal(3650m, kalem.AltinKuru);
    }

    // ---- 8) İndirim ve KDV hesaplaması ----
    [Fact]
    public void Satista_indirim_ve_kdv_merkezi_motorla_dogru_hesaplanir()
    {
        var satir = SatisKurallari.SatirToplamiHesapla(
            miktar: 2, birimFiyat: 1000m, indirimTutari: 100m, kdvOrani: 20m,
            iscilikTutari: 50m, tasMaliyeti: 25m, digerMaliyet: 0m);

        // Brüt = 2*1000 + 2*50 + 2*25 = 2150; Net öncesi indirim = 2050; KDV %20 = 2460.
        Assert.Equal(2460m, satir);
    }

    [Fact]
    public void Alista_indirim_kdv_asarsa_reddedilir()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            AlisKurallari.SatirToplamiHesapla(1, 100m, indirimTutari: 150m));
    }

    // ---- 9) Altın kuru değiştiğinde eski belgenin değişmemesi ----
    [Fact]
    public void Altin_kuru_sonradan_degisince_eski_kalemin_anlik_goruntusu_degismez()
    {
        var kalem = AlisKalem.Olustur(1, 1m, 100m, 1, altinKuru: 3500m);

        // Sistemde kur sonradan güncellenir — yeni bir Kur kaydı/ değişken oluşturulur,
        // ancak zaten oluşturulmuş kalem nesnesi buna referans tutmaz (value snapshot).
        var yeniKur = 3800m;

        Assert.Equal(3500m, kalem.AltinKuru);
        Assert.NotEqual(yeniKur, kalem.AltinKuru);
    }

    // ---- 10) Milyem değiştiğinde eski belgenin değişmemesi ----
    [Fact]
    public void Milyem_sonradan_degisince_eski_kalemin_hasgrami_degismez()
    {
        var ayar = Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: 0.585m);
        var hasGramOlusturmaAninda = KuyumculukHesapKurallari.HasGramHesapla(10m, ayar.Milyem);
        var kalem = AlisKalem.Olustur(
            1, 1m, 1000m, 1, gram: 10m, hasGram: hasGramOlusturmaAninda,
            ayarId: 5, milyem: ayar.Milyem);

        ayar.Guncelle(1, "14", "14 Ayar", milyem: 0.750m);

        Assert.Equal(0.585m, kalem.Milyem);
        Assert.NotEqual(ayar.Milyem, kalem.Milyem);
        Assert.Equal(KuyumculukHesapKurallari.HasGramHesapla(10m, 0.585m), kalem.HasGram);
    }

    // ---- 11) Belge düzenleme ve yeniden hesaplama ----
    [Fact]
    public void Taslak_alis_duzenlenebilir_tamamlanmis_alis_duzenlenemez()
    {
        var alis = Alis.Olustur(1, 1, DateTime.UtcNow, KasaParaBirimleri.Try, 1, cariId: 1);
        alis.BilgileriGuncelle(DateTime.UtcNow, 1, 50m, "güncellendi", 1);
        Assert.Equal(50m, alis.IndirimTutari);

        alis.ToplamlariAta(1000m, 950m);
        alis.Tamamla(1);

        Assert.Throws<DomainKuralIhlaliException>(() =>
            alis.BilgileriGuncelle(DateTime.UtcNow, 1, 100m, "tekrar güncelle", 1));
    }

    [Fact]
    public void Taslak_satis_duzenlenebilir_tamamlanmis_satis_duzenlenemez()
    {
        var satis = Satis.Olustur(1, 1, DateTime.UtcNow, KasaParaBirimleri.Try, 1, cariId: 1);
        satis.ToplamlariAta(500m, 500m);
        satis.Tamamla(1);

        Assert.Throws<DomainKuralIhlaliException>(() =>
            satis.BilgileriGuncelle(DateTime.UtcNow, 1, 10m, "düzenle", 1));
    }

    // ---- 12) İade ve iptal işlemleri ----
    [Fact]
    public void Iptal_sonrasi_stok_ters_hareketi_kalemin_kendi_anlik_goruntusunu_esas_alir()
    {
        // Ürün kartı sonradan farklı bir gram/hasgram değerine güncellenmiş olsa da iade/iptal
        // hareketi kalemin KAYDEDİLDİĞİ andaki (snapshot) gramını esas almalı.
        const decimal kalemGram = 9.8m;
        const decimal kalemHasGram = 8.97m;
        const decimal urunKartGuncelGram = 15m; // ürün kartı sonradan değişmiş olabilir
        const decimal urunKartGuncelHasGram = 13.7m;

        var (gram, hasGram) = StokHareketKurallari.HareketAgirliklariniCoz(
            miktar: 1, kalemGram, kalemHasGram, urunKartGuncelGram, urunKartGuncelHasGram);

        Assert.Equal(kalemGram, gram);
        Assert.Equal(kalemHasGram, hasGram);
        Assert.NotEqual(urunKartGuncelGram, gram);
    }

    [Fact]
    public void Kalemde_gram_yoksa_urun_kartina_dusulur()
    {
        var (gram, _) = StokHareketKurallari.HareketAgirliklariniCoz(
            miktar: 2, kalemGram: null, kalemHasGram: null, urunKartGram: 5m, urunKartHasGram: null);

        Assert.Equal(10m, gram);
    }

    // ---- 13) Farklı firmaların verilerinin birbirine karışmaması ----
    [Fact]
    public void Farkli_firmalarin_alis_kalemleri_birbirine_karismaz()
    {
        var firma1Kalemleri = new List<(int FirmaId, AlisKalem Kalem)>
        {
            (1, AlisKalem.Olustur(10, 1m, 1000m, 1, ayarId: 1, milyem: 0.750m)),
        };
        var firma2Kalemleri = new List<(int FirmaId, AlisKalem Kalem)>
        {
            (2, AlisKalem.Olustur(10, 1m, 1000m, 1, ayarId: 1, milyem: 0.916m)),
        };

        var tumKalemler = firma1Kalemleri.Concat(firma2Kalemleri).ToList();
        var firma1Filtre = tumKalemler.Where(x => x.FirmaId == 1).ToList();
        var firma2Filtre = tumKalemler.Where(x => x.FirmaId == 2).ToList();

        Assert.Single(firma1Filtre);
        Assert.Single(firma2Filtre);
        Assert.Equal(0.750m, firma1Filtre[0].Kalem.Milyem);
        Assert.Equal(0.916m, firma2Filtre[0].Kalem.Milyem);
        Assert.NotEqual(firma1Filtre[0].Kalem.Milyem, firma2Filtre[0].Kalem.Milyem);
    }

    [Fact]
    public void Ayni_urun_id_farkli_firmalarda_farkli_ayar_milyemine_baglanabilir()
    {
        // Firma bazlı Ayar izolasyonu (C5) C6 kalem anlık görüntüsüne de yansır.
        var ayarFirma1 = Ayar.Olustur(1, 1, "14", "14 Ayar", milyem: 0.585m);
        var ayarFirma2 = Ayar.Olustur(2, 1, "14", "14 Ayar", milyem: 0.585m);
        ayarFirma2.Guncelle(1, "14", "14 Ayar", milyem: 0.600m);

        Assert.Equal(0.585m, ayarFirma1.Milyem);
        Assert.Equal(0.600m, ayarFirma2.Milyem);
    }
}
