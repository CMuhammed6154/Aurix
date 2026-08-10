using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class StokHareketManuelDtoValidator : AbstractValidator<StokHareketManuelDto>
{
    public StokHareketManuelDtoValidator()
    {
        RuleFor(x => x.UrunId).GreaterThan(0).WithMessage("Ürün zorunludur.");
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.Miktar).GreaterThan(0).WithMessage("Miktar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.Gram).GreaterThanOrEqualTo(0).When(x => x.Gram.HasValue)
            .WithMessage("Gram negatif olamaz.");
        RuleFor(x => x.HasGram).GreaterThanOrEqualTo(0).When(x => x.HasGram.HasValue)
            .WithMessage("Has gram negatif olamaz.");
        RuleFor(x => x)
            .Must(x => !x.Gram.HasValue || !x.HasGram.HasValue || x.HasGram.Value <= x.Gram.Value)
            .WithMessage("Has gram, gram değerinden büyük olamaz.");
        RuleFor(x => x.HareketTarihi).NotEmpty().WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}
