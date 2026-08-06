using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>
/// Cari hareket kuralları — her zaman Firma + Şube + Kullanıcı bağlamı gerektirir.
/// </summary>
public static class CariHareketKurallari
{
    public static void TutarlariDogrula(decimal borc, decimal alacak)
    {
        if (borc < 0)
        {
            throw new DomainDogrulamaException("Borç tutarı negatif olamaz.");
        }

        if (alacak < 0)
        {
            throw new DomainDogrulamaException("Alacak tutarı negatif olamaz.");
        }

        if (borc == 0 && alacak == 0)
        {
            throw new DomainDogrulamaException("Borç veya alacak tutarından en az biri sıfırdan büyük olmalıdır.");
        }
    }

    public static void HareketTipiDogrula(string? hareketTipi) =>
        _ = CariHareketTipleri.Dogrula(hareketTipi);

    public static void CariIdDogrula(int cariId)
    {
        if (cariId <= 0)
        {
            throw new DomainDogrulamaException("Cari kimliği geçersiz.");
        }
    }

    /// <summary>
    /// Hareket oluşturma / bağlama: firma + şube + kullanıcı + cari zorunlu.
    /// Yalnızca CariId ile hareket oluşturulamaz.
    /// </summary>
    public static void BaglamDogrula(int firmaId, int subeId, int cariId, int kullaniciId)
    {
        FirmaCalismaKurallari.CalismaBaglamiDogrula(firmaId, subeId, kullaniciId);
        CariIdDogrula(cariId);
    }

    public static void HareketiDogrula(CariHareket hareket)
    {
        ArgumentNullException.ThrowIfNull(hareket);
        BaglamDogrula(
            hareket.FirmaId,
            hareket.SubeId,
            hareket.CariId,
            hareket.OlusturanKullaniciId);
        HareketTipiDogrula(hareket.HareketTipi);
        TutarlariDogrula(hareket.Borc, hareket.Alacak);

        if (hareket.HareketTarihi == default)
        {
            throw new DomainDogrulamaException("Hareket tarihi zorunludur.");
        }
    }

    /// <summary>Hareketin cari kartı ile firma uyumu (cari.FirmaId == hareket.FirmaId).</summary>
    public static void CariFirmaUyumuDogrula(Cari cari, CariHareket hareket)
    {
        ArgumentNullException.ThrowIfNull(cari);
        ArgumentNullException.ThrowIfNull(hareket);

        if (cari.Id > 0 && hareket.CariId > 0 && cari.Id != hareket.CariId)
        {
            throw new DomainKuralIhlaliException(
                "Hareket, belirtilen cari kartına ait değil.",
                DomainHataKodlari.Kural);
        }

        ErpKayitKurallari.FirmaUyumuDogrula(cari.FirmaId, hareket.FirmaId);
        CariKurallari.IslemIcinAktifOlmali(cari);
    }
}
