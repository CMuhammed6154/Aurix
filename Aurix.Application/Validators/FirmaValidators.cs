using Aurix.Application.DTOs;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class FirmaOlusturDtoValidator : AbstractValidator<FirmaOlusturDto>
{
    public FirmaOlusturDtoValidator()
    {
        RuleFor(x => x.FirmaAdi).ZorunluMetin("Firma adı", min: 2, max: 200);
        RuleFor(x => x.AltAlanAdi).ZorunluMetin("Alt alan adı", min: 2, max: 100)
            .Matches("^[a-z0-9-]+$").WithMessage("Alt alan adı yalnızca küçük harf, rakam ve tire içerebilir.");
        RuleFor(x => x.LisansPaketiId).DoluGuid("Lisans paketi");
        RuleFor(x => x.IlkSubeAdi).ZorunluMetin("İlk şube adı", min: 2, max: 200);
        RuleFor(x => x.YoneticiAdSoyad).ZorunluMetin("Yönetici adı soyadı", min: 2, max: 150);
        RuleFor(x => x.YoneticiEmail).EmailAlani();
        RuleFor(x => x.YoneticiSifre).SifreAlani();
    }
}

public sealed class FirmaGuncelleDtoValidator : AbstractValidator<FirmaGuncelleDto>
{
    public FirmaGuncelleDtoValidator()
    {
        RuleFor(x => x.FirmaAdi).ZorunluMetin("Firma adı", min: 2, max: 200);
        RuleFor(x => x.AltAlanAdi).ZorunluMetin("Alt alan adı", min: 2, max: 100);
        RuleFor(x => x.VeritabaniAdi).ZorunluMetin("Veritabanı adı", min: 1, max: 100);
    }
}

public sealed class FirmaSubeOlusturDtoValidator : AbstractValidator<FirmaSubeOlusturDto>
{
    public FirmaSubeOlusturDtoValidator()
    {
        RuleFor(x => x.FirmaId).GreaterThan(0).WithMessage("FirmaId zorunludur.");
        RuleFor(x => x.SubeAdi).ZorunluMetin("Şube adı", min: 2, max: 200);
        RuleFor(x => x.SubeKodu).ZorunluMetin("Şube kodu", min: 1, max: DogrulamaKurallari.KodMax);
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.VergiNo)
            .MaximumLength(50)
            .Matches(@"^\d{10,11}$").WithMessage("Vergi numarası 10 veya 11 haneli rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.VergiNo));
    }
}

public sealed class FirmaSubeGuncelleDtoValidator : AbstractValidator<FirmaSubeGuncelleDto>
{
    public FirmaSubeGuncelleDtoValidator()
    {
        RuleFor(x => x.SubeAdi).ZorunluMetin("Şube adı", min: 2, max: 200);
        RuleFor(x => x.SubeKodu).ZorunluMetin("Şube kodu", min: 1, max: DogrulamaKurallari.KodMax);
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
        RuleFor(x => x.VergiNo)
            .MaximumLength(50)
            .Matches(@"^\d{10,11}$").WithMessage("Vergi numarası 10 veya 11 haneli rakam olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.VergiNo));
    }
}

public sealed class FirmaSubeFirmaGuncelleDtoValidator : AbstractValidator<FirmaSubeFirmaGuncelleDto>
{
    public FirmaSubeFirmaGuncelleDtoValidator()
    {
        RuleFor(x => x.Email).OpsiyonelEmail();
        RuleFor(x => x.Telefon).OpsiyonelTelefon();
    }
}

