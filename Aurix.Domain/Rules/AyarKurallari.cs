using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Ayar (kuyumculuk altın/gümüş/platin saflık) tanımı iş kuralları — C5.</summary>
public static class AyarKurallari
{
    public const string KodTekrarMesaji = "Bu madende aynı kodda bir ayar zaten tanımlı.";

    /// <summary>Aynı firma + maden içinde mükerrer ayar kodu engellenir.</summary>
    public static void KodTekrarOlmali(bool cakisma)
    {
        if (cakisma)
        {
            throw new DomainKuralIhlaliException(KodTekrarMesaji);
        }
    }

    /// <summary>
    /// Yeni seçimde ayar aktif olmalı (C5). Ürünün zaten bağlı olduğu pasif ayar korunabilir —
    /// geçmiş kayıtlar bu kontrolden etkilenmez.
    /// </summary>
    public static void SecimIcinUygunOlmali(bool aktifMi, bool yeniSecimMi)
    {
        if (yeniSecimMi && !aktifMi)
        {
            throw new DomainKuralIhlaliException("Seçilen ayar pasif durumda; yeni işlemlerde kullanılamaz.");
        }
    }
}
