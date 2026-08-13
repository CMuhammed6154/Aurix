using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class CariOlusturDtoValidator : AbstractValidator<CariOlusturDto>
{
    public CariOlusturDtoValidator()
    {
        RuleFor(x => x.CariTipi)
            .NotEmpty().WithMessage("Cari tipi zorunludur.")
            .Must(CariTipleri.GecerliMi)
            .WithMessage("Cari tipi geçersiz. Geçerli: Kisi, Firma.");

        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Şahıs tipi için ad soyad zorunludur.")
            .MaximumLength(150)
            .When(x => string.Equals(x.CariTipi, CariTipleri.Kisi, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.FirmaAdi)
            .NotEmpty().WithMessage("Firma tipi için firma adı zorunludur.")
            .MaximumLength(250)
            .When(x => string.Equals(x.CariTipi, CariTipleri.Firma, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.Unvan).MaximumLength(250);
        RuleFor(x => x.KisaAdi).MaximumLength(100);
        RuleFor(x => x.VergiDairesi).MaximumLength(150);
        RuleFor(x => x.VergiNumarasi)
            .MaximumLength(50)
            .Matches(@"^\d{10,11}$").WithMessage("Vergi numarası 10 veya 11 haneli rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.VergiNumarasi));
        RuleFor(x => x.TcKimlikNo)
            .Length(11).WithMessage("TC kimlik numarası 11 haneli olmalıdır.")
            .Matches(@"^\d{11}$").WithMessage("TC kimlik numarası yalnızca rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.TcKimlikNo));
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Telefon2).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.WebSitesi).MaximumLength(250);
        RuleFor(x => x.MuhasebeKodu).MaximumLength(50);
        RuleFor(x => x.DisSistemId).MaximumLength(100);
        RuleFor(x => x.EntegrasyonDurumu)
            .Must(d => string.IsNullOrWhiteSpace(d) || CariEntegrasyonDurumlari.GecerliMi(d))
            .WithMessage("Entegrasyon durumu geçersiz. Geçerli: Eslesmedi, Eslesti, Hata.");
        RuleFor(x => x.CariGrubuId).GreaterThan(0).When(x => x.CariGrubuId.HasValue);
        RuleFor(x => x.OzelKod1).MaximumLength(50);
        RuleFor(x => x.OzelKod2).MaximumLength(50);
        RuleFor(x => x.RiskLimiti).GreaterThanOrEqualTo(0)
            .When(x => x.RiskLimiti.HasValue);
        RuleFor(x => x.VadeGun).InclusiveBetween(0, 3650)
            .When(x => x.VadeGun.HasValue);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class CariGuncelleDtoValidator : AbstractValidator<CariGuncelleDto>
{
    public CariGuncelleDtoValidator()
    {
        RuleFor(x => x.CariTipi)
            .NotEmpty().WithMessage("Cari tipi zorunludur.")
            .Must(CariTipleri.GecerliMi)
            .WithMessage("Cari tipi geçersiz. Geçerli: Kisi, Firma.");

        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Şahıs tipi için ad soyad zorunludur.")
            .MaximumLength(150)
            .When(x => string.Equals(x.CariTipi, CariTipleri.Kisi, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.FirmaAdi)
            .NotEmpty().WithMessage("Firma tipi için firma adı zorunludur.")
            .MaximumLength(250)
            .When(x => string.Equals(x.CariTipi, CariTipleri.Firma, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.Unvan).MaximumLength(250);
        RuleFor(x => x.KisaAdi).MaximumLength(100);
        RuleFor(x => x.VergiDairesi).MaximumLength(150);
        RuleFor(x => x.VergiNumarasi)
            .MaximumLength(50)
            .Matches(@"^\d{10,11}$").WithMessage("Vergi numarası 10 veya 11 haneli rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.VergiNumarasi));
        RuleFor(x => x.TcKimlikNo)
            .Length(11).WithMessage("TC kimlik numarası 11 haneli olmalıdır.")
            .Matches(@"^\d{11}$").WithMessage("TC kimlik numarası yalnızca rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.TcKimlikNo));
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Telefon2).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.WebSitesi).MaximumLength(250);
        RuleFor(x => x.MuhasebeKodu).MaximumLength(50);
        RuleFor(x => x.DisSistemId).MaximumLength(100);
        RuleFor(x => x.EntegrasyonDurumu)
            .Must(d => string.IsNullOrWhiteSpace(d) || CariEntegrasyonDurumlari.GecerliMi(d))
            .WithMessage("Entegrasyon durumu geçersiz. Geçerli: Eslesmedi, Eslesti, Hata.");
        RuleFor(x => x.CariGrubuId).GreaterThan(0).When(x => x.CariGrubuId.HasValue);
        RuleFor(x => x.OzelKod1).MaximumLength(50);
        RuleFor(x => x.OzelKod2).MaximumLength(50);
        RuleFor(x => x.RiskLimiti).GreaterThanOrEqualTo(0)
            .When(x => x.RiskLimiti.HasValue);
        RuleFor(x => x.VadeGun).InclusiveBetween(0, 3650)
            .When(x => x.VadeGun.HasValue);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class CariAdresOlusturDtoValidator : AbstractValidator<CariAdresOlusturDto>
{
    public CariAdresOlusturDtoValidator()
    {
        RuleFor(x => x.AdresTipi)
            .NotEmpty().WithMessage("Adres tipi zorunludur.")
            .Must(CariAdresTipleri.GecerliMi)
            .WithMessage("Adres tipi geçersiz. Geçerli: Fatura, Sevk, Diger.");
        RuleFor(x => x.Adres).MaximumLength(2000);
        RuleFor(x => x.Il).MaximumLength(100);
        RuleFor(x => x.Ilce).MaximumLength(100);
    }
}

public sealed class CariAdresGuncelleDtoValidator : AbstractValidator<CariAdresGuncelleDto>
{
    public CariAdresGuncelleDtoValidator()
    {
        RuleFor(x => x.AdresTipi)
            .NotEmpty().WithMessage("Adres tipi zorunludur.")
            .Must(CariAdresTipleri.GecerliMi)
            .WithMessage("Adres tipi geçersiz. Geçerli: Fatura, Sevk, Diger.");
        RuleFor(x => x.Adres).MaximumLength(2000);
        RuleFor(x => x.Il).MaximumLength(100);
        RuleFor(x => x.Ilce).MaximumLength(100);
    }
}

public sealed class CariYetkiliOlusturDtoValidator : AbstractValidator<CariYetkiliOlusturDto>
{
    public CariYetkiliOlusturDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class CariYetkiliGuncelleDtoValidator : AbstractValidator<CariYetkiliGuncelleDto>
{
    public CariYetkiliGuncelleDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class CariHareketOlusturDtoValidator : AbstractValidator<CariHareketOlusturDto>
{
    public CariHareketOlusturDtoValidator()
    {
        RuleFor(x => x.HareketTarihi)
            .NotEqual(default(DateTime)).WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.HareketTipi)
            .NotEmpty().WithMessage("Hareket tipi zorunludur.")
            .Must(CariHareketTipleri.GecerliMi)
            .WithMessage("Hareket tipi geçersiz. Geçerli: Acilis, Odeme, Tahsilat, Borc, Alacak.");
        RuleFor(x => x.Borc).GreaterThanOrEqualTo(0).WithMessage("Borç tutarı negatif olamaz.");
        RuleFor(x => x.Alacak).GreaterThanOrEqualTo(0).WithMessage("Alacak tutarı negatif olamaz.");
        RuleFor(x => x)
            .Must(x => x.Borc > 0 || x.Alacak > 0)
            .WithMessage("Borç veya alacak tutarından en az biri sıfırdan büyük olmalıdır.")
            .WithName("Borc");
        RuleFor(x => x.Aciklama).MaximumLength(500);
    }
}

public sealed class CariGrubuOlusturDtoValidator : AbstractValidator<CariGrubuOlusturDto>
{
    public CariGrubuOlusturDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Kod).MaximumLength(50);
    }
}

public sealed class CariGrubuGuncelleDtoValidator : AbstractValidator<CariGrubuGuncelleDto>
{
    public CariGrubuGuncelleDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Kod).MaximumLength(50);
    }
}
