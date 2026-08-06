using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Cari kartı (firma bazlı) iş kuralları.</summary>
public static class CariKurallari
{
    public const int CariKoduMaxUzunluk = 50;
    public const int UnvanMaxUzunluk = 250;

    public static void CariKoduDogrula(string? cariKodu)
    {
        if (string.IsNullOrWhiteSpace(cariKodu))
        {
            throw new DomainDogrulamaException("Cari kodu zorunludur.");
        }

        var kod = cariKodu.Trim();
        if (kod.Length > CariKoduMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Cari kodu en fazla {CariKoduMaxUzunluk} karakter olabilir.");
        }
    }

    public static void UnvanDogrula(string? unvan)
    {
        if (string.IsNullOrWhiteSpace(unvan))
        {
            throw new DomainDogrulamaException("Cari ünvanı zorunludur.");
        }

        if (unvan.Trim().Length > UnvanMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Cari ünvanı en fazla {UnvanMaxUzunluk} karakter olabilir.");
        }
    }

    public static void CariTipiDogrula(string? cariTipi) =>
        _ = CariTipi.Olustur(cariTipi);

    /// <summary>Yeni veya güncellenen cari kartının temel alanlarını doğrular.</summary>
    public static void TemelAlanlariDogrula(
        string? cariKodu,
        string? unvan,
        string? cariTipi)
    {
        CariKoduDogrula(cariKodu);
        UnvanDogrula(unvan);
        CariTipiDogrula(cariTipi);
    }

    public static void FirmaUyumuDogrula(Cari cari, int calismaFirmaId)
    {
        ArgumentNullException.ThrowIfNull(cari);
        ErpKayitKurallari.FirmaUyumuDogrula(cari, calismaFirmaId);
    }

    /// <summary>Pasif cari üzerinde işlem (hareket, güncelleme vb.) yapılamaz.</summary>
    public static void IslemIcinAktifOlmali(Cari cari) =>
        AktiflikKurallari.IslemIcinAktifOlmali(cari, "Cari");
}
