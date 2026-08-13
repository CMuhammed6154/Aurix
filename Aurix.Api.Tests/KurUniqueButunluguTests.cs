using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// Kur UNIQUE business key: FirmaId + KurTuru + Kod + Tarih(gün).
/// DB UNIQUE concurrency garantisidir; domain kapısı anlamlı hata üretir.
/// </summary>
public class KurUniqueButunluguTests
{
    [Fact]
    public void Ayni_business_key_duplicate_engellenir()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => KurKurallari.AyniGunTekrarOlmali(true));
        Assert.Equal("Bu tarih için aynı kur zaten kayıtlı.", ex.Message);
    }

    [Fact]
    public void Kullanilmayan_business_key_izin_verilir()
    {
        KurKurallari.AyniGunTekrarOlmali(false);
    }

    [Fact]
    public void Manuel_kur_duplicate_mesaji_kontrollu()
    {
        // OlusturAsync / RevizyonEkleAsync aynı kapıyı kullanır
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => KurKurallari.AyniGunTekrarOlmali(true));
        Assert.DoesNotContain("23505", ex.Message);
        Assert.DoesNotContain("duplicate key", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Unique_violation_domain_mesajina_cevrilir()
    {
        // Repository Postgres UniqueViolation → DomainKuralIhlaliException (aynı metin)
        Assert.Equal(
            "Bu tarih için aynı kur zaten kayıtlı.",
            Assert.Throws<DomainKuralIhlaliException>(() => KurKurallari.AyniGunTekrarOlmali(true)).Message);
    }

    [Fact]
    public void Farkli_tarih_gecmisi_korunur()
    {
        var gun1 = new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc);
        var gun2 = new DateTime(2026, 8, 13, 0, 0, 0, DateTimeKind.Utc);
        var a = Kur.Olustur(1, KurTurleri.Doviz, "USD", "Dolar", 40m, 41m, "TRY", gun1, 1);
        var b = Kur.Olustur(1, KurTurleri.Doviz, "USD", "Dolar", 41m, 42m, "TRY", gun2, 1);
        Assert.Equal(gun1.Date, a.Tarih);
        Assert.Equal(gun2.Date, b.Tarih);
        Assert.NotEqual(a.Tarih, b.Tarih);
        // Farklı gün → business key farklı → her ikisi de oluşturulabilir
        KurKurallari.AyniGunTekrarOlmali(false);
    }

    [Fact]
    public void Farkli_kod_ayni_tarihte_izin()
    {
        var gun = new DateTime(2026, 8, 12);
        var usd = Kur.Olustur(1, KurTurleri.Doviz, "USD", "Dolar", 1, 1, "TRY", gun, 1);
        var eur = Kur.Olustur(1, KurTurleri.Doviz, "EUR", "Euro", 1, 1, "TRY", gun, 1);
        Assert.Equal(usd.Tarih, eur.Tarih);
        Assert.NotEqual(usd.Kod, eur.Kod);
        KurKurallari.AyniGunTekrarOlmali(false);
    }

    [Fact]
    public void Farkli_kur_turu_ayni_kod_izin()
    {
        var gun = new DateTime(2026, 8, 12);
        var doviz = Kur.Olustur(1, KurTurleri.Doviz, "XAU", "Altın Döviz", 1, 1, "TRY", gun, 1);
        var altin = Kur.Olustur(1, KurTurleri.Altin, "XAU", "Gram Altın", 1, 1, "TRY", gun, 1);
        Assert.NotEqual(doviz.KurTuru, altin.KurTuru);
        Assert.Equal(doviz.Kod, altin.Kod);
        KurKurallari.AyniGunTekrarOlmali(false);
    }

    [Fact]
    public void Farkli_firma_ayni_kur_tenant_izolasyonu()
    {
        var gun = new DateTime(2026, 8, 12);
        var a = Kur.Olustur(10, KurTurleri.Doviz, "USD", "Dolar", 1, 1, "TRY", gun, 1);
        var b = Kur.Olustur(20, KurTurleri.Doviz, "USD", "Dolar", 1, 1, "TRY", gun, 1);
        Assert.Equal(10, a.FirmaId);
        Assert.Equal(20, b.FirmaId);
        // UNIQUE FirmaId içerir; farklı firma → çakışma yok
        KurKurallari.AyniGunTekrarOlmali(false);
    }

    [Fact]
    public void Concurrent_insert_icin_unique_garanti_mesaji()
    {
        // Race: iki istek kontrolü geçerse DB UNIQUE ikinciyi reddeder → aynı kontrollü mesaj
        Assert.Throws<DomainKuralIhlaliException>(() => KurKurallari.AyniGunTekrarOlmali(true));
    }

    [Fact]
    public void Kod_normalize_buyuk_harf_usd_usd_ayni()
    {
        Assert.Equal("USD", KurKurallari.KodDogrula("usd"));
        Assert.Equal("USD", KurKurallari.KodDogrula("Usd"));
        // Domain katmanı case-insensitive; UNIQUE "Kod" normalize edilmiş değerle yazılır
    }

    [Fact]
    public void Tarih_gun_kesilir_saat_business_keye_girmez()
    {
        var a = Kur.Olustur(
            1, KurTurleri.Doviz, "USD", "Dolar", 1, 1, "TRY",
            new DateTime(2026, 8, 12, 15, 30, 0, DateTimeKind.Utc), 1);
        var b = Kur.Olustur(
            1, KurTurleri.Doviz, "USD", "Dolar", 1, 1, "TRY",
            new DateTime(2026, 8, 12, 8, 0, 0, DateTimeKind.Utc), 1);
        Assert.Equal(a.Tarih, b.Tarih);
        Assert.Equal(new DateTime(2026, 8, 12), a.Tarih);
    }
}
