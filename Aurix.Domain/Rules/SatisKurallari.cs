using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Satış belgesi ve hesaplama kuralları.</summary>
public static class SatisKurallari
{
    public const string SatisNoOnEk = "SF";
    public const int SatisNoMax = 20;
    public const int AciklamaMax = 2000;
    public const int ParaHassasiyet = 2;

    public static void BaglamDogrula(int firmaId, int subeId, int kullaniciId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (subeId <= 0)
        {
            throw new DomainDogrulamaException("Şube zorunludur.");
        }

        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }
    }

    public static void SatisNoDogrula(string? satisNo)
    {
        if (string.IsNullOrWhiteSpace(satisNo))
        {
            throw new DomainDogrulamaException("Satış numarası zorunludur.");
        }

        if (satisNo.Trim().Length > SatisNoMax)
        {
            throw new DomainDogrulamaException($"Satış numarası en fazla {SatisNoMax} karakter olabilir.");
        }
    }

    public static string SatisNoBicimle(int sira)
    {
        if (sira <= 0)
        {
            throw new DomainDogrulamaException("Satış numara sırası geçersiz.");
        }

        return $"{SatisNoOnEk}{sira:D6}";
    }

    public static void AciklamaDogrula(string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > AciklamaMax)
        {
            throw new DomainDogrulamaException($"Açıklama en fazla {AciklamaMax} karakter olabilir.");
        }
    }

    public static void TarihDogrula(DateTime satisTarihi)
    {
        if (satisTarihi == default)
        {
            throw new DomainDogrulamaException("Satış tarihi zorunludur.");
        }
    }

    /// <summary>Merkezi hesaplama motoruna (C1) devreder — bkz. <see cref="KuyumculukHesapKurallari"/>.</summary>
    public static decimal Yuvarla(decimal tutar) => KuyumculukHesapKurallari.ParaYuvarla(tutar);

    /// <summary>Taş ve diğer ek maliyet bileşenleri (C6) negatif olamaz — bkz. <see cref="KuyumculukHesapKurallari"/>.</summary>
    public static void MaliyetBilesenleriDogrula(decimal tasMaliyeti, decimal digerMaliyet) =>
        KuyumculukHesapKurallari.MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);

    public static decimal SatirToplamiHesapla(
        decimal miktar,
        decimal birimFiyat,
        decimal indirimTutari,
        decimal? kdvOrani = null,
        decimal iscilikTutari = 0,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0)
    {
        var brut = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            miktar, birimFiyat, iscilikTutari, tasMaliyeti, digerMaliyet);
        return KuyumculukHesapKurallari.KalemNetToplamHesapla(brut, indirimTutari, kdvOrani);
    }

    public static (decimal AraToplam, decimal GenelToplam) BelgeToplamiHesapla(
        IReadOnlyList<decimal> satirToplamlari,
        decimal belgeIndirimTutari) =>
        KuyumculukHesapKurallari.BelgeToplamiHesapla(
            satirToplamlari, belgeIndirimTutari, "Satışta en az bir kalem olmalıdır.");

    public static void OdemeToplamiEslesmeli(decimal genelToplam, decimal odemeToplami) =>
        OdemeToplamiDogrula(genelToplam, odemeToplami, cariId: null);

    /// <summary>
    /// Cari yoksa ödeme = genel toplam (peşin).
    /// Cari varsa 0 ≤ ödeme ≤ genel (veresiye / kısmi / peşin); fazla ödeme yasak.
    /// </summary>
    public static void OdemeToplamiDogrula(decimal genelToplam, decimal odemeToplami, int? cariId) =>
        KuyumculukHesapKurallari.OdemeToplamiDogrula(genelToplam, odemeToplami, cariId);

    public static void KalemDogrula(
        int urunId,
        decimal miktar,
        decimal? gram,
        decimal? hasGram,
        decimal birimFiyat,
        decimal indirimTutari)
    {
        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün zorunludur.");
        }

        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Miktar sıfırdan büyük olmalıdır.");
        }

        if (birimFiyat < 0)
        {
            throw new DomainDogrulamaException("Birim fiyat negatif olamaz.");
        }

        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("İndirim tutarı negatif olamaz.");
        }

        KuyumculukHesapKurallari.KalemGramHasDogrula(miktar, gram, hasGram);
    }

    public static void OdemeDogrula(int kasaId, decimal tutar, string? odemeTipi)
    {
        _ = SatisOdemeTipleri.Dogrula(odemeTipi);
        if (kasaId <= 0)
        {
            throw new DomainDogrulamaException("Kasa zorunludur.");
        }

        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Ödeme tutarı sıfırdan büyük olmalıdır.");
        }
    }
}
