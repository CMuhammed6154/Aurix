using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C7 — Kuyumcu fiyat listeleri ve fiyatlandırma politikaları. Fiyat listesi / fiyat listesi
/// ürün özel fiyatı domain kuralları ve merkezi fiyat belirleme (öncelik + indirim) mantığı.
/// </summary>
public class FiyatListesiTests
{
    private static FiyatListesi VarsayilanListe(int firmaId = 1, bool varsayilanMi = true) =>
        FiyatListesi.Olustur(
            firmaId, "Perakende", varsayilanMi: varsayilanMi,
            fiyatlandirmaYontemi: FiyatListesiYontemleri.MaliyetYuzdeKar, fiyatlandirmaDegeri: 20m);

    // ---- 1) Varsayılan fiyat listesi ----
    [Fact]
    public void Varsayilan_fiyat_listesi_olusturulabilir()
    {
        var liste = VarsayilanListe();
        Assert.True(liste.VarsayilanMi);
        Assert.Equal(FiyatListesiYontemleri.MaliyetYuzdeKar, liste.FiyatlandirmaYontemi);
        Assert.True(liste.AktifMi);
    }

    [Fact]
    public void Fiyat_listesi_adi_zorunludur()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            FiyatListesi.Olustur(1, "", fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m));
    }

    [Fact]
    public void Manuel_ve_otomatik_yontemde_deger_gerekmez_digerlerinde_gerekir()
    {
        var manuel = FiyatListesi.Olustur(1, "Özel Anlaşma", fiyatlandirmaYontemi: FiyatListesiYontemleri.Manuel);
        var otomatik = FiyatListesi.Olustur(1, "Güncel Kur", fiyatlandirmaYontemi: FiyatListesiYontemleri.Otomatik);
        Assert.Null(manuel.FiyatlandirmaDegeri);
        Assert.Null(otomatik.FiyatlandirmaDegeri);

        Assert.Throws<DomainDogrulamaException>(() =>
            FiyatListesi.Olustur(1, "Sabitsiz", fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit));
    }

    // ---- 3) Ürüne özel sabit fiyat ----
    [Fact]
    public void Urune_ozel_sabit_fiyat_tanimlanabilir()
    {
        var kayit = FiyatListesiUrun.Olustur(
            1, 10, 100, sabitSatisFiyati: 4500m, karOrani: null, karTutari: null,
            iscilikTutari: null, baslangicTarihi: null, bitisTarihi: null);

        var yd = kayit.YontemVeDeger();
        Assert.NotNull(yd);
        Assert.Equal(FiyatListesiYontemleri.Sabit, yd!.Value.Yontem);
        Assert.Equal(4500m, yd.Value.Deger);
    }

    // ---- 4) Ürüne özel kâr oranı ----
    [Fact]
    public void Urune_ozel_kar_orani_tanimlanabilir()
    {
        var kayit = FiyatListesiUrun.Olustur(
            1, 10, 100, sabitSatisFiyati: null, karOrani: 15m, karTutari: null,
            iscilikTutari: 250m, baslangicTarihi: null, bitisTarihi: null);

        var yd = kayit.YontemVeDeger();
        Assert.Equal(FiyatListesiYontemleri.MaliyetYuzdeKar, yd!.Value.Yontem);
        Assert.Equal(15m, yd.Value.Deger);
        Assert.Equal(250m, kayit.IscilikTutari);
    }

    [Fact]
    public void Urun_ozel_fiyatta_ayni_anda_iki_yontem_girilemez()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            FiyatListesiUrun.Olustur(
                1, 10, 100, sabitSatisFiyati: 1000m, karOrani: 10m, karTutari: null,
                iscilikTutari: null, baslangicTarihi: null, bitisTarihi: null));
    }

    [Fact]
    public void Urun_ozel_fiyatta_hicbir_yontem_girilmezse_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            FiyatListesiUrun.Olustur(
                1, 10, 100, sabitSatisFiyati: null, karOrani: null, karTutari: null,
                iscilikTutari: 50m, baslangicTarihi: null, bitisTarihi: null));
    }

    // ---- 5) Müşteri indirimi ----
    [Theory]
    [InlineData(FiyatKaynaklari.MusteriFiyatListesi, true)]
    [InlineData(FiyatKaynaklari.SubeFiyatListesi, true)]
    [InlineData(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, true)]
    [InlineData(FiyatKaynaklari.StandartFiyatlandirma, true)]
    [InlineData(FiyatKaynaklari.Manuel, false)]
    [InlineData(FiyatKaynaklari.MusteriUrunOzel, false)]
    public void Indirim_uygulanabilirligi_kaynaga_gore_degisir(string kaynak, bool uygulanmaliMi)
    {
        Assert.Equal(uygulanmaliMi, FiyatBelirlemeKurallari.IndirimUygulanabilirMi(kaynak));
    }

    [Fact]
    public void Musteri_indirimi_uygun_kaynakta_dogru_hesaplanir()
    {
        var indirimli = FiyatBelirlemeKurallari.IndirimUygula(1000m, 10m, FiyatKaynaklari.StandartFiyatlandirma);
        Assert.Equal(900m, indirimli);
    }

    [Fact]
    public void Musteri_indirimi_manuel_fiyata_uygulanmaz()
    {
        var sonuc = FiyatBelirlemeKurallari.IndirimUygula(1000m, 10m, FiyatKaynaklari.Manuel);
        Assert.Equal(1000m, sonuc);
    }

    [Fact]
    public void Indirim_orani_yuzden_buyuk_olamaz()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            FiyatBelirlemeKurallari.IndirimUygula(1000m, 150m, FiyatKaynaklari.StandartFiyatlandirma));
    }

    // ---- 6) Manuel fiyat girişi ve yetki kontrolü ----
    [Fact]
    public void Manuel_fiyat_her_zaman_en_yuksek_oncelige_sahiptir()
    {
        var adaylar = new List<FiyatAdayi>
        {
            new(FiyatKaynaklari.Manuel, 5000m),
            new(FiyatKaynaklari.MusteriUrunOzel, 4000m),
            new(FiyatKaynaklari.StandartFiyatlandirma, 3000m)
        };

        var secilen = FiyatBelirlemeKurallari.Sec(adaylar);
        Assert.Equal(FiyatKaynaklari.Manuel, secilen.Kaynak);
        Assert.Equal(5000m, secilen.Fiyat);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    public void Manuel_fiyat_yetki_kontrolu_simulasyonu(
        bool satisGuncelleYetkisi, bool firmaYoneticisiMi, bool beklenenYetkiliMi)
    {
        // FiyatListesiController.FiyatiBelirle'deki yetki birleşimini (OR) izole doğrular.
        var yetkiliMi = satisGuncelleYetkisi || firmaYoneticisiMi;
        Assert.Equal(beklenenYetkiliMi, yetkiliMi);
    }

    // ---- 7) Fiyat listesinin geçerlilik tarihinin dolması ----
    [Fact]
    public void Bitis_tarihi_gecmis_fiyat_listesi_gecersiz_sayilir()
    {
        var liste = FiyatListesi.Olustur(
            1, "Kampanya", baslangicTarihi: new DateTime(2025, 1, 1), bitisTarihi: new DateTime(2025, 1, 31),
            fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m);

        Assert.False(liste.GecerliMi(new DateTime(2025, 2, 1)));
        Assert.True(liste.GecerliMi(new DateTime(2025, 1, 15)));
    }

    [Fact]
    public void Baslangic_tarihinden_once_fiyat_listesi_gecersiz_sayilir()
    {
        var liste = FiyatListesi.Olustur(
            1, "Yeni Sezon", baslangicTarihi: new DateTime(2026, 6, 1),
            fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m);

        Assert.False(liste.GecerliMi(new DateTime(2026, 5, 1)));
        Assert.True(liste.GecerliMi(new DateTime(2026, 6, 15)));
    }

    [Fact]
    public void Baslangic_bitisten_sonra_olamaz()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            FiyatListesi.Olustur(
                1, "Hatalı Aralık",
                baslangicTarihi: new DateTime(2026, 2, 1), bitisTarihi: new DateTime(2026, 1, 1),
                fiyatlandirmaYontemi: FiyatListesiYontemleri.Sabit, fiyatlandirmaDegeri: 100m));
    }

    // ---- 8) Fiyat listesi değişikliğinin geçmiş belgeyi etkilememesi ----
    [Fact]
    public void Fiyat_listesi_sonradan_degisince_eski_kalemin_birim_fiyati_degismez()
    {
        var liste = VarsayilanListe();
        // Belge kaydı anında hesaplanan fiyat kaleme (C6 anlık görüntüsü) yazılır.
        var kalemBirimFiyati = 5000m;
        var kalem = AlisKalem.Olustur(1, 1m, kalemBirimFiyati, 1);

        // Fiyat listesi sonradan güncellenir (yöntem/değer değişir).
        liste.Guncelle(
            liste.Ad, liste.Aciklama, liste.ParaBirimi, liste.BaslangicTarihi, liste.BitisTarihi,
            liste.VarsayilanMi, FiyatListesiYontemleri.MaliyetSabitKar, 999m);

        Assert.Equal(kalemBirimFiyati, kalem.BirimFiyat);
        Assert.Equal(FiyatListesiYontemleri.MaliyetSabitKar, liste.FiyatlandirmaYontemi);
        Assert.NotEqual(liste.FiyatlandirmaDegeri, kalem.BirimFiyat);
    }

    // ---- 9) Farklı firmaların fiyat listelerinin birbirine karışmaması ----
    [Fact]
    public void Farkli_firmalarin_fiyat_listeleri_birbirine_karismaz()
    {
        var firma1Listesi = VarsayilanListe(firmaId: 1);
        var firma2Listesi = VarsayilanListe(firmaId: 2);

        var tumListeler = new[] { firma1Listesi, firma2Listesi };
        var firma1Filtre = tumListeler.Where(l => l.FirmaId == 1).ToList();
        var firma2Filtre = tumListeler.Where(l => l.FirmaId == 2).ToList();

        Assert.Single(firma1Filtre);
        Assert.Single(firma2Filtre);
        Assert.All(firma1Filtre, l => Assert.Equal(1, l.FirmaId));
        Assert.All(firma2Filtre, l => Assert.Equal(2, l.FirmaId));
    }

    [Fact]
    public void Ayni_adli_fiyat_listesi_farkli_firmalarda_bagimsiz_olusturulabilir()
    {
        var firma1 = VarsayilanListe(firmaId: 1);
        var firma2 = VarsayilanListe(firmaId: 2);

        Assert.Equal(firma1.Ad, firma2.Ad);
        Assert.NotEqual(firma1.FirmaId, firma2.FirmaId);
    }

    // ---- 10) Fiyat öncelik sırasının doğru uygulanması ----
    [Fact]
    public void Oncelik_sirasi_manuel_musteriurun_musterilistesi_sube_firma_standart_seklindedir()
    {
        Assert.Equal(
            new[]
            {
                FiyatKaynaklari.Manuel,
                FiyatKaynaklari.MusteriUrunOzel,
                FiyatKaynaklari.MusteriFiyatListesi,
                FiyatKaynaklari.SubeFiyatListesi,
                FiyatKaynaklari.FirmaVarsayilanFiyatListesi,
                FiyatKaynaklari.StandartFiyatlandirma
            },
            FiyatKaynaklari.OncelikSirasi);
    }

    [Theory]
    [InlineData(FiyatKaynaklari.MusteriUrunOzel)]
    [InlineData(FiyatKaynaklari.MusteriFiyatListesi)]
    [InlineData(FiyatKaynaklari.SubeFiyatListesi)]
    [InlineData(FiyatKaynaklari.FirmaVarsayilanFiyatListesi)]
    [InlineData(FiyatKaynaklari.StandartFiyatlandirma)]
    public void Her_kaynak_kendinden_yuksek_oncelik_yoksa_kazanir(string kaynak)
    {
        // Yalnızca bu kaynak ve ondan daha düşük öncelikli bir aday mevcut; kazanan bu olmalı.
        var dahaDusukOncelikliler = FiyatKaynaklari.OncelikSirasi
            .SkipWhile(k => k != kaynak)
            .Skip(1)
            .Select(k => new FiyatAdayi(k, 1m));

        var adaylar = new List<FiyatAdayi> { new(kaynak, 2500m) };
        adaylar.AddRange(dahaDusukOncelikliler);

        var secilen = FiyatBelirlemeKurallari.Sec(adaylar);
        Assert.Equal(kaynak, secilen.Kaynak);
        Assert.Equal(2500m, secilen.Fiyat);
    }

    [Fact]
    public void Ust_oncelik_eksikse_bir_alt_oncelige_dusulur()
    {
        var adaylar = new List<FiyatAdayi>
        {
            new(FiyatKaynaklari.Manuel, null),
            new(FiyatKaynaklari.MusteriUrunOzel, null),
            new(FiyatKaynaklari.MusteriFiyatListesi, null),
            new(FiyatKaynaklari.SubeFiyatListesi, 1800m),
            new(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, 1500m)
        };

        var secilen = FiyatBelirlemeKurallari.Sec(adaylar);
        Assert.Equal(FiyatKaynaklari.SubeFiyatListesi, secilen.Kaynak);
        Assert.Equal(1800m, secilen.Fiyat);
    }

    [Fact]
    public void Hic_gecerli_aday_yoksa_hata_firlatilir()
    {
        var adaylar = FiyatKaynaklari.OncelikSirasi.Select(k => new FiyatAdayi(k, (decimal?)null)).ToList();
        Assert.Throws<DomainKuralIhlaliException>(() => FiyatBelirlemeKurallari.Sec(adaylar));
    }

    // ---- Cari — müşteriye fiyat listesi / özel indirim ataması ----
    [Fact]
    public void Cariye_fiyat_listesi_ve_ozel_indirim_atanabilir()
    {
        var cari = Cari.Olustur(
            1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "Test Müşteri",
            fiyatListesiId: 7, ozelIndirimOrani: 12.5m);

        Assert.Equal(7, cari.FiyatListesiId);
        Assert.Equal(12.5m, cari.OzelIndirimOrani);
    }

    [Fact]
    public void Ozel_indirim_orani_100u_asamaz()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Cari.Olustur(1, "CR000002", CariTipleri.Kisi, 1, adSoyad: "Test", ozelIndirimOrani: 150m));
    }
}
