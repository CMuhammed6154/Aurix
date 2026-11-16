using Aurix.Application.DTOs;
using Aurix.Application.Validators;
using FluentValidation.TestHelper;

namespace Aurix.Api.Tests;

public class ValidationTests
{
    [Fact]
    public async Task BankaHesapOlustur_gecersiz_iban_hata()
    {
        var v = new BankaHesapOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new BankaHesapOlusturDto
        {
            SubeId = 1,
            BankaAdi = "Ziraat",
            HesapAdi = "İşletme",
            Iban = "GECERSIZ",
            ParaBirimi = "TRY",
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Iban);
    }

    [Fact]
    public async Task BankaHesapOlustur_gecerli_iban_hatasiz()
    {
        var v = new BankaHesapOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new BankaHesapOlusturDto
        {
            SubeId = 1,
            BankaAdi = "Ziraat",
            HesapAdi = "İşletme",
            Iban = "TR330006100519786457841326",
            ParaBirimi = "TRY",
        });
        sonuc.ShouldNotHaveValidationErrorFor(x => x.Iban);
    }

    [Fact]
    public async Task BankaTransfer_ayni_hesap_hata()
    {
        var v = new BankaTransferDtoValidator();
        var sonuc = await v.TestValidateAsync(new BankaTransferDto
        {
            KaynakHesapId = 1,
            HedefHesapId = 1,
            Tutar = 100m,
            HareketTarihi = DateTime.UtcNow,
        });
        Assert.False(sonuc.IsValid);
    }

    [Fact]
    public async Task Giris_BosEmail_Hata()
    {
        var v = new GirisIstekDtoValidator();
        var sonuc = await v.TestValidateAsync(new GirisIstekDto { Email = "", Sifre = "Abc12345" });
        sonuc.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public async Task Giris_GecersizEmail_Hata()
    {
        var v = new GirisIstekDtoValidator();
        var sonuc = await v.TestValidateAsync(new GirisIstekDto { Email = "degil-email", Sifre = "Abc12345" });
        sonuc.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public async Task FirmaOlustur_BosGuid_Hata()
    {
        var v = new FirmaOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaOlusturDto
        {
            FirmaAdi = "Demo",
            AltAlanAdi = "demo",
            LisansPaketiId = Guid.Empty,
            IlkSubeAdi = "Merkez",
            YoneticiAdSoyad = "Ali Veli",
            YoneticiEmail = "ali@ornek.com",
            YoneticiSifre = "Abc12345"
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.LisansPaketiId);
    }

    [Fact]
    public async Task FirmaSube_GecersizTelefon_Hata()
    {
        var v = new FirmaSubeOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaSubeOlusturDto
        {
            FirmaId = 1,
            SubeAdi = "Merkez",
            SubeKodu = "MRK",
            Telefon = "abc"
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.Telefon);
    }

    [Fact]
    public async Task KullaniciOlustur_BosSube_Hata()
    {
        var v = new FirmaKullaniciOlusturDtoValidator();
        var sonuc = await v.TestValidateAsync(new FirmaKullaniciOlusturDto
        {
            AdSoyad = "Ali Veli",
            Email = "ali@ornek.com",
            Sifre = "Abc12345",
            RolIdleri = [1],
            SubeIdleri = []
        });
        sonuc.ShouldHaveValidationErrorFor(x => x.SubeIdleri);
    }

    [Fact]
    public async Task Giris_Gecerli_Ok()
    {
        var v = new GirisIstekDtoValidator();
        var sonuc = await v.TestValidateAsync(new GirisIstekDto
        {
            Email = "admin@aurix.local",
            Sifre = "gizli"
        });
        sonuc.ShouldNotHaveAnyValidationErrors();
    }
}
