using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class CariOlusturDtoValidator : AbstractValidator<CariOlusturDto>
{
    public CariOlusturDtoValidator()
    {
        RuleFor(x => x.CariKodu).ZorunluMetin("Cari kodu", min: 1, max: DogrulamaKurallari.KodMax);
        RuleFor(x => x.Unvan).ZorunluMetin("Ünvan", min: 2, max: 250);
        RuleFor(x => x.CariTipi)
            .NotEmpty().WithMessage("Cari tipi zorunludur.")
            .Must(CariTipleri.GecerliMi)
            .WithMessage("Cari tipi geçersiz. Geçerli: Musteri, Tedarikci, HerIkisi.");
        RuleFor(x => x.VergiDairesi).MaximumLength(150);
        RuleFor(x => x.VergiNumarasi).MaximumLength(50);
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class CariGuncelleDtoValidator : AbstractValidator<CariGuncelleDto>
{
    public CariGuncelleDtoValidator()
    {
        RuleFor(x => x.CariKodu).ZorunluMetin("Cari kodu", min: 1, max: DogrulamaKurallari.KodMax);
        RuleFor(x => x.Unvan).ZorunluMetin("Ünvan", min: 2, max: 250);
        RuleFor(x => x.CariTipi)
            .NotEmpty().WithMessage("Cari tipi zorunludur.")
            .Must(CariTipleri.GecerliMi)
            .WithMessage("Cari tipi geçersiz. Geçerli: Musteri, Tedarikci, HerIkisi.");
        RuleFor(x => x.VergiDairesi).MaximumLength(150);
        RuleFor(x => x.VergiNumarasi).MaximumLength(50);
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.Email).OpsiyonelEmail();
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
