using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Ürün grubu tanımı — FirmaId + Kod (dolu) business key + ürün kullanım kuralları.</summary>
public static class UrunGrubuKurallari
{
    public const string KodTekrarMesaji = "Bu ürün grubu kodu zaten kayıtlı.";
    public const string PasifSecimMesaji = "Pasif ürün grubu seçilemez.";
    public const string FizikselSilmeMesaji =
        "Ürün grubu fiziksel olarak silinemez; pasife alın. Kullanılan gruplar ürünlerde korunur.";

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

    /// <summary>
    /// Yeni ürün veya yeni seçimde grup aktif olmalı.
    /// Mevcut ürünün zaten bağlı olduğu pasif grup korunabilir.
    /// </summary>
    public static void SecimIcinUygunOlmali(bool aktifMi, bool yeniSecimMi)
    {
        if (yeniSecimMi && !aktifMi)
        {
            throw new DomainKuralIhlaliException(PasifSecimMesaji);
        }
    }

    /// <summary>Fiziksel silme yok — tanım standardı.</summary>
    public static void FizikselSilmeYasak()
    {
        throw new DomainKuralIhlaliException(FizikselSilmeMesaji);
    }
}
