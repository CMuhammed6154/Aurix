using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>Rapor tarih dönemi (UTC takvim günü).</summary>
public static class RaporTarihDonemleri
{
    public const string Bugun = "Bugun";
    public const string Dun = "Dun";
    public const string BuHafta = "BuHafta";
    public const string BuAy = "BuAy";
    public const string GecenAy = "GecenAy";
    public const string Ozel = "Ozel";

    public static readonly IReadOnlyList<string> Tum =
        [Bugun, Dun, BuHafta, BuAy, GecenAy, Ozel];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.OrdinalIgnoreCase);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                "Rapor dönemi geçersiz. Geçerli: Bugun, Dun, BuHafta, BuAy, GecenAy, Ozel.");
        }

        var temiz = deger!.Trim();
        return Tum.First(x => x.Equals(temiz, StringComparison.OrdinalIgnoreCase));
    }
}
