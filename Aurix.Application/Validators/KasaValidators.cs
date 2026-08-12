using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class KasaOlusturDtoValidator : AbstractValidator<KasaOlusturDto>
{
    public KasaOlusturDtoValidator()
    {
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.KasaAdi).NotEmpty().MaximumLength(150).WithMessage("Kasa adı zorunludur.");
        RuleFor(x => x.KasaKodu).NotEmpty().MaximumLength(30).WithMessage("Kasa kodu zorunludur.");
        RuleFor(x => x.ParaBirimi)
            .Must(KasaParaBirimleri.GecerliMi)
            .WithMessage("Para birimi geçersiz. Geçerli: TRY, USD, EUR.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class KasaGuncelleDtoValidator : AbstractValidator<KasaGuncelleDto>
{
    public KasaGuncelleDtoValidator()
    {
        RuleFor(x => x.KasaAdi).NotEmpty().MaximumLength(150).WithMessage("Kasa adı zorunludur.");
        RuleFor(x => x.KasaKodu).NotEmpty().MaximumLength(30).WithMessage("Kasa kodu zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class KasaHareketOlusturDtoValidator : AbstractValidator<KasaHareketOlusturDto>
{
    public KasaHareketOlusturDtoValidator()
    {
        RuleFor(x => x.KasaId).GreaterThan(0).WithMessage("Kasa zorunludur.");
        RuleFor(x => x.HareketTipi)
            .Must(KasaHareketTipleri.GecerliMi)
            .WithMessage("Hareket tipi geçersiz.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.HareketTarihi).NotEmpty().WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.CariId).GreaterThan(0).When(x => x.CariId.HasValue);
    }
}

public sealed class KasaTransferDtoValidator : AbstractValidator<KasaTransferDto>
{
    public KasaTransferDtoValidator()
    {
        RuleFor(x => x.KaynakKasaId).GreaterThan(0).WithMessage("Kaynak kasa zorunludur.");
        RuleFor(x => x.HedefKasaId).GreaterThan(0).WithMessage("Hedef kasa zorunludur.");
        RuleFor(x => x).Must(x => x.KaynakKasaId != x.HedefKasaId)
            .WithMessage("Kaynak ve hedef kasa aynı olamaz.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.HareketTarihi).NotEmpty().WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}
