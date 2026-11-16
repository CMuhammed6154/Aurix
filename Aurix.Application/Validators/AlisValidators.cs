using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class AlisOlusturDtoValidator : AbstractValidator<AlisOlusturDto>
{
    public AlisOlusturDtoValidator()
    {
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.CariId).NotNull().GreaterThan(0).WithMessage("Tedarikçi zorunludur.");
        RuleFor(x => x.AlisTarihi).NotEmpty().WithMessage("Alış tarihi zorunludur.");
        RuleFor(x => x.ParaBirimi).Must(AlisParaBirimleri.GecerliMi)
            .WithMessage("Para birimi geçersiz.");
        RuleFor(x => x.IndirimTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.Kalemler).NotEmpty().WithMessage("En az bir kalem zorunludur.");
        RuleForEach(x => x.Kalemler).SetValidator(new AlisKalemOlusturDtoValidator());
        RuleForEach(x => x.Odemeler).SetValidator(new AlisOdemeOlusturDtoValidator());
        RuleFor(x => x.Odemeler).NotEmpty().When(x => x.Tamamla)
            .WithMessage("Tamamlanan alışta ödeme zorunludur.");
    }
}

public sealed class AlisGuncelleDtoValidator : AbstractValidator<AlisGuncelleDto>
{
    public AlisGuncelleDtoValidator()
    {
        RuleFor(x => x.CariId).NotNull().GreaterThan(0).WithMessage("Tedarikçi zorunludur.");
        RuleFor(x => x.AlisTarihi).NotEmpty().WithMessage("Alış tarihi zorunludur.");
        RuleFor(x => x.IndirimTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.Kalemler).NotEmpty().WithMessage("En az bir kalem zorunludur.");
        RuleForEach(x => x.Kalemler).SetValidator(new AlisKalemOlusturDtoValidator());
        RuleForEach(x => x.Odemeler).SetValidator(new AlisOdemeOlusturDtoValidator());
    }
}

public sealed class AlisKalemOlusturDtoValidator : AbstractValidator<AlisKalemOlusturDto>
{
    public AlisKalemOlusturDtoValidator()
    {
        RuleFor(x => x.UrunId).GreaterThan(0).WithMessage("Ürün zorunludur.");
        RuleFor(x => x.Miktar).GreaterThan(0).WithMessage("Miktar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.BirimFiyat).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IndirimTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Gram).GreaterThanOrEqualTo(0).When(x => x.Gram.HasValue);
        RuleFor(x => x.HasGram).GreaterThanOrEqualTo(0).When(x => x.HasGram.HasValue);
        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0).When(x => x.IscilikTutari.HasValue);
        RuleFor(x => x.TasMaliyeti).GreaterThanOrEqualTo(0).WithMessage("Taş maliyeti negatif olamaz.");
        RuleFor(x => x.DigerMaliyet).GreaterThanOrEqualTo(0).WithMessage("Diğer maliyet negatif olamaz.");
    }
}

public sealed class AlisOdemeOlusturDtoValidator : AbstractValidator<AlisOdemeOlusturDto>
{
    public AlisOdemeOlusturDtoValidator()
    {
        RuleFor(x => x.KasaId).GreaterThan(0).WithMessage("Kasa zorunludur.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Ödeme tutarı sıfırdan büyük olmalıdır.");
        RuleFor(x => x.OdemeTipi).Must(AlisOdemeTipleri.GecerliMi)
            .WithMessage("Ödeme tipi geçersiz.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}
