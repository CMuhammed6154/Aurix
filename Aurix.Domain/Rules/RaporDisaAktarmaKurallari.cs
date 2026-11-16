using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Rapor dışa aktarma format ve boyut doğrulama kuralları.</summary>
public static class RaporDisaAktarmaKurallari
{
    public static string FormatDogrula(string? format)
    {
        var f = string.IsNullOrWhiteSpace(format)
            ? DisaAktarmaFormatlari.Csv
            : format.Trim().ToLowerInvariant();

        if (!DisaAktarmaFormatlari.GecerliMi(f))
        {
            throw new DomainDogrulamaException(
                $"Geçersiz dışa aktarma formatı. Desteklenen formatlar: {string.Join(", ", DisaAktarmaFormatlari.Tum)}.");
        }

        return f;
    }

    /// <summary>Filtrelerle eşleşen satır sayısı format için izin verilen üst sınırı aşarsa reddeder.</summary>
    public static void SatirSayisiDogrula(int satirSayisi, string format)
    {
        var maxSatir = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        if (satirSayisi > maxSatir)
        {
            throw new DomainKuralIhlaliException(
                $"Seçilen filtrelerle {satirSayisi:N0} kayıt bulundu; {format.ToUpperInvariant()} dışa aktarımı en fazla " +
                $"{maxSatir:N0} kayıtla sınırlıdır. Lütfen tarih aralığını veya filtreleri daraltın.");
        }
    }
}
