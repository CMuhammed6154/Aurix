using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class KurDomainKurallariTests
{
    [Fact]
    public void Doviz_kur_olustur()
    {
        var k = Kur.Olustur(1, KurTurleri.Doviz, "usd", "Amerikan Doları", 40m, 40.5m, "try", DateTime.UtcNow, 5);
        Assert.Equal("USD", k.Kod);
        Assert.Equal("TRY", k.ParaBirimi);
        Assert.Equal(KurKaynaklari.Manuel, k.Kaynak);
        Assert.Equal(40m, k.Alis);
        Assert.Equal(40.5m, k.Satis);
    }

    [Fact]
    public void Altin_kur_olustur()
    {
        var k = Kur.Olustur(1, KurTurleri.Altin, "A22", "22 Ayar", 3500m, 3520m, "TRY", DateTime.UtcNow.Date, 1);
        Assert.Equal(KurTurleri.Altin, k.KurTuru);
        Assert.Equal("A22", k.Kod);
    }

    [Fact]
    public void Dovizde_ayar_baglantisi_yasak()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 1, 1, "TRY", DateTime.UtcNow, 1, ayarId: 9));
    }

    [Fact]
    public void Has_hesap_milyem()
    {
        var has = KurKurallari.HasHesapla(10m, 0.916667m);
        Assert.Equal(9.166670m, has);
    }

    [Fact]
    public void Has_22_ayar()
    {
        var oran = KurKurallari.AyarOraniHesapla(22);
        Assert.Equal(Math.Round(22m / 24m, 6, MidpointRounding.AwayFromZero), oran);
        var has = KurKurallari.HasHesaplaAyarSayisindan(12m, 22);
        Assert.Equal(KurKurallari.HasHesapla(12m, oran), has);
    }

    [Fact]
    public void Has_18_ve_14_ayar()
    {
        Assert.Equal(KurKurallari.AyarOraniHesapla(18), Math.Round(18m / 24m, 6, MidpointRounding.AwayFromZero));
        Assert.Equal(KurKurallari.AyarOraniHesapla(14), Math.Round(14m / 24m, 6, MidpointRounding.AwayFromZero));
        var h18 = KurKurallari.HasHesaplaAyarSayisindan(24m, 18);
        Assert.Equal(18m, h18);
        var h14 = KurKurallari.HasHesaplaAyarSayisindan(24m, 14);
        Assert.Equal(KurKurallari.HasHesapla(24m, KurKurallari.AyarOraniHesapla(14)), h14);
    }

    [Fact]
    public void Decimal_hassasiyet_6()
    {
        var yuvarla = KurKurallari.KurYuvarla(40.123456789m);
        Assert.Equal(40.123457m, yuvarla);
    }

    [Fact]
    public void Para_birimi_genisletilebilir()
    {
        Assert.Equal("GBP", KurParaBirimleri.Dogrula("gbp"));
        Assert.Contains("GBP", KurParaBirimleri.Onerilen);
        Assert.Throws<DomainDogrulamaException>(() => KurParaBirimleri.Dogrula("US"));
    }

    [Fact]
    public void Negatif_kur_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Kur.Olustur(1, KurTurleri.Doviz, "EUR", "Euro", -1, 1, "TRY", DateTime.UtcNow, 1));
    }

    [Fact]
    public void AyniGunTekrarOlmali_duplicate_red()
    {
        KurKurallari.AyniGunTekrarOlmali(false);
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => KurKurallari.AyniGunTekrarOlmali(true));
        Assert.Equal("Bu tarih için aynı kur zaten kayıtlı.", ex.Message);
    }
}
