using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class TamirOlusturDtoValidator : AbstractValidator<TamirOlusturDto>
{
    public TamirOlusturDtoValidator()
    {
        RuleFor(x => x.CariId).GreaterThan(0).WithMessage("Müşteri (cari) zorunludur.");
        RuleFor(x => x.UrunId).GreaterThan(0).WithMessage("Ürün zorunludur.");
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.KabulTarihi).NotEmpty().WithMessage("Kabul tarihi zorunludur.");
        RuleFor(x => x)
            .Must(x => !x.TahminiTeslimTarihi.HasValue ||
                       x.TahminiTeslimTarihi.Value.Date >= x.KabulTarihi.Date)
            .WithMessage("Tahmini teslim tarihi kabul tarihinden önce olamaz.");
        RuleFor(x => x.Maliyet).GreaterThanOrEqualTo(0)
            .When(x => x.Maliyet.HasValue)
            .WithMessage("Maliyet negatif olamaz.");
        RuleFor(x => x.MusteriFiyati).GreaterThanOrEqualTo(0)
            .When(x => x.MusteriFiyati.HasValue)
            .WithMessage("Müşteri fiyatı negatif olamaz.");
        RuleFor(x => x.YapilacakIslem).MaximumLength(500);
        RuleFor(x => x.TeslimAlmaAciklamasi).MaximumLength(2000);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class TamirGuncelleDtoValidator : AbstractValidator<TamirGuncelleDto>
{
    public TamirGuncelleDtoValidator()
    {
        RuleFor(x => x.KabulTarihi).NotEmpty().WithMessage("Kabul tarihi zorunludur.");
        RuleFor(x => x)
            .Must(x => !x.TahminiTeslimTarihi.HasValue ||
                       x.TahminiTeslimTarihi.Value.Date >= x.KabulTarihi.Date)
            .WithMessage("Tahmini teslim tarihi kabul tarihinden önce olamaz.");
        RuleFor(x => x.Maliyet).GreaterThanOrEqualTo(0)
            .When(x => x.Maliyet.HasValue)
            .WithMessage("Maliyet negatif olamaz.");
        RuleFor(x => x.MusteriFiyati).GreaterThanOrEqualTo(0)
            .When(x => x.MusteriFiyati.HasValue)
            .WithMessage("Müşteri fiyatı negatif olamaz.");
        RuleFor(x => x.YapilacakIslem).MaximumLength(500);
        RuleFor(x => x.TeslimAlmaAciklamasi).MaximumLength(2000);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class TamirDurumGuncelleDtoValidator : AbstractValidator<TamirDurumGuncelleDto>
{
    public TamirDurumGuncelleDtoValidator()
    {
        RuleFor(x => x.Durum)
            .NotEmpty().WithMessage("Durum zorunludur.")
            .Must(TamirDurumlari.GecerliMi)
            .WithMessage("Tamir durumu geçersiz.");
    }
}

public sealed class TamirTeslimDtoValidator : AbstractValidator<TamirTeslimDto>
{
    public TamirTeslimDtoValidator()
    {
        RuleFor(x => x.TeslimTarihi).NotEmpty().WithMessage("Teslim tarihi zorunludur.");
        RuleFor(x => x.TeslimAciklamasi).MaximumLength(2000);
    }
}
