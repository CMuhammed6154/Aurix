using Aurix.Application.DTOs;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using FluentValidation;

namespace Aurix.Application.Validators;

public sealed class UrunOlusturDtoValidator : AbstractValidator<UrunOlusturDto>
{
    public UrunOlusturDtoValidator()
    {
        RuleFor(x => x.UrunAdi)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(250).WithMessage("Ürün adı en fazla 250 karakter olabilir.");

        RuleFor(x => x.UrunTipi)
            .NotEmpty().WithMessage("Ürün tipi zorunludur.")
            .Must(UrunTipleri.GecerliMi)
            .WithMessage("Ürün tipi geçersiz. Geçerli: Taki, Kulce, Hurda, Maden, Tas, Sarf, Diger.");

        RuleFor(x => x.Gram).GreaterThanOrEqualTo(0)
            .When(x => x.Gram.HasValue)
            .WithMessage("Gram negatif olamaz.");

        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0)
            .When(x => x.IscilikTutari.HasValue)
            .WithMessage("İşçilik tutarı negatif olamaz.");
        RuleFor(x => x.IscilikTuru).MaximumLength(50);
        RuleFor(x => x.TasMaliyeti).GreaterThanOrEqualTo(0).WithMessage("Taş maliyeti negatif olamaz.");
        RuleFor(x => x.DigerMaliyet).GreaterThanOrEqualTo(0).WithMessage("Diğer maliyet negatif olamaz.");
        RuleFor(x => x.BrutGram).GreaterThanOrEqualTo(0)
            .When(x => x.BrutGram.HasValue)
            .WithMessage("Brüt gram negatif olamaz.");
        RuleFor(x => x.DigerBilesenGram).GreaterThanOrEqualTo(0).WithMessage("Diğer bileşen gramı negatif olamaz.");
        RuleFor(x => x.FireHesapTipi)
            .Must(t => string.IsNullOrWhiteSpace(t) || FireHesapTipleri.GecerliMi(t))
            .WithMessage("Fire hesap tipi geçersiz. Geçerli: Yok, Yuzde, GramBazli, Islem.");
        RuleFor(x => x.FireAsamasi)
            .Must(t => string.IsNullOrWhiteSpace(t) || FireAsamalari.GecerliMi(t))
            .WithMessage("Fire aşaması geçersiz. Geçerli: Yok, Alis, Uretim, Stok, Maliyet, Satis.");
        RuleFor(x => x.FireDegeri).GreaterThanOrEqualTo(0)
            .When(x => x.FireDegeri.HasValue)
            .WithMessage("Fire değeri negatif olamaz.");
        RuleFor(x => x.SatisFiyatiTipi)
            .Must(t => string.IsNullOrWhiteSpace(t) || UrunSatisFiyatiTipleri.GecerliMi(t))
            .WithMessage("Satış fiyatı tipi geçersiz. Geçerli: Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);

        RuleFor(x => x.UrunGrubuId).GreaterThan(0).When(x => x.UrunGrubuId.HasValue);
        RuleFor(x => x.KategoriId).GreaterThan(0).When(x => x.KategoriId.HasValue);
        RuleFor(x => x.MarkaId).GreaterThan(0).When(x => x.MarkaId.HasValue);
        RuleFor(x => x.BirimId).GreaterThan(0).When(x => x.BirimId.HasValue);
        RuleFor(x => x.MadenId).GreaterThan(0).When(x => x.MadenId.HasValue);
        RuleFor(x => x.AyarId).GreaterThan(0).When(x => x.AyarId.HasValue);
        RuleFor(x => x.AnaUrunId).GreaterThan(0).When(x => x.AnaUrunId.HasValue);
        RuleFor(x => x.Model).MaximumLength(150);
        RuleFor(x => x.Koleksiyon).MaximumLength(150);
        RuleFor(x => x.Uretici).MaximumLength(150);
        RuleFor(x => x.VaryantEtiketi).MaximumLength(100);

        RuleForEach(x => x.Barkodlar).SetValidator(new UrunBarkodOlusturDtoValidator())
            .When(x => x.Barkodlar is { Count: > 0 });
        RuleFor(x => x.Barkodlar)
            .Must(BarkodTekrariYok)
            .WithMessage("Aynı barkod birden fazla kez eklenemez.")
            .When(x => x.Barkodlar is { Count: > 0 });
        RuleForEach(x => x.Taslar).SetValidator(new UrunTasOlusturDtoValidator())
            .When(x => x.Taslar is { Count: > 0 });
        RuleForEach(x => x.Bilesenler).SetValidator(new UrunBilesenOlusturDtoValidator())
            .When(x => x.Bilesenler is { Count: > 0 });
        RuleForEach(x => x.Sertifikalar).SetValidator(new UrunSertifikaOlusturDtoValidator())
            .When(x => x.Sertifikalar is { Count: > 0 });
    }

    private static bool BarkodTekrariYok(IReadOnlyList<UrunBarkodOlusturDto>? barkodlar)
    {
        if (barkodlar is null || barkodlar.Count == 0)
        {
            return true;
        }

        var normalize = barkodlar
            .Select(b => (b.Barkod ?? string.Empty).Trim())
            .Where(b => b.Length > 0)
            .ToList();
        return normalize.Count == normalize.Distinct(StringComparer.OrdinalIgnoreCase).Count();
    }
}

public sealed class UrunGuncelleDtoValidator : AbstractValidator<UrunGuncelleDto>
{
    public UrunGuncelleDtoValidator()
    {
        RuleFor(x => x.UrunAdi)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(250).WithMessage("Ürün adı en fazla 250 karakter olabilir.");

        RuleFor(x => x.UrunTipi)
            .NotEmpty().WithMessage("Ürün tipi zorunludur.")
            .Must(UrunTipleri.GecerliMi)
            .WithMessage("Ürün tipi geçersiz. Geçerli: Taki, Kulce, Hurda, Maden, Tas, Sarf, Diger.");

        RuleFor(x => x.Gram).GreaterThanOrEqualTo(0)
            .When(x => x.Gram.HasValue)
            .WithMessage("Gram negatif olamaz.");

        RuleFor(x => x.IscilikTutari).GreaterThanOrEqualTo(0)
            .When(x => x.IscilikTutari.HasValue)
            .WithMessage("İşçilik tutarı negatif olamaz.");
        RuleFor(x => x.IscilikTuru).MaximumLength(50);
        RuleFor(x => x.TasMaliyeti).GreaterThanOrEqualTo(0).WithMessage("Taş maliyeti negatif olamaz.");
        RuleFor(x => x.DigerMaliyet).GreaterThanOrEqualTo(0).WithMessage("Diğer maliyet negatif olamaz.");
        RuleFor(x => x.BrutGram).GreaterThanOrEqualTo(0)
            .When(x => x.BrutGram.HasValue)
            .WithMessage("Brüt gram negatif olamaz.");
        RuleFor(x => x.DigerBilesenGram).GreaterThanOrEqualTo(0).WithMessage("Diğer bileşen gramı negatif olamaz.");
        RuleFor(x => x.FireHesapTipi)
            .Must(t => string.IsNullOrWhiteSpace(t) || FireHesapTipleri.GecerliMi(t))
            .WithMessage("Fire hesap tipi geçersiz. Geçerli: Yok, Yuzde, GramBazli, Islem.");
        RuleFor(x => x.FireAsamasi)
            .Must(t => string.IsNullOrWhiteSpace(t) || FireAsamalari.GecerliMi(t))
            .WithMessage("Fire aşaması geçersiz. Geçerli: Yok, Alis, Uretim, Stok, Maliyet, Satis.");
        RuleFor(x => x.FireDegeri).GreaterThanOrEqualTo(0)
            .When(x => x.FireDegeri.HasValue)
            .WithMessage("Fire değeri negatif olamaz.");
        RuleFor(x => x.SatisFiyatiTipi)
            .Must(t => string.IsNullOrWhiteSpace(t) || UrunSatisFiyatiTipleri.GecerliMi(t))
            .WithMessage("Satış fiyatı tipi geçersiz. Geçerli: Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar.");
        RuleFor(x => x.Aciklama).MaximumLength(2000);

        RuleFor(x => x.UrunGrubuId).GreaterThan(0).When(x => x.UrunGrubuId.HasValue);
        RuleFor(x => x.KategoriId).GreaterThan(0).When(x => x.KategoriId.HasValue);
        RuleFor(x => x.MarkaId).GreaterThan(0).When(x => x.MarkaId.HasValue);
        RuleFor(x => x.BirimId).GreaterThan(0).When(x => x.BirimId.HasValue);
        RuleFor(x => x.MadenId).GreaterThan(0).When(x => x.MadenId.HasValue);
        RuleFor(x => x.AyarId).GreaterThan(0).When(x => x.AyarId.HasValue);
        RuleFor(x => x.AnaUrunId).GreaterThan(0).When(x => x.AnaUrunId.HasValue);
        RuleFor(x => x.Model).MaximumLength(150);
        RuleFor(x => x.Koleksiyon).MaximumLength(150);
        RuleFor(x => x.Uretici).MaximumLength(150);
        RuleFor(x => x.VaryantEtiketi).MaximumLength(100);

        RuleForEach(x => x.Barkodlar).SetValidator(new UrunBarkodOlusturDtoValidator())
            .When(x => x.Barkodlar is { Count: > 0 });
        RuleFor(x => x.Barkodlar)
            .Must(BarkodTekrariYok)
            .WithMessage("Aynı barkod birden fazla kez eklenemez.")
            .When(x => x.Barkodlar is { Count: > 0 });
        RuleForEach(x => x.Taslar).SetValidator(new UrunTasOlusturDtoValidator())
            .When(x => x.Taslar is { Count: > 0 });
        RuleForEach(x => x.Bilesenler).SetValidator(new UrunBilesenOlusturDtoValidator())
            .When(x => x.Bilesenler is { Count: > 0 });
        RuleForEach(x => x.Sertifikalar).SetValidator(new UrunSertifikaOlusturDtoValidator())
            .When(x => x.Sertifikalar is { Count: > 0 });
    }

    private static bool BarkodTekrariYok(IReadOnlyList<UrunBarkodOlusturDto>? barkodlar)
    {
        if (barkodlar is null || barkodlar.Count == 0)
        {
            return true;
        }

        var normalize = barkodlar
            .Select(b => (b.Barkod ?? string.Empty).Trim())
            .Where(b => b.Length > 0)
            .ToList();
        return normalize.Count == normalize.Distinct(StringComparer.OrdinalIgnoreCase).Count();
    }
}

public sealed class UrunFiyatGuncelleDtoValidator : AbstractValidator<UrunFiyatGuncelleDto>
{
    public UrunFiyatGuncelleDtoValidator()
    {
        RuleFor(x => x.SatisFiyatiTipi)
            .NotEmpty().WithMessage("Satış fiyatı tipi zorunludur.")
            .Must(UrunSatisFiyatiTipleri.GecerliMi)
            .WithMessage("Satış fiyatı tipi geçersiz. Geçerli: Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar.");

        RuleFor(x => x.SatisFiyatiDegeri)
            .NotNull()
            .WithMessage("Bu fiyat tipi için değer girilmelidir.")
            .When(x => x.SatisFiyatiTipi is
                UrunSatisFiyatiTipleri.Sabit or
                UrunSatisFiyatiTipleri.MaliyetYuzdeKar or
                UrunSatisFiyatiTipleri.MaliyetSabitKar);

        RuleFor(x => x.SatisFiyatiDegeri).GreaterThanOrEqualTo(0)
            .When(x => x.SatisFiyatiDegeri.HasValue)
            .WithMessage("Fiyat değeri negatif olamaz.");
    }
}

public sealed class UrunBarkodOlusturDtoValidator : AbstractValidator<UrunBarkodOlusturDto>
{
    public UrunBarkodOlusturDtoValidator()
    {
        RuleFor(x => x.Barkod)
            .NotEmpty().WithMessage("Barkod zorunludur.")
            .MaximumLength(100).WithMessage("Barkod en fazla 100 karakter olabilir.")
            .Matches(@"^[A-Za-z0-9\-_./]+$")
            .WithMessage("Barkod yalnızca harf, rakam ve - _ . / karakterlerini içerebilir.");
        RuleFor(x => x.BarkodTipi)
            .Must(t => string.IsNullOrWhiteSpace(t) || UrunBarkodTipleri.GecerliMi(t))
            .WithMessage("Barkod tipi geçersiz. Geçerli: Ana, Ek, Etiket.");
    }
}

public sealed class UrunTasOlusturDtoValidator : AbstractValidator<UrunTasOlusturDto>
{
    public UrunTasOlusturDtoValidator()
    {
        RuleFor(x => x.TasId).GreaterThan(0).WithMessage("Taş türü zorunludur.");
        RuleFor(x => x.Adet).GreaterThan(0).WithMessage("Taş adedi 1 veya daha büyük olmalıdır.");
        RuleFor(x => x.Karat).GreaterThanOrEqualTo(0)
            .When(x => x.Karat.HasValue)
            .WithMessage("Karat negatif olamaz.");
        RuleFor(x => x.Renk).MaximumLength(UrunKurallari.TasRenkMaxUzunluk);
        RuleFor(x => x.Berraklik).MaximumLength(UrunKurallari.TasBerraklikMaxUzunluk);
        RuleFor(x => x.Kesim).MaximumLength(UrunKurallari.TasKesimMaxUzunluk);
        RuleFor(x => x.Aciklama).MaximumLength(UrunKurallari.TasAciklamaMaxUzunluk);
        RuleFor(x => x.BirimMaliyet).GreaterThanOrEqualTo(0)
            .When(x => x.BirimMaliyet.HasValue)
            .WithMessage("Birim maliyet negatif olamaz.");
    }
}

public sealed class UrunBilesenOlusturDtoValidator : AbstractValidator<UrunBilesenOlusturDto>
{
    public UrunBilesenOlusturDtoValidator()
    {
        RuleFor(x => x.BilesenTuru)
            .NotEmpty().WithMessage("Bileşen türü zorunludur.")
            .Must(UrunBilesenTurleri.GecerliMi)
            .WithMessage("Bileşen türü geçersiz. Geçerli: AltinDisiMetal, DigerMalzeme.");
        RuleFor(x => x.Aciklama).MaximumLength(500);
        RuleFor(x => x.Agirlik).GreaterThanOrEqualTo(0)
            .When(x => x.Agirlik.HasValue)
            .WithMessage("Ağırlık negatif olamaz.");
        RuleFor(x => x.Adet).GreaterThan(0).WithMessage("Adet 1 veya daha büyük olmalıdır.");
        RuleFor(x => x.BirimId).GreaterThan(0).When(x => x.BirimId.HasValue);
        RuleFor(x => x.BirimMaliyet).GreaterThanOrEqualTo(0)
            .When(x => x.BirimMaliyet.HasValue)
            .WithMessage("Birim maliyet negatif olamaz.");
    }
}

public sealed class UrunBilesenGuncelleDtoValidator : AbstractValidator<UrunBilesenGuncelleDto>
{
    public UrunBilesenGuncelleDtoValidator()
    {
        RuleFor(x => x.BilesenTuru)
            .NotEmpty().WithMessage("Bileşen türü zorunludur.")
            .Must(UrunBilesenTurleri.GecerliMi)
            .WithMessage("Bileşen türü geçersiz. Geçerli: AltinDisiMetal, DigerMalzeme.");
        RuleFor(x => x.Aciklama).MaximumLength(500);
        RuleFor(x => x.Agirlik).GreaterThanOrEqualTo(0)
            .When(x => x.Agirlik.HasValue)
            .WithMessage("Ağırlık negatif olamaz.");
        RuleFor(x => x.Adet).GreaterThan(0).WithMessage("Adet 1 veya daha büyük olmalıdır.");
        RuleFor(x => x.BirimId).GreaterThan(0).When(x => x.BirimId.HasValue);
        RuleFor(x => x.BirimMaliyet).GreaterThanOrEqualTo(0)
            .When(x => x.BirimMaliyet.HasValue)
            .WithMessage("Birim maliyet negatif olamaz.");
    }
}

public sealed class UrunSertifikaOlusturDtoValidator : AbstractValidator<UrunSertifikaOlusturDto>
{
    public UrunSertifikaOlusturDtoValidator()
    {
        RuleFor(x => x.SertifikaNo)
            .NotEmpty().WithMessage("Sertifika numarası zorunludur.")
            .MaximumLength(UrunKurallari.SertifikaNoMaxUzunluk);
        RuleFor(x => x.SertifikaTuru).MaximumLength(UrunKurallari.SertifikaTuruMaxUzunluk);
        RuleFor(x => x.SertifikaKurumu).MaximumLength(UrunKurallari.SertifikaKurumuMaxUzunluk);
        RuleFor(x => x.SertifikaTarihi)
            .Must(t => !t.HasValue || (t.Value.Year >= 1900 && t.Value.Year <= 2100))
            .WithMessage("Sertifika tarihi geçersiz.");
        RuleFor(x => x.Aciklama).MaximumLength(UrunKurallari.SertifikaAciklamaMaxUzunluk);
        RuleFor(x => x.BelgeAdi).MaximumLength(UrunKurallari.SertifikaBelgeAdiMaxUzunluk);
    }
}

public sealed class UrunSertifikaGuncelleDtoValidator : AbstractValidator<UrunSertifikaGuncelleDto>
{
    public UrunSertifikaGuncelleDtoValidator()
    {
        RuleFor(x => x.SertifikaNo)
            .NotEmpty().WithMessage("Sertifika numarası zorunludur.")
            .MaximumLength(UrunKurallari.SertifikaNoMaxUzunluk);
        RuleFor(x => x.SertifikaTuru).MaximumLength(UrunKurallari.SertifikaTuruMaxUzunluk);
        RuleFor(x => x.SertifikaKurumu).MaximumLength(UrunKurallari.SertifikaKurumuMaxUzunluk);
        RuleFor(x => x.SertifikaTarihi)
            .Must(t => !t.HasValue || (t.Value.Year >= 1900 && t.Value.Year <= 2100))
            .WithMessage("Sertifika tarihi geçersiz.");
        RuleFor(x => x.Aciklama).MaximumLength(UrunKurallari.SertifikaAciklamaMaxUzunluk);
        RuleFor(x => x.BelgeAdi).MaximumLength(UrunKurallari.SertifikaBelgeAdiMaxUzunluk);
    }
}

public sealed class MarkaOlusturDtoValidator : AbstractValidator<MarkaOlusturDto>
{
    public MarkaOlusturDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Kod).MaximumLength(50);
    }
}

public sealed class MarkaGuncelleDtoValidator : AbstractValidator<MarkaGuncelleDto>
{
    public MarkaGuncelleDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Kod).MaximumLength(50);
    }
}

public sealed class AyarOlusturDtoValidator : AbstractValidator<AyarOlusturDto>
{
    public AyarOlusturDtoValidator()
    {
        RuleFor(x => x.MadenId).GreaterThan(0);
        RuleFor(x => x.Kod).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Milyem).NotNull().GreaterThan(0).LessThanOrEqualTo(1);
        RuleFor(x => x.Aciklama).MaximumLength(500);
    }
}

public sealed class AyarGuncelleDtoValidator : AbstractValidator<AyarGuncelleDto>
{
    public AyarGuncelleDtoValidator()
    {
        RuleFor(x => x.MadenId).GreaterThan(0);
        RuleFor(x => x.Kod).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Milyem).NotNull().GreaterThan(0).LessThanOrEqualTo(1);
        RuleFor(x => x.Aciklama).MaximumLength(500);
    }
}

public sealed class UrunGrubuOlusturDtoValidator : AbstractValidator<UrunGrubuOlusturDto>
{
    public UrunGrubuOlusturDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Kod).MaximumLength(50);
        RuleFor(x => x.UstGrupId).GreaterThan(0).When(x => x.UstGrupId.HasValue);
    }
}

public sealed class UrunGrubuGuncelleDtoValidator : AbstractValidator<UrunGrubuGuncelleDto>
{
    public UrunGrubuGuncelleDtoValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Kod).MaximumLength(50);
        RuleFor(x => x.UstGrupId).GreaterThan(0).When(x => x.UstGrupId.HasValue);
    }
}
