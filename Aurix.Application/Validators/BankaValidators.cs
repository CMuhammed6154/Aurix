using Aurix.Application.DTOs;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class BankaHesapOlusturDtoValidator : AbstractValidator<BankaHesapOlusturDto>
{
    public BankaHesapOlusturDtoValidator()
    {
        RuleFor(x => x.SubeId).GreaterThan(0).WithMessage("Şube zorunludur.");
        RuleFor(x => x.BankaAdi).NotEmpty().MaximumLength(150).WithMessage("Banka adı zorunludur.");
        RuleFor(x => x.HesapAdi).NotEmpty().MaximumLength(150).WithMessage("Hesap adı zorunludur.");
        RuleFor(x => x.Iban).Must(BankaKurallari.IbanGecerliMi)
            .WithMessage("IBAN geçersiz. TR ile başlamalı, 26 karakter olmalı ve kontrol toplamı doğru olmalıdır.");
        RuleFor(x => x.BankaSubeAdi).MaximumLength(100);
        RuleFor(x => x.BankaSubeKodu).MaximumLength(20);
        RuleFor(x => x.HesapNo).MaximumLength(40);
        RuleFor(x => x.ParaBirimi)
            .Must(KasaParaBirimleri.GecerliMi)
            .WithMessage("Para birimi geçersiz. Geçerli: TRY, USD, EUR.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class BankaHesapGuncelleDtoValidator : AbstractValidator<BankaHesapGuncelleDto>
{
    public BankaHesapGuncelleDtoValidator()
    {
        RuleFor(x => x.BankaAdi).NotEmpty().MaximumLength(150).WithMessage("Banka adı zorunludur.");
        RuleFor(x => x.HesapAdi).NotEmpty().MaximumLength(150).WithMessage("Hesap adı zorunludur.");
        RuleFor(x => x.Iban).Must(BankaKurallari.IbanGecerliMi)
            .WithMessage("IBAN geçersiz. TR ile başlamalı, 26 karakter olmalı ve kontrol toplamı doğru olmalıdır.");
        RuleFor(x => x.BankaSubeAdi).MaximumLength(100);
        RuleFor(x => x.BankaSubeKodu).MaximumLength(20);
        RuleFor(x => x.HesapNo).MaximumLength(40);
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}

public sealed class BankaHareketOlusturDtoValidator : AbstractValidator<BankaHareketOlusturDto>
{
    public BankaHareketOlusturDtoValidator()
    {
        RuleFor(x => x.BankaHesapId).GreaterThan(0).WithMessage("Banka hesabı zorunludur.");
        RuleFor(x => x.HareketTipi)
            .Must(BankaHareketTipleri.GecerliMi)
            .WithMessage("Hareket tipi geçersiz.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.HareketTarihi).NotEmpty().WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
        RuleFor(x => x.CariId).GreaterThan(0).When(x => x.CariId.HasValue);
    }
}

public sealed class BankaTransferDtoValidator : AbstractValidator<BankaTransferDto>
{
    public BankaTransferDtoValidator()
    {
        RuleFor(x => x.KaynakHesapId).GreaterThan(0).WithMessage("Kaynak banka hesabı zorunludur.");
        RuleFor(x => x.HedefHesapId).GreaterThan(0).WithMessage("Hedef banka hesabı zorunludur.");
        RuleFor(x => x).Must(x => x.KaynakHesapId != x.HedefHesapId)
            .WithMessage("Kaynak ve hedef banka hesabı aynı olamaz.");
        RuleFor(x => x.Tutar).GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.");
        RuleFor(x => x.HareketTarihi).NotEmpty().WithMessage("Hareket tarihi zorunludur.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);
    }
}
