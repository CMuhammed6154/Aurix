using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Ürün grubu tanımı — FirmaId + Kod (dolu) business key.</summary>
public static class UrunGrubuKurallari
{
    public const string KodTekrarMesaji = "Bu ürün grubu kodu zaten kayıtlı.";

    /// <summary>
    /// Aynı firmada dolu Kod tekrarı engeli (pasif kayıtlar dahil).
    /// Boş Kod UNIQUE dışı bırakılır.
    /// </summary>
    public static void KodTekrarOlmali(bool cakisma)
    {
        if (cakisma)
        {
            throw new DomainKuralIhlaliException(KodTekrarMesaji);
        }
    }
}
