using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>KullaniciTercihi.Tema — kullanıcıya özel arayüz teması.</summary>
public static class KullaniciTemalari
{
    public const string KlasikAltin = "KlasikAltin";
    public const string SadeLacivert = "SadeLacivert";
    public const string YuksekKontrast = "YuksekKontrast";

    public static readonly IReadOnlyList<string> Tum = [KlasikAltin, SadeLacivert, YuksekKontrast];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Tema geçersiz. Geçerli: KlasikAltin, SadeLacivert, YuksekKontrast.");
        }

        return deger!.Trim();
    }
}

/// <summary>KullaniciTercihi.Yogunluk — arayüz boşluk/yoğunluk tercihi.</summary>
public static class KullaniciYogunluklari
{
    public const string Normal = "Normal";
    public const string Kompakt = "Kompakt";

    public static readonly IReadOnlyList<string> Tum = [Normal, Kompakt];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Yoğunluk geçersiz. Geçerli: Normal, Kompakt.");
        }

        return deger!.Trim();
    }
}
