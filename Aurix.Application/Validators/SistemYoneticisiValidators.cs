using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class SistemYoneticisiOlusturDtoValidator : AbstractValidator<SistemYoneticisiOlusturDto>
{
    public SistemYoneticisiOlusturDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre).SifreAlani();
    }
}

public sealed class SistemYoneticisiGuncelleDtoValidator : AbstractValidator<SistemYoneticisiGuncelleDto>
{
    public SistemYoneticisiGuncelleDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre)
            .MinimumLength(DogrulamaKurallari.SifreMin)
            .WithMessage($"Şifre en az {DogrulamaKurallari.SifreMin} karakter olmalıdır.")
            .MaximumLength(DogrulamaKurallari.SifreMax)
            .WithMessage($"Şifre en fazla {DogrulamaKurallari.SifreMax} karakter olabilir.")
            .When(x => !string.IsNullOrWhiteSpace(x.Sifre));
    }
}
