using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class FiyatListesiOlusturDtoValidator : AbstractValidator<FiyatListesiOlusturDto>
{
    public FiyatListesiOlusturDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Aciklama).MaximumLength(1000);
        RuleFor(x => x.ParaBirimi).MaximumLength(10);
        RuleFor(x => x.FiyatlandirmaYontemi).Must(FiyatListesiYontemleri.GecerliMi)
            .When(x => !string.IsNullOrWhiteSpace(x.FiyatlandirmaYontemi))
            .WithMessage("Fiyatlandırma yöntemi geçersiz.");
        RuleFor(x => x.BitisTarihi).GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .When(x => x.BaslangicTarihi.HasValue && x.BitisTarihi.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden önce olamaz.");
    }
}

public sealed class FiyatListesiGuncelleDtoValidator : AbstractValidator<FiyatListesiGuncelleDto>
{
    public FiyatListesiGuncelleDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Aciklama).MaximumLength(1000);
        RuleFor(x => x.ParaBirimi).MaximumLength(10);
        RuleFor(x => x.FiyatlandirmaYontemi).Must(FiyatListesiYontemleri.GecerliMi)
            .When(x => !string.IsNullOrWhiteSpace(x.FiyatlandirmaYontemi))
            .WithMessage("Fiyatlandırma yöntemi geçersiz.");
        RuleFor(x => x.BitisTarihi).GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .When(x => x.BaslangicTarihi.HasValue && x.BitisTarihi.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden önce olamaz.");
    }
}

public sealed class FiyatListesiUrunOlusturDtoValidator : AbstractValidator<FiyatListesiUrunOlusturDto>
{
    public FiyatListesiUrunOlusturDtoValidator()
    {
        RuleFor(x => x.UrunId).GreaterThan(0);
        RuleFor(x => x.SabitSatisFiyati).GreaterThanOrEqualTo(0).When(x => x.SabitSatisFiyati.HasValue);
        RuleFor(x => x.KarOrani).GreaterThanOrEqualTo(0).When(x => x.KarOrani.HasValue);
        RuleFor(x => x.KarTutari).GreaterThanOrEqualTo(0).When(x => x.KarTutari.HasValue);
        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0).When(x => x.IscilikTutari.HasValue);
        RuleFor(x => x)
            .Must(x => new[] { x.SabitSatisFiyati, x.KarOrani, x.KarTutari }.Count(v => v.HasValue) == 1)
            .WithMessage("Sabit satış fiyatı, kâr oranı veya kâr tutarından yalnızca biri girilmelidir.");
        RuleFor(x => x.BitisTarihi).GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .When(x => x.BaslangicTarihi.HasValue && x.BitisTarihi.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden önce olamaz.");
    }
}

public sealed class FiyatListesiUrunGuncelleDtoValidator : AbstractValidator<FiyatListesiUrunGuncelleDto>
{
    public FiyatListesiUrunGuncelleDtoValidator()
    {
        RuleFor(x => x.SabitSatisFiyati).GreaterThanOrEqualTo(0).When(x => x.SabitSatisFiyati.HasValue);
        RuleFor(x => x.KarOrani).GreaterThanOrEqualTo(0).When(x => x.KarOrani.HasValue);
        RuleFor(x => x.KarTutari).GreaterThanOrEqualTo(0).When(x => x.KarTutari.HasValue);
        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0).When(x => x.IscilikTutari.HasValue);
        RuleFor(x => x)
            .Must(x => new[] { x.SabitSatisFiyati, x.KarOrani, x.KarTutari }.Count(v => v.HasValue) == 1)
            .WithMessage("Sabit satış fiyatı, kâr oranı veya kâr tutarından yalnızca biri girilmelidir.");
        RuleFor(x => x.BitisTarihi).GreaterThanOrEqualTo(x => x.BaslangicTarihi)
            .When(x => x.BaslangicTarihi.HasValue && x.BitisTarihi.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden önce olamaz.");
    }
}

public sealed class FiyatBelirleIstekDtoValidator : AbstractValidator<FiyatBelirleIstekDto>
{
    public FiyatBelirleIstekDtoValidator()
    {
        RuleFor(x => x.UrunId).GreaterThan(0);
        RuleFor(x => x.ManuelFiyat).GreaterThanOrEqualTo(0).When(x => x.ManuelFiyat.HasValue);
    }
}
