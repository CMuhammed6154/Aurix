using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class FirmaKullaniciOlusturDtoValidator : AbstractValidator<FirmaKullaniciOlusturDto>
{
    public FirmaKullaniciOlusturDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.Sifre).SifreAlani();
        RuleFor(x => x.RolIdleri).NotEmpty().WithMessage("En az bir rol seçilmelidir.");
        RuleFor(x => x.SubeIdleri).NotEmpty().WithMessage("En az bir şube seçilmelidir.");
        RuleForEach(x => x.RolIdleri).GreaterThan(0).WithMessage("Geçersiz rol kimliği.");
        RuleForEach(x => x.SubeIdleri).GreaterThan(0).WithMessage("Geçersiz şube kimliği.");
    }
}

public sealed class FirmaKullaniciGuncelleDtoValidator : AbstractValidator<FirmaKullaniciGuncelleDto>
{
    public FirmaKullaniciGuncelleDtoValidator()
    {
        RuleFor(x => x.AdSoyad).ZorunluMetin("Ad soyad", min: 2, max: 150);
        RuleFor(x => x.Email).EmailAlani();
        RuleFor(x => x.RolIdleri).NotEmpty().WithMessage("En az bir rol seçilmelidir.");
        RuleFor(x => x.SubeIdleri).NotEmpty().WithMessage("En az bir şube seçilmelidir.");
    }
}

public sealed class FirmaKullaniciSifreDtoValidator : AbstractValidator<FirmaKullaniciSifreDto>
{
    public FirmaKullaniciSifreDtoValidator()
    {
        RuleFor(x => x.YeniSifre).SifreAlani();
    }
}

public sealed class FirmaRolOlusturDtoValidator : AbstractValidator<FirmaRolOlusturDto>
{
    public FirmaRolOlusturDtoValidator()
    {
        RuleFor(x => x.RolAdi).ZorunluMetin("Rol adı", min: 2, max: 100);
        RuleFor(x => x.Aciklama).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
    }
}

public sealed class FirmaRolGuncelleDtoValidator : AbstractValidator<FirmaRolGuncelleDto>
{
    public FirmaRolGuncelleDtoValidator()
    {
        RuleFor(x => x.RolAdi).ZorunluMetin("Rol adı", min: 2, max: 100);
        RuleFor(x => x.Aciklama).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
    }
}

