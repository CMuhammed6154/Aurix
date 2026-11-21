using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// FiyatListesi.FiyatlandirmaYontemi kalıcı değerleri (C7). Otomatik/Sabit/MaliyetYuzdeKar/
/// MaliyetSabitKar <see cref="UrunSatisFiyatiTipleri"/> ile birebir aynıdır ve merkezi motora
/// (<see cref="KuyumculukHesapKurallari.SatisFiyatiHesapla"/>) o isimlerle devredilir — yeniden
/// hesap mantığı yazılmaz. Manuel bu motora hiç girmez: fiyat listesi düzeyinde otomatik bir
/// öneri üretilmez, belge üzerinde elle girilen fiyat esas alınır.
/// </summary>
public static class FiyatListesiYontemleri
{
    public const string Otomatik = UrunSatisFiyatiTipleri.Otomatik;
    public const string Sabit = UrunSatisFiyatiTipleri.Sabit;
    public const string MaliyetYuzdeKar = UrunSatisFiyatiTipleri.MaliyetYuzdeKar;
    public const string MaliyetSabitKar = UrunSatisFiyatiTipleri.MaliyetSabitKar;
    public const string Manuel = "Manuel";

    public static readonly IReadOnlyList<string> Tum = [Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar, Manuel];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) && Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Sabit;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Fiyatlandırma yöntemi geçersiz. Geçerli: Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar, Manuel.");
        }

        return normalize;
    }

    /// <summary>Manuel hariç tüm yöntemler merkezi motordan (SatisFiyatiHesapla) otomatik hesaplanabilir.</summary>
    public static bool OtomatikHesaplanabilirMi(string tip) => !string.Equals(tip, Manuel, StringComparison.Ordinal);
}
