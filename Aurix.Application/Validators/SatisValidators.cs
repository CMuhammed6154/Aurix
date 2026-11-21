using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class SatisOlusturDtoValidator : AbstractValidator<SatisOlusturDto>
{
    public SatisOlusturDtoValidator()
    {
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.SatisTarihi).NotEmpty().WithMessage("Satış tarihi zorunludur.");
        RuleFor(x => x.ParaBirimi).Must(SatisParaBirimleri.GecerliMi)
            .WithMessage("Para birimi geçersiz.");
        RuleFor(x => x.IndirimTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.Kalemler).NotEmpty().WithMessage("En az bir kalem zorunludur.");
        RuleForEach(x => x.Kalemler).SetValidator(new SatisKalemOlusturDtoValidator());
        RuleForEach(x => x.Odemeler).SetValidator(new SatisOdemeOlusturDtoValidator());
        RuleFor(x => x.Odemeler).NotEmpty().When(x => x.Tamamla)
            .WithMessage("Tamamlanan satışta ödeme zorunludur.");
    }
}

public sealed class SatisGuncelleDtoValidator : AbstractValidator<SatisGuncelleDto>
{
    public SatisGuncelleDtoValidator()
    {
        RuleFor(x => x.SatisTarihi).NotEmpty().WithMessage("Satış tarihi zorunludur.");
        RuleFor(x => x.IndirimTutari).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.Kalemler).NotEmpty().WithMessage("En az bir kalem zorunludur.");
        RuleForEach(x => x.Kalemler).SetValidator(new SatisKalemOlusturDtoValidator());
        RuleForEach(x => x.Odemeler).SetValidator(new SatisOdemeOlusturDtoValidator());
    }
}

public sealed class SatisKalemOlusturDtoValidator : AbstractValidator<SatisKalemOlusturDto>
{
    public SatisKalemOlusturDtoValidator()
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

public sealed class SatisOdemeOlusturDtoValidator : AbstractValidator<SatisOdemeOlusturDto>
{
    public SatisOdemeOlusturDtoValidator()
    {
        RuleFor(x => x.KasaId).GreaterThan(0).WithMessage("Kasa zorunludur.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Ödeme tutarı sıfırdan büyük olmalıdır.");
        RuleFor(x => x.OdemeTipi).Must(SatisOdemeTipleri.GecerliMi)
            .WithMessage("Ödeme tipi geçersiz.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}
