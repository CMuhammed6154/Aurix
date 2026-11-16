using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class GuncellemeOlusturDtoValidator : AbstractValidator<GuncellemeOlusturDto>
{
    public GuncellemeOlusturDtoValidator()
    {
        RuleFor(x => x.Versiyon).ZorunluMetin("Versiyon", min: 1, max: 50);
        RuleFor(x => x.Aciklama).MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");
        RuleFor(x => x.YayinTarihi).NotEqual(default(DateOnly)).WithMessage("Yayın tarihi zorunludur.");
    }
}

public sealed class GuncellemeGuncelleDtoValidator : AbstractValidator<GuncellemeGuncelleDto>
{
    public GuncellemeGuncelleDtoValidator()
    {
        RuleFor(x => x.Versiyon).ZorunluMetin("Versiyon", min: 1, max: 50);
        RuleFor(x => x.Aciklama).MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");
        RuleFor(x => x.YayinTarihi).NotEqual(default(DateOnly)).WithMessage("Yayın tarihi zorunludur.");
    }
}
