using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Alış belgesi ve hesaplama kuralları.</summary>
public static class AlisKurallari
{
    public const string AlisNoOnEk = "AL";
    public const int AlisNoMax = 20;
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

    public static void AlisNoDogrula(string? alisNo)
    {
        if (string.IsNullOrWhiteSpace(alisNo))
        {
            throw new DomainDogrulamaException("Alış numarası zorunludur.");
        }

        if (alisNo.Trim().Length > AlisNoMax)
        {
            throw new DomainDogrulamaException($"Alış numarası en fazla {AlisNoMax} karakter olabilir.");
        }
    }

    public static string AlisNoBicimle(int sira)
    {
        if (sira <= 0)
        {
            throw new DomainDogrulamaException("Alış numara sırası geçersiz.");
        }

        return $"{AlisNoOnEk}{sira:D6}";
    }

    public static void AciklamaDogrula(string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > AciklamaMax)
        {
            throw new DomainDogrulamaException($"Açıklama en fazla {AciklamaMax} karakter olabilir.");
        }
    }

    public static void TarihDogrula(DateTime alisTarihi)
    {
        if (alisTarihi == default)
        {
            throw new DomainDogrulamaException("Alış tarihi zorunludur.");
        }
    }

    /// <summary>Merkezi hesaplama motoruna (C1) devreder — bkz. <see cref="KuyumculukHesapKurallari"/>.</summary>
    public static decimal Yuvarla(decimal tutar) => KuyumculukHesapKurallari.ParaYuvarla(tutar);

    /// <summary>Taş ve diğer ek maliyet bileşenleri (C-18) negatif olamaz — bkz. <see cref="KuyumculukHesapKurallari"/>.</summary>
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
            satirToplamlari, belgeIndirimTutari, "Alışta en az bir kalem olmalıdır.");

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
        _ = AlisOdemeTipleri.Dogrula(odemeTipi);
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
