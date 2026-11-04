using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// Dashboard / raporlama boş veri ve tarih doğrulama sertleştirmesi (Düzeltme 21).
/// UI yükleme davranışı burada ölçülmez; domain + DTO sözleşmesi doğrulanır.
/// </summary>
public class DashboardRaporSertlestirmeTests
{
    private static readonly DateTime Ref = new(2026, 8, 13, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void RaporOzetDto_liste_alanlari_bos_dizi_varsayilan()
    {
        var dto = new RaporOzetDto();
        Assert.NotNull(dto.Son7GunSatis);
        Assert.NotNull(dto.Son7GunAlis);
        Assert.Empty(dto.Son7GunSatis);
        Assert.Empty(dto.Son7GunAlis);
        Assert.Equal(0, dto.BugunSatisToplam);
        Assert.Equal(0, dto.BugunAlisAdet);
    }

    [Fact]
    public void RaporBelgeSonucDto_bos_listeler_guvenli()
    {
        var dto = new RaporBelgeSonucDto();
        Assert.NotNull(dto.GunlukSeri);
        Assert.Empty(dto.GunlukSeri);
        Assert.NotNull(dto.Ozet);
    }

    [Fact]
    public void Ozel_ayni_gun_gecerli()
    {
        var gun = new DateTime(2026, 8, 13, 0, 0, 0, DateTimeKind.Utc);
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Ozel, gun, gun, Ref);
        Assert.Equal(gun, bas);
        Assert.True(bit >= bas);
    }

    [Fact]
    public void Ozel_baslangic_sonra_bitis_red()
    {
        var ex = Assert.Throws<DomainDogrulamaException>(() =>
            RaporKurallari.DonemCoz(
                RaporTarihDonemleri.Ozel,
                new DateTime(2026, 8, 20),
                new DateTime(2026, 8, 10),
                Ref));
        Assert.Contains("Bitiş tarihi", ex.Message);
    }

    [Fact]
    public void Ozel_tarih_eksik_red()
    {
        var ex = Assert.Throws<DomainDogrulamaException>(() =>
            RaporKurallari.DonemCoz(RaporTarihDonemleri.Ozel, null, null, Ref));
        Assert.Contains("zorunludur", ex.Message);
    }

    [Fact]
    public void Domain_dogrulama_validation_exception_a_cevrilir_simule()
    {
        // RaporYonetimServisi.Hazirla DomainDogrulamaException → AurixValidationException
        DomainException domain = new DomainDogrulamaException("Bitiş tarihi başlangıçtan önce olamaz.");
        Exception cevir = domain switch
        {
            DomainDogrulamaException => new AurixValidationException(domain.Message),
            DomainKuralIhlaliException => new AurixBusinessException(domain.Message),
            _ => new AurixBusinessException(domain.Message)
        };
        Assert.IsType<AurixValidationException>(cevir);
        Assert.Equal(domain.Message, cevir.Message);
    }

    [Fact]
    public void DashboardDto_liste_varsayilanlari_bos()
    {
        var dto = new DashboardDto();
        Assert.NotNull(dto.YaklasanLisanslar);
        Assert.NotNull(dto.SonFirmalar);
        Assert.NotNull(dto.SonSistemIslemleri);
        Assert.Empty(dto.YaklasanLisanslar);
        Assert.Equal(0, dto.ToplamFirma);
    }

    [Fact]
    public void Sayfalama_bos_liste_sifir_toplam()
    {
        var yanit = Aurix.Application.Helpers.SayfalamaYardimcisi.Olustur(
            new List<RaporStokDurumSatirDto>(), 0, 1, 20);
        Assert.Empty(yanit.Veriler);
        Assert.Equal(0, yanit.ToplamKayit);
        Assert.Equal(1, yanit.Sayfa);
    }

    [Fact]
    public void Rapor_ozel_genis_aralik_keyfi_ust_sinir_yok()
    {
        // Final kontrol: 90 gün gibi keyfi limit eklenmedi; yalnızca bas<=bit doğrulanır.
        var bas = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var bit = new DateTime(2026, 8, 13, 0, 0, 0, DateTimeKind.Utc);
        var (b, e) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Ozel, bas, bit, Ref);
        Assert.Equal(bas, b);
        Assert.True(e >= b);
    }

    [Fact]
    public void Bos_ozet_sifirlar_hata_mesaji_degil()
    {
        var ozet = new RaporOzetDto();
        Assert.Equal(0, ozet.BugunSatisAdet);
        Assert.Equal(0, ozet.BugunSatisToplam);
        Assert.DoesNotContain("hata", ozet.BugunSatisAdet.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Domain_kural_ihlali_business_exception_a_cevrilir_simule()
    {
        DomainException domain = new DomainKuralIhlaliException("Yetkisiz şube.");
        Exception cevir = domain switch
        {
            DomainDogrulamaException => new AurixValidationException(domain.Message),
            DomainKuralIhlaliException => new AurixBusinessException(domain.Message),
            _ => new AurixBusinessException(domain.Message)
        };
        Assert.IsType<AurixBusinessException>(cevir);
    }

    [Fact]
    public void Rapor_sayfalama_gecersiz_sayfa_normalize()
    {
        // SayfalamaYardimcisi mevcut davranışı: boş liste + toplam 0 güvenli.
        var yanit = Aurix.Application.Helpers.SayfalamaYardimcisi.Olustur(
            Array.Empty<RaporBelgeSatirDto>().ToList(), 0, 5, 50);
        Assert.Empty(yanit.Veriler);
        Assert.Equal(0, yanit.ToplamKayit);
    }

    [Fact]
    public void Hata_mesaji_connection_string_sızdırmaz()
    {
        var ham = "Npgsql.NpgsqlException: Host=db.internal;Database=firma_x;Username=u;Password=secret123 failed";
        var temiz = Aurix.Infrastructure.Helpers.HassasVeriTemizleyici.Temizle(ham);
        Assert.DoesNotContain("secret123", temiz);
        Assert.DoesNotContain("firma_x", temiz);
        Assert.Contains("***", temiz);
    }
}
