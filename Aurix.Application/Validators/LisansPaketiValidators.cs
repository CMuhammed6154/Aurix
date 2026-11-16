using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class LisansPaketiOlusturDtoValidator : AbstractValidator<LisansPaketiOlusturDto>
{
    public LisansPaketiOlusturDtoValidator()
    {
        RuleFor(x => x.PaketAdi).ZorunluMetin("Paket adı", min: 2, max: 150);
        RuleFor(x => x.Aciklama).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        RuleFor(x => x.MaksimumKullaniciSayisi)
            .InclusiveBetween(1, 100_000)
            .WithMessage("Maksimum kullanıcı sayısı 1 ile 100.000 arasında olmalıdır.");
        RuleFor(x => x.MaksimumSubeSayisi)
            .InclusiveBetween(1, 10_000)
            .WithMessage("Maksimum şube sayısı 1 ile 10.000 arasında olmalıdır.");
    }
}

public sealed class LisansPaketiGuncelleDtoValidator : AbstractValidator<LisansPaketiGuncelleDto>
{
    public LisansPaketiGuncelleDtoValidator()
    {
        RuleFor(x => x.PaketAdi).ZorunluMetin("Paket adı", min: 2, max: 150);
        RuleFor(x => x.Aciklama).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        RuleFor(x => x.MaksimumKullaniciSayisi)
            .InclusiveBetween(1, 100_000)
            .WithMessage("Maksimum kullanıcı sayısı 1 ile 100.000 arasında olmalıdır.");
        RuleFor(x => x.MaksimumSubeSayisi)
            .InclusiveBetween(1, 10_000)
            .WithMessage("Maksimum şube sayısı 1 ile 10.000 arasında olmalıdır.");
    }
}
