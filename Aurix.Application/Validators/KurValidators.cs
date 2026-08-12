using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class KurOlusturDtoValidator : AbstractValidator<KurOlusturDto>
{
    public KurOlusturDtoValidator()
    {
        RuleFor(x => x.KurTuru).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Kod).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Alis).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Satis).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ParaBirimi).NotEmpty().Length(3);
        RuleFor(x => x.Tarih).NotEmpty();
    }
}

public sealed class KurRevizyonDtoValidator : AbstractValidator<KurRevizyonDto>
{
    public KurRevizyonDtoValidator()
    {
        RuleFor(x => x.Alis).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Satis).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ParaBirimi).Length(3).When(x => !string.IsNullOrWhiteSpace(x.ParaBirimi));
        RuleFor(x => x.Ad).MaximumLength(100).When(x => x.Ad is not null);
    }
}

public sealed class KurHasHesapIstekDtoValidator : AbstractValidator<KurHasHesapIstekDto>
{
    public KurHasHesapIstekDtoValidator()
    {
        RuleFor(x => x.Gram).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Milyem).InclusiveBetween(0.000001m, 1m).When(x => x.Milyem.HasValue);
        RuleFor(x => x.AyarSayisi).GreaterThan(0).LessThanOrEqualTo(24).When(x => x.AyarSayisi.HasValue);
    }
}
