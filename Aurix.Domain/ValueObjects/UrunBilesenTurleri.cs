using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// UrunBilesen.BilesenTuru kalıcı değerleri (C9). Değerli taş bileşenleri zaten
/// <see cref="Entities.UrunTas"/>/<see cref="Entities.Tas"/> ile yönetilir; bu tür yalnızca
/// taş olmayan (metal/diğer malzeme) bileşenler içindir — aynı veriyi iki yerde tutmamak için
/// taşlarla kesişmez.
/// </summary>
public static class UrunBilesenTurleri
{
    /// <summary>Altın dışı metal (gümüş kilit, çelik aksam vb.).</summary>
    public const string AltinDisiMetal = "AltinDisiMetal";
    /// <summary>Diğer malzeme (kordon, deri, iplik vb.).</summary>
    public const string DigerMalzeme = "DigerMalzeme";

    public static readonly IReadOnlyList<string> Tum = [AltinDisiMetal, DigerMalzeme];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) && Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                $"Bileşen türü geçersiz. Geçerli: {string.Join(", ", Tum)}.");
        }

        return deger!.Trim();
    }
}
