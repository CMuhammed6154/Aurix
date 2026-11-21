using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Urun.SatisFiyatiTipi kalıcı değerleri (C3 — satış fiyatlandırma yöntemi).
/// Otomatik/MaliyetYuzdeKar/MaliyetSabitKar güncel maliyete (ve Otomatik ayrıca güncel kura)
/// bağlı olarak toplu güncellemede yeniden hesaplanır; Sabit asla otomatik değiştirilmez
/// (manuel girilen veya sabitlenen fiyat — kullanıcı onayı olmadan dokunulmaz).
/// </summary>
public static class UrunSatisFiyatiTipleri
{
    /// <summary>Güncel has kuru × has gram + işçilik + taş/diğer — kur değişince otomatik güncellenir.</summary>
    public const string Otomatik = "Otomatik";
    /// <summary>Sabit/manuel fiyat — toplu güncellemede asla değiştirilmez.</summary>
    public const string Sabit = "Sabit";
    /// <summary>Güncel maliyet × (1 + KarOrani/100).</summary>
    public const string MaliyetYuzdeKar = "MaliyetYuzdeKar";
    /// <summary>Güncel maliyet + KarTutari.</summary>
    public const string MaliyetSabitKar = "MaliyetSabitKar";

    public static readonly IReadOnlyList<string> Tum = [Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar];

    /// <summary>Maliyet/kur değiştiğinde toplu güncellemenin dokunabileceği tipler.</summary>
    public static readonly IReadOnlyList<string> OtomatikGuncellenebilir = [Otomatik, MaliyetYuzdeKar, MaliyetSabitKar];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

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
                "Satış fiyatı tipi geçersiz. Geçerli: Otomatik, Sabit, MaliyetYuzdeKar, MaliyetSabitKar.");
        }

        return normalize;
    }

    public static bool OtomatikGuncellenebilirMi(string tip) => OtomatikGuncellenebilir.Contains(tip, StringComparer.Ordinal);
}
