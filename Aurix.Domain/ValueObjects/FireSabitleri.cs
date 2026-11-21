using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Ürün fire (üretim/rafinaj kaybı) hesap tipi (C4). "Yok" — fire takibi yapılmaz (varsayılan).
/// </summary>
public static class FireHesapTipleri
{
    public const string Yok = "Yok";
    /// <summary>Net altın gramının yüzdesi.</summary>
    public const string Yuzde = "Yuzde";
    /// <summary>Sabit gram miktarı.</summary>
    public const string GramBazli = "GramBazli";
    /// <summary>İşlem/üretim başına sabit gram miktarı (GramBazli ile aynı formül, ayrı anlam/raporlama).</summary>
    public const string Islem = "Islem";

    public static readonly IReadOnlyList<string> Tum = [Yok, Yuzde, GramBazli, Islem];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Yok;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Fire hesap tipi geçersiz. Geçerli: Yok, Yuzde, GramBazli, Islem.");
        }

        return normalize;
    }
}

/// <summary>
/// Fire'ın uygulandığı tek aşama (C4). Bir üründe fire yalnızca BİR aşamada tanımlanır —
/// aynı fire değerinin birden fazla aşamada uygulanması bu tekillik ile yapısal olarak engellenir.
/// </summary>
public static class FireAsamalari
{
    public const string Yok = "Yok";
    public const string Alis = "Alis";
    public const string Uretim = "Uretim";
    public const string Stok = "Stok";
    public const string Maliyet = "Maliyet";
    public const string Satis = "Satis";

    public static readonly IReadOnlyList<string> Tum = [Yok, Alis, Uretim, Stok, Maliyet, Satis];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Yok;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Fire aşaması geçersiz. Geçerli: Yok, Alis, Uretim, Stok, Maliyet, Satis.");
        }

        return normalize;
    }
}
