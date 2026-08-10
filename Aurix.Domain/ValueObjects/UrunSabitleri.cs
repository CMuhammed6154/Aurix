using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>UrunBarkod.BarkodTipi kalıcı değerleri.</summary>
public static class UrunBarkodTipleri
{
    public const string Ana = "Ana";
    public const string Ek = "Ek";
    public const string Etiket = "Etiket";

    public static readonly IReadOnlyList<string> Tum = [Ana, Ek, Etiket];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Ana;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Barkod tipi geçersiz. Geçerli: Ana, Ek, Etiket.");
        }

        return normalize;
    }
}

/// <summary>Urun.EntegrasyonDurumu kalıcı değerleri (DB VARCHAR).</summary>
public static class UrunEntegrasyonDurumlari
{
    public const string Eslesmedi = "Eslesmedi";
    public const string Eslesti = "Eslesti";
    public const string Hata = "Hata";

    public static readonly IReadOnlyList<string> Tum = [Eslesmedi, Eslesti, Hata];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Eslesmedi;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Entegrasyon durumu geçersiz. Geçerli: Eslesmedi, Eslesti, Hata.");
        }

        return normalize;
    }
}
