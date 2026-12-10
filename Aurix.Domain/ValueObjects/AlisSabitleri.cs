using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>Alis.AlisTuru kalıcı değerleri: tedarikçi alışı veya müşteriden hurda alımı.</summary>
public static class AlisTurleri
{
    public const string Normal = "Normal";
    public const string Hurda = "Hurda";

    public static bool GecerliMi(string? deger) => deger is Normal or Hurda;
}

/// <summary>Alis.Durum kalıcı değerleri.</summary>
public static class AlisDurumlari
{
    public const string Taslak = "Taslak";
    public const string Tamamlandi = "Tamamlandi";
    public const string Iptal = "Iptal";

    public static readonly IReadOnlyList<string> Tum = [Taslak, Tamamlandi, Iptal];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Alış durumu geçersiz. Geçerli: Taslak, Tamamlandi, Iptal.");
        }

        return deger!.Trim();
    }

    public static bool DuzenlenebilirMi(string durum) => Dogrula(durum) == Taslak;
    public static bool TamamlanabilirMi(string durum) => Dogrula(durum) == Taslak;
    public static bool IptalEdilebilirMi(string durum) => Dogrula(durum) == Tamamlandi;
}

public static class AlisOdemeTipleri
{
    public const string Nakit = "Nakit";
    public const string HavaleEft = "HavaleEft";
    public const string KrediKarti = "KrediKarti";
    public const string Diger = "Diger";

    public static readonly IReadOnlyList<string> Tum = [Nakit, HavaleEft, KrediKarti, Diger];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                $"Ödeme tipi geçersiz. Geçerli: {string.Join(", ", Tum)}.");
        }

        return deger!.Trim();
    }
}

public static class AlisParaBirimleri
{
    public static bool GecerliMi(string? deger) => KasaParaBirimleri.GecerliMi(deger);
    public static string Dogrula(string? deger) => KasaParaBirimleri.Dogrula(deger);
    public static IReadOnlyList<string> Tum => KasaParaBirimleri.Tum;
}
