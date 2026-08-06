using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Aktif / pasif durum iş kuralları.</summary>
public static class AktiflikKurallari
{
    public static bool IslemIcinAktifOlmaliMi(bool aktifMi) => aktifMi;

    /// <summary>Pasif kayıtta değişiklik / işlem yapılamaz.</summary>
    public static void IslemIcinAktifOlmali(IAktiflikDurumlu kayit, string? kayitAdi = null)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        if (kayit.AktifMi)
        {
            return;
        }

        var ad = string.IsNullOrWhiteSpace(kayitAdi) ? "Kayıt" : kayitAdi;
        throw new DomainKuralIhlaliException(
            $"{ad} pasif olduğu için işlem yapılamaz.",
            DomainHataKodlari.PasifKayit);
    }
}
