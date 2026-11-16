using Aurix.Application.DTOs;
using Aurix.Application.Validators;
using FluentValidation.TestHelper;

namespace Aurix.Api.Tests;

/// <summary>
/// C-10: Admin API (SistemYoneticisi) tarafındaki FluentValidation validator'ları — önceden
/// controller içine dağınık yazılmış veya hiç olmayan kontroller buraya taşındı.
/// </summary>
public class AdminValidasyonTests
{
    [Fact]
    public async Task LisansOlustur_gecersiz_firmaId_hata()
    {
        var v = new LisansOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansOlusturDto
        {
            FirmaId = 0,
            LisansPaketiId = Guid.NewGuid(),
            BaslangicTarihi = new DateOnly(2026, 1, 1),
            BitisTarihi = new DateOnly(2026, 12, 31)
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.FirmaId);
    }

    [Fact]
    public async Task LisansOlustur_bos_paket_hata()
    {
        var v = new LisansOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansOlusturDto
        {
            FirmaId = 1,
            LisansPaketiId = Guid.Empty,
            BaslangicTarihi = new DateOnly(2026, 1, 1),
            BitisTarihi = new DateOnly(2026, 12, 31)
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.LisansPaketiId);
    }

    [Fact]
    public async Task LisansOlustur_bitis_baslangictan_once_hata()
    {
        var v = new LisansOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansOlusturDto
        {
            FirmaId = 1,
            LisansPaketiId = Guid.NewGuid(),
            BaslangicTarihi = new DateOnly(2026, 12, 31),
            BitisTarihi = new DateOnly(2026, 1, 1)
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.BitisTarihi);
    }

    [Fact]
    public async Task LisansOlustur_gecerli_kayit_hatasiz()
    {
        var v = new LisansOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansOlusturDto
        {
            FirmaId = 1,
            LisansPaketiId = Guid.NewGuid(),
            BaslangicTarihi = new DateOnly(2026, 1, 1),
            BitisTarihi = new DateOnly(2026, 12, 31)
        });
        sonuc.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(100_001)]
    public async Task LisansPaketiOlustur_sinir_disi_kullanici_sayisi_hata(int maksKullanici)
    {
        var v = new LisansPaketiOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansPaketiOlusturDto
        {
            PaketAdi = "Standart",
            MaksimumKullaniciSayisi = maksKullanici,
            MaksimumSubeSayisi = 5
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.MaksimumKullaniciSayisi);
    }

    [Fact]
    public async Task LisansPaketiOlustur_bos_ad_hata()
    {
        var v = new LisansPaketiOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansPaketiOlusturDto
        {
            PaketAdi = "",
            MaksimumKullaniciSayisi = 5,
            MaksimumSubeSayisi = 5
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.PaketAdi);
    }

    [Fact]
    public async Task LisansPaketiOlustur_gecerli_kayit_hatasiz()
    {
        var v = new LisansPaketiOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new LisansPaketiOlusturDto
        {
            PaketAdi = "Standart",
            Aciklama = "Küçük işletmeler için",
            MaksimumKullaniciSayisi = 5,
            MaksimumSubeSayisi = 2
        });
        sonuc.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task SistemYoneticisiOlustur_gecersiz_email_hata()
    {
        var v = new SistemYoneticisiOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemYoneticisiOlusturDto
        {
            AdSoyad = "Ali Veli",
            Email = "gecersiz-email",
            Sifre = "Abc12345"
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public async Task SistemYoneticisiOlustur_kisa_sifre_hata()
    {
        var v = new SistemYoneticisiOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemYoneticisiOlusturDto
        {
            AdSoyad = "Ali Veli",
            Email = "ali@ornek.com",
            Sifre = "123"
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Sifre);
    }

    [Fact]
    public async Task SistemYoneticisiGuncelle_bos_sifre_opsiyonel_hatasiz()
    {
        var v = new SistemYoneticisiGuncelleDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemYoneticisiGuncelleDto
        {
            AdSoyad = "Ali Veli",
            Email = "ali@ornek.com",
            Sifre = null,
            AktifMi = true
        });
        sonuc.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task SistemYoneticisiGuncelle_doldurulan_kisa_sifre_hata()
    {
        var v = new SistemYoneticisiGuncelleDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemYoneticisiGuncelleDto
        {
            AdSoyad = "Ali Veli",
            Email = "ali@ornek.com",
            Sifre = "123",
            AktifMi = true
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Sifre);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(3651)]
    public async Task SistemAyarGuncelle_sinir_disi_lisans_suresi_hata(int sure)
    {
        var v = new SistemAyarGuncelleDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemAyarGuncelleDto
        {
            SistemAdi = "Aurix",
            VarsayilanLisansSuresi = sure
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.VarsayilanLisansSuresi);
    }

    [Fact]
    public async Task SistemAyarGuncelle_bos_ad_hata()
    {
        var v = new SistemAyarGuncelleDtoValidator();
        var sonuc = await v.TestValidateAsync(new SistemAyarGuncelleDto
        {
            SistemAdi = "",
            VarsayilanLisansSuresi = 365
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.SistemAdi);
    }

    [Fact]
    public async Task FirmaGuncelle_bos_veritabaniAdi_hata()
    {
        var v = new FirmaGuncelleDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaGuncelleDto
        {
            FirmaAdi = "Demo Kuyumculuk",
            AltAlanAdi = "demo",
            VeritabaniAdi = ""
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.VeritabaniAdi);
    }

    [Theory]
    [InlineData("1234567890")]
    [InlineData("12345678901")]
    public async Task FirmaSubeOlustur_gecerli_vergiNo_hatasiz(string vergiNo)
    {
        var v = new FirmaSubeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaSubeOlusturDto
        {
            FirmaId = 1,
            SubeAdi = "Merkez",
            SubeKodu = "MRK",
            VergiNo = vergiNo
        });
        sonuc.ShouldNotHaveValidationErrorFor(x => x.VergiNo);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abcdefghij")]
    public async Task FirmaSubeOlustur_gecersiz_vergiNo_hata(string vergiNo)
    {
        var v = new FirmaSubeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaSubeOlusturDto
        {
            FirmaId = 1,
            SubeAdi = "Merkez",
            SubeKodu = "MRK",
            VergiNo = vergiNo
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.VergiNo);
    }

    [Fact]
    public async Task FirmaSubeOlustur_bos_vergiNo_opsiyonel_hatasiz()
    {
        var v = new FirmaSubeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaSubeOlusturDto
        {
            FirmaId = 1,
            SubeAdi = "Merkez",
            SubeKodu = "MRK",
            VergiNo = ""
        });
        sonuc.ShouldNotHaveValidationErrorFor(x => x.VergiNo);
    }

    [Fact]
    public async Task GuncellemeOlustur_bos_versiyon_hata()
    {
        var v = new GuncellemeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new GuncellemeOlusturDto
        {
            Versiyon = "",
            YayinTarihi = new DateOnly(2026, 1, 1)
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Versiyon);
    }

    [Fact]
    public async Task GuncellemeOlustur_gecerli_kayit_hatasiz()
    {
        var v = new GuncellemeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new GuncellemeOlusturDto
        {
            Versiyon = "1.2.3",
            Aciklama = "Küçük düzeltmeler",
            YayinTarihi = new DateOnly(2026, 1, 1)
        });
        sonuc.ShouldNotHaveAnyValidationErrors();
    }
}
