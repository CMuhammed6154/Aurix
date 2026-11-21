using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// İşçilik tutarının nasıl hesaplandığını belirtir (C1 — merkezi kuyumculuk hesaplama motoru).
/// Yalnızca hesaplama girdisidir; Urun/AlisKalem/SatisKalem hâlâ tek bir sonuç alanı
/// (IscilikTutari — birim başına TRY) tutar, şema değişmez.
/// </summary>
public static class IscilikHesapTipleri
{
    /// <summary>Birim başına sabit TRY tutarı (gramdan bağımsız).</summary>
    public const string Sabit = "Sabit";
    /// <summary>TRY/gram oranı × ürünün birim gramı.</summary>
    public const string GramBasi = "GramBasi";
    /// <summary>Birim mal tutarının (birim fiyat) yüzdesi.</summary>
    public const string Yuzde = "Yuzde";

    public static readonly IReadOnlyList<string> Tum = [Sabit, GramBasi, Yuzde];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                "İşçilik hesap tipi geçersiz. Geçerli: Sabit, GramBasi, Yuzde.");
        }

        return deger!.Trim();
    }
}
