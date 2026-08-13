using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Marka tanımı — FirmaId + Kod (dolu) business key.</summary>
public static class MarkaKurallari
{
    public const string KodTekrarMesaji = "Bu marka kodu zaten kayıtlı.";

    /// <summary>
    /// Aynı firmada dolu Kod tekrarı engeli (pasif kayıtlar dahil).
    /// Boş Kod UNIQUE dışı bırakılır (çoklu adsız kayıt).
    /// </summary>
    public static void KodTekrarOlmali(bool cakisma)
    {
        if (cakisma)
        {
            throw new DomainKuralIhlaliException(KodTekrarMesaji);
        }
    }
}
