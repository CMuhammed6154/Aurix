namespace Aurix.Domain.Rules;

/// <summary>Kuyumcu tarzı ayar fiyatı: has (24) üzerinden milyem.</summary>
public static class KurCanliKurallari
{
    /// <summary>Has (24 ayar) fiyatından hedef ayar fiyatı.</summary>
    public static decimal AyarFiyati(decimal hasFiyat, int ayar)
    {
        if (hasFiyat < 0)
            throw new ArgumentOutOfRangeException(nameof(hasFiyat));
        if (ayar is < 1 or > 24)
            throw new ArgumentOutOfRangeException(nameof(ayar));

        return Math.Round(hasFiyat * ayar / 24m, 4, MidpointRounding.AwayFromZero);
    }
}
