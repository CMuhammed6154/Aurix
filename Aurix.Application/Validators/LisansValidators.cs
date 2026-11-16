using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class LisansOlusturDtoValidator : AbstractValidator<LisansOlusturDto>
{
    public LisansOlusturDtoValidator()
    {
        RuleFor(x => x.FirmaId).GreaterThan(0).WithMessage("FirmaId zorunludur.");
        RuleFor(x => x.LisansPaketiId).DoluGuid("Lisans paketi");
        RuleFor(x => x.BaslangicTarihi)
            .NotEqual(default(DateOnly)).WithMessage("Başlangıç tarihi zorunludur.");
        RuleFor(x => x.BitisTarihi)
            .NotEqual(default(DateOnly)).WithMessage("Bitiş tarihi zorunludur.")
            .GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .WithMessage("Bitiş tarihi başlangıç tarihinden önce olamaz.");
    }
}

public sealed class LisansGuncelleDtoValidator : AbstractValidator<LisansGuncelleDto>
{
    public LisansGuncelleDtoValidator()
    {
        RuleFor(x => x.FirmaId).GreaterThan(0).WithMessage("FirmaId zorunludur.");
        RuleFor(x => x.LisansPaketiId).DoluGuid("Lisans paketi");
        RuleFor(x => x.BaslangicTarihi)
            .NotEqual(default(DateOnly)).WithMessage("Başlangıç tarihi zorunludur.");
        RuleFor(x => x.BitisTarihi)
            .NotEqual(default(DateOnly)).WithMessage("Bitiş tarihi zorunludur.")
            .GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .WithMessage("Bitiş tarihi başlangıç tarihinden önce olamaz.");
    }
}
