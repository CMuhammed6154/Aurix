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
        RuleFor(x => x.Alis).GreaterThan(0);
        RuleFor(x => x.Satis).GreaterThan(0);
        RuleFor(x => x.ParaBirimi).NotEmpty().Length(3);
        RuleFor(x => x.Tarih).NotEmpty();
    }
}

public sealed class KurRevizyonDtoValidator : AbstractValidator<KurRevizyonDto>
{
    public KurRevizyonDtoValidator()
    {
        RuleFor(x => x.Alis).GreaterThan(0);
        RuleFor(x => x.Satis).GreaterThan(0);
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

public sealed class KurAyarFiyatHesapIstekDtoValidator : AbstractValidator<KurAyarFiyatHesapIstekDto>
{
    public KurAyarFiyatHesapIstekDtoValidator()
    {
        RuleFor(x => x.Gram).GreaterThan(0);
        RuleFor(x => x.HasKuruAlis).GreaterThan(0);
        RuleFor(x => x.HasKuruSatis).GreaterThan(0);
        RuleFor(x => x.Milyem).InclusiveBetween(0.000001m, 1m).When(x => x.Milyem.HasValue);
        RuleFor(x => x.AyarSayisi).GreaterThan(0).LessThanOrEqualTo(24).When(x => x.AyarSayisi.HasValue);
        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TasMaliyeti).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DigerMaliyet).GreaterThanOrEqualTo(0);
    }
}
