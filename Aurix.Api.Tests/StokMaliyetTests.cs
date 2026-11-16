using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// C-18: Ürün maliyeti ve stok değerleme — ağırlıklı ortalama maliyet, maliyet bileşenleri
/// (has/işçilik/taş/diğer) ve brüt kâr hesaplama kuralları.
/// </summary>
public class StokMaliyetKurallariTests
{
    [Fact]
    public void Ilk_giris_maliyeti_dogrudan_birim_maliyet_olur()
    {
        var sonuc = StokMaliyetKurallari.AgirlikliOrtalamaHesapla(
            eskiMiktar: 0, eskiBirimMaliyet: 0, girisMiktar: 10, girisBirimMaliyeti: 1500);
        Assert.Equal(1500, sonuc);
    }

    [Fact]
    public void Farkli_maliyetli_ikinci_giris_agirlikli_ortalama_uretir()
    {
        // 10 adet @ 1500 + 10 adet @ 1700 => ortalama 1600
        var sonuc = StokMaliyetKurallari.AgirlikliOrtalamaHesapla(
            eskiMiktar: 10, eskiBirimMaliyet: 1500, girisMiktar: 10, girisBirimMaliyeti: 1700);
        Assert.Equal(1600, sonuc);
    }

    [Fact]
    public void Esit_olmayan_miktarlarda_agirlikli_ortalama_dogru_hesaplanir()
    {
        // 3 adet @ 1000 + 7 adet @ 2000 => (3000+14000)/10 = 1700
        var sonuc = StokMaliyetKurallari.AgirlikliOrtalamaHesapla(
            eskiMiktar: 3, eskiBirimMaliyet: 1000, girisMiktar: 7, girisBirimMaliyeti: 2000);
        Assert.Equal(1700, sonuc);
    }

    [Fact]
    public void Negatif_birim_maliyet_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            StokMaliyetKurallari.AgirlikliOrtalamaHesapla(0, 0, 1, -1));
    }

    [Fact]
    public void Giris_maliyeti_bilesenlerin_toplamidir()
    {
        var (birim, toplam) = StokMaliyetKurallari.GirisMaliyetiHesapla(
            miktar: 2, hasMaliyetiToplam: 1000, iscilikMaliyetiToplam: 200,
            tasMaliyetiToplam: 100, digerMaliyetToplam: 50);
        Assert.Equal(1350, toplam);
        Assert.Equal(675, birim);
    }

    [Fact]
    public void Cikis_maliyeti_birim_carpi_miktardir()
    {
        Assert.Equal(3400, StokMaliyetKurallari.CikisMaliyetiHesapla(1700, 2));
    }

    [Fact]
    public void Brut_kar_satis_eksi_maliyettir()
    {
        Assert.Equal(300, StokMaliyetKurallari.BrutKarHesapla(2000, 1700));
        Assert.Equal(-200, StokMaliyetKurallari.BrutKarHesapla(1500, 1700));
    }
}

public class StokMaliyetliHareketUygulaTests
{
    [Fact]
    public void Ilk_alis_girisi_ortalamayi_belirler()
    {
        var stok = Stok.Olustur(1, 2, 3, 10);
        var uygulanan = stok.MaliyetliHareketUygula(
            StokHareketTipleri.AlisGirisi, 10, null, null, girisBirimMaliyeti: 1500, guncelleyenKullaniciId: 10);
        Assert.Equal(1500, uygulanan);
        Assert.Equal(1500, stok.BirimMaliyet);
        Assert.Equal(10, stok.Miktar);
    }

    [Fact]
    public void Ikinci_alis_girisi_agirlikli_ortalamaya_gunceller()
    {
        var stok = Stok.Olustur(1, 2, 3, 10);
        stok.MaliyetliHareketUygula(StokHareketTipleri.AlisGirisi, 10, null, null, 1500, 10);
        var uygulanan = stok.MaliyetliHareketUygula(
            StokHareketTipleri.AlisGirisi, 10, null, null, girisBirimMaliyeti: 1700, guncelleyenKullaniciId: 10);
        Assert.Equal(1700, uygulanan); // hareketin kendi maliyeti
        Assert.Equal(1600, stok.BirimMaliyet); // yeni ortalama
        Assert.Equal(20, stok.Miktar);
    }

    [Fact]
    public void Cikis_hareketi_ortalamayi_degistirmez_ve_mevcut_ortalamayi_dondurur()
    {
        var stok = Stok.Olustur(1, 2, 3, 10);
        stok.MaliyetliHareketUygula(StokHareketTipleri.AlisGirisi, 10, null, null, 1500, 10);
        var uygulanan = stok.MaliyetliHareketUygula(
            StokHareketTipleri.SatisCikisi, 4, null, null, girisBirimMaliyeti: null, guncelleyenKullaniciId: 10);
        Assert.Equal(1500, uygulanan);
        Assert.Equal(1500, stok.BirimMaliyet); // değişmedi
        Assert.Equal(6, stok.Miktar);
    }

    [Fact]
    public void Maliyetsiz_manuel_giris_ortalamayi_degistirmez_ve_null_doner()
    {
        var stok = Stok.Olustur(1, 2, 3, 10);
        var uygulanan = stok.MaliyetliHareketUygula(
            StokHareketTipleri.ManuelGiris, 5, null, null, girisBirimMaliyeti: null, guncelleyenKullaniciId: 10);
        Assert.Null(uygulanan);
        Assert.Equal(0, stok.BirimMaliyet);
        Assert.Equal(5, stok.Miktar);
    }

    [Fact]
    public void Maliyetli_devir_girisi_ortalamayi_gunceller()
    {
        var stok = Stok.Olustur(1, 2, 3, 10);
        stok.MaliyetliHareketUygula(StokHareketTipleri.AlisGirisi, 10, null, null, 1000, 10);
        stok.MaliyetliHareketUygula(StokHareketTipleri.Devir, 10, null, null, 2000, 10);
        Assert.Equal(1500, stok.BirimMaliyet);
    }
}

public class StokHareketMaliyetTests
{
    [Fact]
    public void MaliyetSonucunuAta_birim_ve_toplami_hesaplar()
    {
        var hareket = StokHareket.Olustur(
            1, 2, 3, StokHareketTipleri.SatisCikisi, 4, DateTime.UtcNow, 10);
        hareket.MaliyetSonucunuAta(1500);
        Assert.Equal(1500, hareket.BirimMaliyet);
        Assert.Equal(6000, hareket.ToplamMaliyet);
    }

    [Fact]
    public void MaliyetSonucunuAta_null_ile_toplami_da_null_yapar()
    {
        var hareket = StokHareket.Olustur(
            1, 2, 3, StokHareketTipleri.ManuelGiris, 4, DateTime.UtcNow, 10);
        hareket.MaliyetSonucunuAta(null);
        Assert.Null(hareket.BirimMaliyet);
        Assert.Null(hareket.ToplamMaliyet);
    }

    [Fact]
    public void Olustur_maliyet_bilesenleriyle_kaydedilir()
    {
        var hareket = StokHareket.Olustur(
            1, 2, 3, StokHareketTipleri.AlisGirisi, 2, DateTime.UtcNow, 10,
            birimMaliyet: 675, hasMaliyeti: 1000, iscilikMaliyeti: 200,
            tasMaliyeti: 100, digerMaliyet: 50, kurDegeri: 32.5m);
        Assert.Equal(675, hareket.BirimMaliyet);
        Assert.Equal(1000, hareket.HasMaliyeti);
        Assert.Equal(200, hareket.IscilikMaliyeti);
        Assert.Equal(100, hareket.TasMaliyeti);
        Assert.Equal(50, hareket.DigerMaliyet);
        Assert.Equal(32.5m, hareket.KurDegeri);
    }

    [Fact]
    public void Olustur_negatif_maliyet_bileseni_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => StokHareket.Olustur(
            1, 2, 3, StokHareketTipleri.AlisGirisi, 2, DateTime.UtcNow, 10,
            birimMaliyet: -1));
    }
}

public class AlisKalemMaliyetTests
{
    [Fact]
    public void Tas_ve_diger_maliyet_satir_toplamina_dahildir()
    {
        var kalem = AlisKalem.Olustur(
            urunId: 1, miktar: 2, birimFiyat: 1000, siraNo: 1,
            iscilikTutari: 50, tasMaliyeti: 30, digerMaliyet: 10);
        // (1000+50+30+10) * 2 = 2180
        Assert.Equal(2180, kalem.SatirToplami);
        Assert.Equal(30, kalem.TasMaliyeti);
        Assert.Equal(10, kalem.DigerMaliyet);
    }

    [Fact]
    public void Negatif_tas_maliyeti_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            AlisKalem.Olustur(1, 1, 100, 1, tasMaliyeti: -5));
    }

    [Fact]
    public void Varsayilan_tas_ve_diger_sifirdir()
    {
        var kalem = AlisKalem.Olustur(1, 1, 100, 1);
        Assert.Equal(0, kalem.TasMaliyeti);
        Assert.Equal(0, kalem.DigerMaliyet);
    }
}

public class SatisKalemMaliyetTests
{
    [Fact]
    public void MaliyetSonucunuAta_brut_kari_hesaplar()
    {
        var kalem = SatisKalem.Olustur(urunId: 1, miktar: 2, birimFiyat: 1000, siraNo: 1, iscilikTutari: 50);
        // satisTutari = 2*1000 + 2*50 - 0 = 2100; maliyet 1500 => brütKar 600
        kalem.MaliyetSonucunuAta(1500);
        Assert.Equal(1500, kalem.Maliyet);
        Assert.Equal(600, kalem.BrutKar);
    }

    [Fact]
    public void MaliyetSonucunuAta_null_ile_brut_kar_da_null_olur()
    {
        var kalem = SatisKalem.Olustur(urunId: 1, miktar: 2, birimFiyat: 1000, siraNo: 1);
        kalem.MaliyetSonucunuAta(null);
        Assert.Null(kalem.Maliyet);
        Assert.Null(kalem.BrutKar);
    }

    [Fact]
    public void Indirim_brut_kari_dusurur()
    {
        var kalem = SatisKalem.Olustur(urunId: 1, miktar: 1, birimFiyat: 1000, siraNo: 1, indirimTutari: 100);
        kalem.MaliyetSonucunuAta(700);
        // satisTutari = 1000 - 100 = 900; brütKar = 900-700 = 200
        Assert.Equal(200, kalem.BrutKar);
    }
}

/// <summary>C-18: migration 96'nın yapısını ve shipped migrationların değişmediğini doğrular.</summary>
public class StokMaliyetMigrationTests
{
    [Fact]
    public void Gomulu_096_StokMaliyet_kolonlarini_icerir()
    {
        var h = Aurix.Infrastructure.FirmaDatabase.Migrasyon.FirmaMigrasyonKayitDefteri.Gomulu
            .Single(m => m.Versiyon == 96);
        Assert.Equal("096_StokMaliyet", h.MigrationAdi);
        Assert.Contains("\"Stok\" ADD COLUMN IF NOT EXISTS \"BirimMaliyet\"", h.Sql);
        Assert.Contains("\"StokHareket\" ADD COLUMN IF NOT EXISTS \"BirimMaliyet\"", h.Sql);
        Assert.Contains("\"StokHareket\" ADD COLUMN IF NOT EXISTS \"ToplamMaliyet\"", h.Sql);
        Assert.Contains("\"StokHareket\" ADD COLUMN IF NOT EXISTS \"KurDegeri\"", h.Sql);
        Assert.Contains("\"AlisKalem\" ADD COLUMN IF NOT EXISTS \"TasMaliyeti\"", h.Sql);
        Assert.Contains("\"AlisKalem\" ADD COLUMN IF NOT EXISTS \"DigerMaliyet\"", h.Sql);
        Assert.Contains("\"SatisKalem\" ADD COLUMN IF NOT EXISTS \"Maliyet\"", h.Sql);
        Assert.Contains("\"SatisKalem\" ADD COLUMN IF NOT EXISTS \"BrutKar\"", h.Sql);
    }

    [Fact]
    public void Migration_95_degismedi()
    {
        var kayitlar = Aurix.Infrastructure.FirmaDatabase.Migrasyon.FirmaMigrasyonKayitDefteri.Gomulu;
        var m95 = kayitlar.Single(m => m.Versiyon == 95);
        Assert.Equal("095_BankaHesap", m95.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"BankaHesap\"", m95.Sql);
    }
}
