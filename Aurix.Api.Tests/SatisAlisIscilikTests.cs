using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

public class SatisAlisIscilikTests
{
    [Fact]
    public void Satis_iscilik_sifirken_mevcut_hesaplama_degismez()
    {
        var s = SatisKurallari.SatirToplamiHesapla(2, 100, 20);
        Assert.Equal(180m, s);
    }

    [Fact]
    public void Alis_iscilik_sifirken_mevcut_hesaplama_degismez()
    {
        var s = AlisKurallari.SatirToplamiHesapla(2, 100, 20);
        Assert.Equal(180m, s);
    }

    [Fact]
    public void Satis_iscilik_pozitifken_toplama_dahil_edilir()
    {
        var s = SatisKurallari.SatirToplamiHesapla(1, 100, 0, null, 20);
        Assert.Equal(120m, s);
    }

    [Fact]
    public void Satis_birden_fazla_adette_iscilik_dogru_carpilir()
    {
        var s = SatisKurallari.SatirToplamiHesapla(3, 100, 0, null, 20);
        Assert.Equal(360m, s);
    }

    [Fact]
    public void Satis_indirim_ve_kdv_ile_iscilik_dogru_hesaplanir()
    {
        // mal: 2*100=200, işçilik: 2*20=40, brüt: 240, indirim: 40 -> net: 200, KDV %10 -> 220
        var s = SatisKurallari.SatirToplamiHesapla(2, 100, 40, 10, 20);
        Assert.Equal(220m, s);
    }

    [Fact]
    public void Alis_indirim_ve_kdv_ile_iscilik_dogru_hesaplanir()
    {
        var s = AlisKurallari.SatirToplamiHesapla(2, 100, 40, 10, 20);
        Assert.Equal(220m, s);
    }

    [Fact]
    public void Iscilik_satir_toplaminda_tek_sefer_sayilir_belge_toplaminda_tekrar_eklenmez()
    {
        var satir = SatisKurallari.SatirToplamiHesapla(1, 100, 0, null, 20);
        Assert.Equal(120m, satir);

        var (ara, genel) = SatisKurallari.BelgeToplamiHesapla([satir], 0);
        Assert.Equal(120m, ara);
        Assert.Equal(120m, genel);
    }

    [Fact]
    public void Negatif_iscilik_red()
    {
        Assert.Throws<DomainDogrulamaException>(
            () => SatisKurallari.SatirToplamiHesapla(1, 100, 0, null, -5));
        Assert.Throws<DomainDogrulamaException>(
            () => AlisKurallari.SatirToplamiHesapla(1, 100, 0, null, -5));
    }

    [Fact]
    public void SatisKalem_olustur_iscilik_tutarini_kaleme_sabitler()
    {
        var kalem = SatisKalem.Olustur(
            urunId: 1, miktar: 1, birimFiyat: 100, siraNo: 1, iscilikTutari: 20);

        Assert.Equal(20m, kalem.IscilikTutari);
        Assert.Equal(120m, kalem.SatirToplami);
    }

    [Fact]
    public void AlisKalem_olustur_iscilik_tutarini_kaleme_sabitler()
    {
        var kalem = AlisKalem.Olustur(
            urunId: 1, miktar: 1, birimFiyat: 100, siraNo: 1, iscilikTutari: 20);

        Assert.Equal(20m, kalem.IscilikTutari);
        Assert.Equal(120m, kalem.SatirToplami);
    }

    [Fact]
    public void Urun_kartindaki_iscilik_degisse_de_onceden_olusturulan_kalem_sabit_kalir()
    {
        // Belge oluşturulduğu andaki ürün kartı işçiliği (20) kaleme sabitlenir.
        var eskiKalem = SatisKalem.Olustur(
            urunId: 1, miktar: 1, birimFiyat: 100, siraNo: 1, iscilikTutari: 20);

        // Ürün kartı işçiliği sonradan 50'ye çıksa bile eski kalem değişmez;
        // yeni bir belge/kalem oluşturulduğunda güncel değer kullanılır.
        var yeniKalem = SatisKalem.Olustur(
            urunId: 1, miktar: 1, birimFiyat: 100, siraNo: 1, iscilikTutari: 50);

        Assert.Equal(20m, eskiKalem.IscilikTutari);
        Assert.Equal(120m, eskiKalem.SatirToplami);
        Assert.Equal(50m, yeniKalem.IscilikTutari);
        Assert.Equal(150m, yeniKalem.SatirToplami);
    }

    [Fact]
    public void Yazma_dtolarinda_backend_otoritesindeki_toplam_alanlari_yok()
    {
        Assert.Null(typeof(SatisOlusturDto).GetProperty("AraToplam"));
        Assert.Null(typeof(SatisOlusturDto).GetProperty("GenelToplam"));
        Assert.Null(typeof(SatisKalemOlusturDto).GetProperty("SatirToplami"));
        Assert.Null(typeof(SatisGuncelleDto).GetProperty("GenelToplam"));

        Assert.Null(typeof(AlisOlusturDto).GetProperty("AraToplam"));
        Assert.Null(typeof(AlisOlusturDto).GetProperty("GenelToplam"));
        Assert.Null(typeof(AlisKalemOlusturDto).GetProperty("SatirToplami"));
        Assert.Null(typeof(AlisGuncelleDto).GetProperty("GenelToplam"));
    }

    [Fact]
    public void Kalem_olustur_dtolari_opsiyonel_iscilik_alani_tasir()
    {
        Assert.NotNull(typeof(SatisKalemOlusturDto).GetProperty("IscilikTutari"));
        Assert.NotNull(typeof(AlisKalemOlusturDto).GetProperty("IscilikTutari"));
    }
}
