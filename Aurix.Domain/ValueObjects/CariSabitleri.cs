using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>CariAdres.AdresTipi kalıcı değerleri.</summary>
public static class CariAdresTipleri
{
    public const string Fatura = "Fatura";
    public const string Sevk = "Sevk";
    public const string Diger = "Diger";

    public static readonly IReadOnlyList<string> Tum = [Fatura, Sevk, Diger];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                "Adres tipi geçersiz. Geçerli değerler: Fatura, Sevk, Diger.");
        }

        return deger!.Trim();
    }
}

/// <summary>CariHareket.HareketTipi kalıcı değerleri.</summary>
public static class CariHareketTipleri
{
    public const string Borc = "Borc";
    public const string Alacak = "Alacak";
    public const string Acilis = "Acilis";
    public const string Odeme = "Odeme";
    public const string Tahsilat = "Tahsilat";

    public static readonly IReadOnlyList<string> Tum =
    [
        Borc,
        Alacak,
        Acilis,
        Odeme,
        Tahsilat
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new DomainDogrulamaException("Hareket tipi zorunludur.");
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                $"Hareket tipi geçersiz: '{normalize}'.");
        }

        return normalize;
    }
}
