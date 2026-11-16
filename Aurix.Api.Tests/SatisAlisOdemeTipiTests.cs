using Aurix.Application.DTOs;
using Aurix.Application.Validators;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;
using FluentValidation.TestHelper;

namespace Aurix.Api.Tests;

/// <summary>
/// C-15: Satış/Alış ödeme yöntemleri Nakit'in dışına (Havale/EFT, Kredi Kartı, Diğer) genişletildi.
/// </summary>
public class SatisAlisOdemeTipiTests
{
    [Fact]
    public void Satis_odeme_tipleri_dort_secenek_icerir()
    {
        Assert.Equal(
            new[] { "Nakit", "HavaleEft", "KrediKarti", "Diger" },
            SatisOdemeTipleri.Tum);
    }

    [Fact]
    public void Alis_odeme_tipleri_dort_secenek_icerir()
    {
        Assert.Equal(
            new[] { "Nakit", "HavaleEft", "KrediKarti", "Diger" },
            AlisOdemeTipleri.Tum);
    }

    [Theory]
    [InlineData("Nakit")]
    [InlineData("HavaleEft")]
    [InlineData("KrediKarti")]
    [InlineData("Diger")]
    public void SatisOdeme_olustur_her_turde_basarili(string tip)
    {
        var odeme = SatisOdeme.Olustur(
            kasaId: 1,
            tutar: 100m,
            paraBirimi: "TRY",
            kasaParaBirimi: "TRY",
            kasaTutari: 100m,
            kurDegeri: null,
            odemeTipi: tip);

        Assert.Equal(tip, odeme.OdemeTipi);
    }

    [Theory]
    [InlineData("Nakit")]
    [InlineData("HavaleEft")]
    [InlineData("KrediKarti")]
    [InlineData("Diger")]
    public void AlisOdeme_olustur_her_turde_basarili(string tip)
    {
        var odeme = AlisOdeme.Olustur(
            kasaId: 1,
            tutar: 100m,
            paraBirimi: "TRY",
            kasaParaBirimi: "TRY",
            kasaTutari: 100m,
            kurDegeri: null,
            odemeTipi: tip);

        Assert.Equal(tip, odeme.OdemeTipi);
    }

    [Fact]
    public void SatisOdeme_odemeTipi_verilmezse_varsayilan_Nakit()
    {
        // Geriye dönük uyumluluk (madde 12): odemeTipi verilmeden çağrılan mevcut kod yolları bozulmaz.
        var odeme = SatisOdeme.Olustur(1, 100m, "TRY", "TRY", 100m, null);
        Assert.Equal(SatisOdemeTipleri.Nakit, odeme.OdemeTipi);
    }

    [Fact]
    public void AlisOdeme_odemeTipi_verilmezse_varsayilan_Nakit()
    {
        var odeme = AlisOdeme.Olustur(1, 100m, "TRY", "TRY", 100m, null);
        Assert.Equal(AlisOdemeTipleri.Nakit, odeme.OdemeTipi);
    }

    [Fact]
    public void SatisOdeme_gecersiz_tip_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            SatisOdeme.Olustur(1, 100m, "TRY", "TRY", 100m, null, odemeTipi: "Bitcoin"));
    }

    [Fact]
    public void AlisOdeme_gecersiz_tip_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            AlisOdeme.Olustur(1, 100m, "TRY", "TRY", 100m, null, odemeTipi: "Bitcoin"));
    }

    [Theory]
    [InlineData("Nakit")]
    [InlineData("HavaleEft")]
    [InlineData("KrediKarti")]
    [InlineData("Diger")]
    public async Task SatisOdemeOlusturDto_validator_yeni_tipleri_kabul_eder(string tip)
    {
        var v = new SatisOdemeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new SatisOdemeOlusturDto
        {
            OdemeTipi = tip,
            KasaId = 1,
            Tutar = 100m,
        });
        sonuc.ShouldNotHaveValidationErrorFor(x => x.OdemeTipi);
    }

    [Theory]
    [InlineData("Nakit")]
    [InlineData("HavaleEft")]
    [InlineData("KrediKarti")]
    [InlineData("Diger")]
    public async Task AlisOdemeOlusturDto_validator_yeni_tipleri_kabul_eder(string tip)
    {
        var v = new AlisOdemeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new AlisOdemeOlusturDto
        {
            OdemeTipi = tip,
            KasaId = 1,
            Tutar = 100m,
        });
        sonuc.ShouldNotHaveValidationErrorFor(x => x.OdemeTipi);
    }

    [Fact]
    public async Task SatisOdemeOlusturDto_validator_gecersiz_tipi_reddeder()
    {
        var v = new SatisOdemeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new SatisOdemeOlusturDto
        {
            OdemeTipi = "Bitcoin",
            KasaId = 1,
            Tutar = 100m,
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.OdemeTipi);
    }

    [Fact]
    public void Migration_094_satis_alis_odeme_tipi_check_genisletildi()
    {
        var kok = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "..",
            "Aurix.Infrastructure", "FirmaDatabase", "Migrasyon", "FirmaMigrasyonKayitDefteri.cs"));
        var kaynak = File.ReadAllText(kok);

        Assert.Contains("094_SatisAlisOdemeTipiGenislet", kaynak);
        Assert.Contains(
            "CHECK (\"OdemeTipi\" IN ('Nakit', 'HavaleEft', 'KrediKarti', 'Diger'))",
            kaynak);

        // 060_Satis / 070_Alis (shipped) değiştirilmemeli — orijinal kısıtları hâlâ 'Nakit' ile sınırlı.
        Assert.Contains("CONSTRAINT \"CK_SatisOdeme_OdemeTipi\" CHECK (\"OdemeTipi\" IN ('Nakit'))", kaynak);
        Assert.Contains("CONSTRAINT \"CK_AlisOdeme_OdemeTipi\" CHECK (\"OdemeTipi\" IN ('Nakit'))", kaynak);
    }
}
