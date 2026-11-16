using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class SistemAyarGuncelleDtoValidator : AbstractValidator<SistemAyarGuncelleDto>
{
    public SistemAyarGuncelleDtoValidator()
    {
        RuleFor(x => x.SistemAdi).ZorunluMetin("Sistem adı", min: 2, max: 150);
        RuleFor(x => x.Logo).MaximumLength(500).WithMessage("Logo en fazla 500 karakter olabilir.");
        RuleFor(x => x.VarsayilanLisansSuresi)
            .InclusiveBetween(1, 3650)
            .WithMessage("Varsayılan lisans süresi 1 ile 3650 gün arasında olmalıdır.");
    }
}
