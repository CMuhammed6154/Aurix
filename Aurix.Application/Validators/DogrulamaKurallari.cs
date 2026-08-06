using System.Text.RegularExpressions;
using FluentValidation;

namespace Aurix.Application.Validators;

public static partial class DogrulamaKurallari
{
    public const int AdMin = 2;
    public const int AdMax = 200;
    public const int EmailMax = 200;
    public const int TelefonMax = 50;
    public const int KodMax = 50;
    public const int SifreMin = 8;
    public const int SifreMax = 100;

    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^[+0-9()\s-]{7,50}$")]
    private static partial Regex TelefonRegex();

    public static IRuleBuilderOptions<T, string> ZorunluMetin<T>(
        this IRuleBuilder<T, string> rule,
        string alanAdi,
        int min = 1,
        int max = AdMax)
    {
        return rule
            .NotEmpty().WithMessage($"{alanAdi} zorunludur.")
            .MinimumLength(min).WithMessage($"{alanAdi} en az {min} karakter olmalıdır.")
            .MaximumLength(max).WithMessage($"{alanAdi} en fazla {max} karakter olabilir.");
    }

    public static IRuleBuilderOptions<T, string> EmailAlani<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("E-posta zorunludur.")
            .MaximumLength(EmailMax).WithMessage($"E-posta en fazla {EmailMax} karakter olabilir.")
            .Must(v => EmailRegex().IsMatch(v.Trim()))
            .WithMessage("Geçersiz e-posta adresi. @ işareti içeren geçerli bir adres girin (örn. ornek@firma.com).");
    }

    public static IRuleBuilderOptions<T, string?> OpsiyonelEmail<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .MaximumLength(EmailMax).WithMessage($"E-posta en fazla {EmailMax} karakter olabilir.")
            .Must(v => string.IsNullOrWhiteSpace(v) || EmailRegex().IsMatch(v.Trim()))
            .WithMessage("Geçersiz e-posta adresi. @ işareti içeren geçerli bir adres girin (örn. ornek@firma.com).");
    }

    public static IRuleBuilderOptions<T, string?> OpsiyonelTelefon<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .MaximumLength(TelefonMax).WithMessage($"Telefon en fazla {TelefonMax} karakter olabilir.")
            .Must(v => string.IsNullOrWhiteSpace(v) || TelefonRegex().IsMatch(v.Trim()))
            .WithMessage("Geçerli bir telefon numarası giriniz.");
    }

    public static IRuleBuilderOptions<T, Guid> DoluGuid<T>(this IRuleBuilder<T, Guid> rule, string alanAdi)
    {
        return rule
            .NotEmpty().WithMessage($"{alanAdi} zorunludur.")
            .Must(g => g != Guid.Empty).WithMessage($"{alanAdi} geçerli bir Guid olmalıdır.");
    }

    public static IRuleBuilderOptions<T, string> SifreAlani<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .MinimumLength(SifreMin).WithMessage($"Şifre en az {SifreMin} karakter olmalıdır.")
            .MaximumLength(SifreMax).WithMessage($"Şifre en fazla {SifreMax} karakter olabilir.");
    }
}
