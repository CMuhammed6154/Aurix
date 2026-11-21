using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Kur kayıt ve altın has hesaplama kuralları (Ayar.Milyem ile uyumlu).</summary>
public static class KurKurallari
{
    public const int KodMax = 20;
    public const int AdMax = 100;
    public const int KurHassasiyet = 6;
    public const int HasHassasiyet = 6;
    public const int ParaHassasiyet = 2;
    public const decimal TamAyarPayda = 24m;

    public static void BaglamDogrula(int firmaId, int kullaniciId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }
    }

    public static string KodDogrula(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Kur kodu zorunludur.");
        }

        var k = kod.Trim().ToUpperInvariant();
        if (k.Length > KodMax)
        {
            throw new DomainDogrulamaException($"Kur kodu en fazla {KodMax} karakter olabilir.");
        }

        return k;
    }

    public static string AdDogrula(string? ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Kur adı zorunludur.");
        }

        var a = ad.Trim();
        if (a.Length > AdMax)
        {
            throw new DomainDogrulamaException($"Kur adı en fazla {AdMax} karakter olabilir.");
        }

        return a;
    }

    public static void TarihDogrula(DateTime tarih)
    {
        if (tarih == default)
        {
            throw new DomainDogrulamaException("Kur tarihi zorunludur.");
        }
    }

    /// <summary>
    /// Aynı firma + kur türü + kod + takvim günü için tek kayıt (UNIQUE business key).
    /// </summary>
    public static void AyniGunTekrarOlmali(bool ayniBusinessKeyVarMi)
    {
        if (ayniBusinessKeyVarMi)
        {
            throw new DomainKuralIhlaliException("Bu tarih için aynı kur zaten kayıtlı.");
        }
    }

    public static decimal KurYuvarla(decimal tutar) =>
        Math.Round(tutar, KurHassasiyet, MidpointRounding.AwayFromZero);

    /// <summary>Hatalı/sıfır kurun kaydedilmesini engeller (C2) — kur > 0 olmalıdır.</summary>
    public static decimal TutarDogrula(decimal tutar, string alanAdi)
    {
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException($"{alanAdi} sıfırdan büyük olmalıdır.");
        }

        return KurYuvarla(tutar);
    }

    /// <summary>
    /// Has = Gram × Milyem. Milyem mevcut Ayar tanımındaki 0–1 saflık oranıdır
    /// (örn. 22 ayar ≈ 22/24).
    /// </summary>
    public static decimal HasHesapla(decimal gram, decimal milyem)
    {
        if (gram < 0)
        {
            throw new DomainDogrulamaException("Gram negatif olamaz.");
        }

        if (milyem is <= 0 or > 1)
        {
            throw new DomainDogrulamaException("Milyem 0 ile 1 arasında olmalıdır.");
        }

        return Math.Round(gram * milyem, HasHassasiyet, MidpointRounding.AwayFromZero);
    }

    /// <summary>Ayar sayısı → milyem (örn. 22 → 22/24). Ürün Ayar.Milyem yoksa kullanılır.</summary>
    public static decimal AyarOraniHesapla(decimal ayarSayisi)
    {
        if (ayarSayisi <= 0 || ayarSayisi > TamAyarPayda)
        {
            throw new DomainDogrulamaException($"Ayar sayısı 0 ile {TamAyarPayda} arasında olmalıdır.");
        }

        return Math.Round(ayarSayisi / TamAyarPayda, HasHassasiyet, MidpointRounding.AwayFromZero);
    }

    public static decimal HasHesaplaAyarSayisindan(decimal gram, decimal ayarSayisi) =>
        HasHesapla(gram, AyarOraniHesapla(ayarSayisi));

    /// <summary>
    /// Bir tutarı kaynak para biriminden hedef para birimine çevirir. En az biri TRY olmalıdır
    /// (döviz-döviz çapraz çevrim desteklenmez). Aynı para biriminde çevrim yapılmaz, kur null döner.
    /// Yabancı → TRY: Alış kuru. TRY → Yabancı: Satış kuru.
    /// </summary>
    public static (decimal Tutar, decimal? KurDegeri) ParaBirimiCevir(
        decimal tutar,
        string kaynakParaBirimi,
        string hedefParaBirimi,
        decimal? yabanciAlisKuru,
        decimal? yabanciSatisKuru)
    {
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Tutar sıfırdan büyük olmalıdır.");
        }

        var kaynak = KasaParaBirimleri.Dogrula(kaynakParaBirimi);
        var hedef = KasaParaBirimleri.Dogrula(hedefParaBirimi);

        if (string.Equals(kaynak, hedef, StringComparison.Ordinal))
        {
            return (Math.Round(tutar, ParaHassasiyet, MidpointRounding.AwayFromZero), null);
        }

        if (kaynak != KasaParaBirimleri.Try && hedef != KasaParaBirimleri.Try)
        {
            throw new DomainDogrulamaException(
                "Döviz-döviz dönüşümü desteklenmiyor; para birimlerinden en az biri TRY olmalıdır.");
        }

        if (string.Equals(hedef, KasaParaBirimleri.Try, StringComparison.Ordinal))
        {
            if (yabanciAlisKuru is not > 0)
            {
                throw new DomainKuralIhlaliException($"{kaynak} için geçerli bir alış kuru bulunamadı.");
            }

            var tr = Math.Round(tutar * yabanciAlisKuru.Value, ParaHassasiyet, MidpointRounding.AwayFromZero);
            return (tr, yabanciAlisKuru.Value);
        }

        if (yabanciSatisKuru is not > 0)
        {
            throw new DomainKuralIhlaliException($"{hedef} için geçerli bir satış kuru bulunamadı.");
        }

        var yabanci = Math.Round(tutar / yabanciSatisKuru.Value, ParaHassasiyet, MidpointRounding.AwayFromZero);
        return (yabanci, yabanciSatisKuru.Value);
    }
}
