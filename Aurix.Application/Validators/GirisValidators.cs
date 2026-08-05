using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class GirisIstekDtoValidator : AbstractValidator<GirisIstekDto>
{
    public GirisIstekDtoValidator()
    {
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre).NotEmpty().WithMessage("Şifre zorunludur.").MaximumLength(DogrulamaKurallari.SifreMax);
    }
}

public sealed class FirmaGirisIstekDtoValidator : AbstractValidator<FirmaGirisIstekDto>
{
    public FirmaGirisIstekDtoValidator()
    {
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre).NotEmpty().WithMessage("Şifre zorunludur.").MaximumLength(DogrulamaKurallari.SifreMax);
        RuleFor(x => x.AltAlanAdi).ZorunluMetin("Alt alan adı", min: 2, max: 100);
    }
}

public sealed class AuthLoginIstekDtoValidator : AbstractValidator<AuthLoginIstekDto>
{
    public AuthLoginIstekDtoValidator()
    {
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre).NotEmpty().WithMessage("Şifre zorunludur.").MaximumLength(DogrulamaKurallari.SifreMax);
        RuleFor(x => x.AltAlanAdi).ZorunluMetin("Alt alan adı", min: 2, max: 100);
    }
}

public sealed class AuthRefreshIstekDtoValidator : AbstractValidator<AuthRefreshIstekDto>
{
    public AuthRefreshIstekDtoValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token zorunludur.");
        RuleFor(x => x.AltAlanAdi).ZorunluMetin("Alt alan adı", min: 2, max: 100);
    }
}

