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

    public static decimal Yuvarla(decimal tutar) =>
        Math.Round(tutar, ParaHassasiyet, MidpointRounding.AwayFromZero);

    /// <summary>Taş ve diğer ek maliyet bileşenleri (C-18) negatif olamaz.</summary>
    public static void MaliyetBilesenleriDogrula(decimal tasMaliyeti, decimal digerMaliyet)
    {
        if (tasMaliyeti < 0)
        {
            throw new DomainDogrulamaException("Taş maliyeti negatif olamaz.");
        }

        if (digerMaliyet < 0)
        {
            throw new DomainDogrulamaException("Diğer maliyet negatif olamaz.");
        }
    }

    public static decimal SatirToplamiHesapla(
        decimal miktar,
        decimal birimFiyat,
        decimal indirimTutari,
        decimal? kdvOrani = null,
        decimal iscilikTutari = 0,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0)
    {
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

        if (iscilikTutari < 0)
        {
            throw new DomainDogrulamaException("İşçilik tutarı negatif olamaz.");
        }

        MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);

        var malTutari = Yuvarla(miktar * birimFiyat);
        var iscilikToplami = Yuvarla(miktar * iscilikTutari);
        var tasToplami = Yuvarla(miktar * tasMaliyeti);
        var digerToplami = Yuvarla(miktar * digerMaliyet);
        var brut = Yuvarla(malTutari + iscilikToplami + tasToplami + digerToplami);
        if (indirimTutari > brut)
        {
            throw new DomainKuralIhlaliException("Satır indirimi satır tutarından büyük olamaz.");
        }

        var net = Yuvarla(brut - indirimTutari);
        if (kdvOrani is > 0)
        {
            if (kdvOrani > 100)
            {
                throw new DomainDogrulamaException("KDV oranı geçersiz.");
            }

            net = Yuvarla(net * (1 + (kdvOrani.Value / 100m)));
        }

        return net;
    }

    public static (decimal AraToplam, decimal GenelToplam) BelgeToplamiHesapla(
        IReadOnlyList<decimal> satirToplamlari,
        decimal belgeIndirimTutari)
    {
        if (satirToplamlari.Count == 0)
        {
            throw new DomainDogrulamaException("Alışta en az bir kalem olmalıdır.");
        }

        if (belgeIndirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        var ara = Yuvarla(satirToplamlari.Sum());
        if (belgeIndirimTutari > ara)
        {
            throw new DomainKuralIhlaliException("Belge indirimi ara toplamdan büyük olamaz.");
        }

        var genel = Yuvarla(ara - belgeIndirimTutari);
        if (genel < 0)
        {
            throw new DomainKuralIhlaliException("Genel toplam negatif olamaz.");
        }

        return (ara, genel);
    }

    public static void OdemeToplamiEslesmeli(decimal genelToplam, decimal odemeToplami) =>
        OdemeToplamiDogrula(genelToplam, odemeToplami, cariId: null);

    /// <summary>
    /// Cari yoksa ödeme = genel toplam (peşin).
    /// Cari varsa 0 ≤ ödeme ≤ genel (veresiye / kısmi / peşin); fazla ödeme yasak.
    /// </summary>
    public static void OdemeToplamiDogrula(decimal genelToplam, decimal odemeToplami, int? cariId)
    {
        var genel = Yuvarla(genelToplam);
        var odeme = Yuvarla(odemeToplami);
        if (odeme < 0)
        {
            throw new DomainDogrulamaException("Ödeme toplamı negatif olamaz.");
        }

        if (odeme > genel)
        {
            throw new DomainKuralIhlaliException("Ödeme toplamı genel toplamı aşamaz.");
        }

        if (cariId is > 0)
        {
            return;
        }

        if (odeme != genel)
        {
            throw new DomainKuralIhlaliException(
                "Ödeme toplamı genel toplam ile eşit olmalıdır.");
        }
    }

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

        if (gram is < 0)
        {
            throw new DomainDogrulamaException("Gram negatif olamaz.");
        }

        if (hasGram is < 0)
        {
            throw new DomainDogrulamaException("Has gram negatif olamaz.");
        }

        if (hasGram.HasValue && !gram.HasValue)
        {
            throw new DomainDogrulamaException("Has gram girildiğinde gram zorunludur.");
        }

        if (gram.HasValue && hasGram.HasValue && hasGram.Value > gram.Value)
        {
            throw new DomainDogrulamaException("Has gram, gram değerinden büyük olamaz.");
        }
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
