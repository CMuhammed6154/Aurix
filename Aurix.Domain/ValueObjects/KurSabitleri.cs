using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>Kur.KurTuru kalıcı değerleri.</summary>
public static class KurTurleri
{
    public const string Altin = "Altin";
    public const string Doviz = "Doviz";

    public static readonly IReadOnlyList<string> Tum = [Altin, Doviz];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Kur türü geçersiz. Geçerli: Altin, Doviz.");
        }

        return deger!.Trim();
    }
}

/// <summary>Kur.Kaynak — harici API için genişletilebilir; V1 yalnızca Manuel kullanılır.</summary>
public static class KurKaynaklari
{
    public const string Manuel = "Manuel";
    public const string Api = "Api";
    public const string Sistem = "Sistem";

    public static readonly IReadOnlyList<string> Tum = [Manuel, Api, Sistem];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Kur kaynağı geçersiz. Geçerli: Manuel, Api, Sistem.");
        }

        return deger!.Trim();
    }
}

/// <summary>
/// Kur.ParaBirimi (kurun ifade edildiği para) — genişletilebilir öneri listesi.
/// Hardcoded tek kaynak değil; yeni kodlar domain doğrulaması ile eklenebilir.
/// </summary>
public static class KurParaBirimleri
{
    public const string Try = "TRY";
    public const string Usd = "USD";
    public const string Eur = "EUR";
    public const string Gbp = "GBP";

    /// <summary>UI / seed önerileri; doğrulama bu listeyle sınırlı değildir.</summary>
    public static readonly IReadOnlyList<string> Onerilen = [Try, Usd, Eur, Gbp];

    public static bool GecerliMi(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return false;
        }

        var k = deger.Trim().ToUpperInvariant();
        return k.Length is >= 3 and <= 3 && k.All(char.IsLetter);
    }

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Para birimi 3 harfli ISO kodu olmalıdır (örn. TRY, USD).");
        }

        return deger!.Trim().ToUpperInvariant();
    }
}

/// <summary>Döviz / altın kur kodu önerileri (zorunlu enum değil).</summary>
public static class KurKodOnerileri
{
    public static readonly IReadOnlyList<string> Doviz = ["USD", "EUR", "GBP"];
    public static readonly IReadOnlyList<string> Altin = ["HAS", "A24", "A22", "A18", "A14"];
}
