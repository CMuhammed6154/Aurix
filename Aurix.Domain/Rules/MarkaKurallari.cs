using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Marka tanımı — FirmaId + Kod (dolu) business key + ürün kullanım kuralları.</summary>
public static class MarkaKurallari
{
    public const string KodTekrarMesaji = "Bu marka kodu zaten kayıtlı.";
    public const string PasifSecimMesaji = "Pasif marka seçilemez.";
    public const string FizikselSilmeMesaji =
        "Marka fiziksel olarak silinemez; pasife alın. Kullanılan markalar ürünlerde korunur.";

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

    /// <summary>
    /// Yeni ürün veya yeni seçimde marka aktif olmalı.
    /// Mevcut ürünün zaten bağlı olduğu pasif marka korunabilir (mevcutId eşleşmesi).
    /// </summary>
    public static void SecimIcinUygunOlmali(bool aktifMi, bool yeniSecimMi)
    {
        if (yeniSecimMi && !aktifMi)
        {
            throw new DomainKuralIhlaliException(PasifSecimMesaji);
        }
    }

    /// <summary>Fiziksel silme yok — CariGrubu / tanım standardı.</summary>
    public static void FizikselSilmeYasak()
    {
        throw new DomainKuralIhlaliException(FizikselSilmeMesaji);
    }
}
