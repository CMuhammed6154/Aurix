using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Kasa kartı ve bakiye kuralları.</summary>
public static class KasaKurallari
{
    public const int KasaAdiMax = 150;
    public const int KasaKoduMax = 30;
    public const int AciklamaMax = 2000;

    public static void BaglamDogrula(int firmaId, int subeId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (subeId <= 0)
        {
            throw new DomainDogrulamaException("Şube kimliği geçersiz.");
        }
    }

    public static void AdKodDogrula(string? kasaAdi, string? kasaKodu)
    {
        if (string.IsNullOrWhiteSpace(kasaAdi))
        {
            throw new DomainDogrulamaException("Kasa adı zorunludur.");
        }

        if (kasaAdi.Trim().Length > KasaAdiMax)
        {
            throw new DomainDogrulamaException($"Kasa adı en fazla {KasaAdiMax} karakter olabilir.");
        }

        if (string.IsNullOrWhiteSpace(kasaKodu))
        {
            throw new DomainDogrulamaException("Kasa kodu zorunludur.");
        }

        if (kasaKodu.Trim().Length > KasaKoduMax)
        {
            throw new DomainDogrulamaException($"Kasa kodu en fazla {KasaKoduMax} karakter olabilir.");
        }
    }

    public static void AciklamaDogrula(string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > AciklamaMax)
        {
            throw new DomainDogrulamaException($"Açıklama en fazla {AciklamaMax} karakter olabilir.");
        }
    }

    public static void BakiyeDogrula(decimal bakiye)
    {
        if (bakiye < 0)
        {
            throw new DomainKuralIhlaliException("Kasa bakiyesi negatif olamaz.");
        }
    }
}

/// <summary>Kasa hareketi kuralları.</summary>
public static class KasaHareketKurallari
{
    public const int AciklamaMax = 2000;

    public static void BaglamDogrula(int firmaId, int subeId, int kasaId, int kullaniciId)
    {
        KasaKurallari.BaglamDogrula(firmaId, subeId);
        if (kasaId <= 0)
        {
            throw new DomainDogrulamaException("Kasa kimliği geçersiz.");
        }

        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }
    }

    public static void TutarDogrula(decimal tutar)
    {
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Hareket tutarı sıfırdan büyük olmalıdır.");
        }
    }

    public static void AciklamaDogrula(string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > AciklamaMax)
        {
            throw new DomainDogrulamaException($"Açıklama en fazla {AciklamaMax} karakter olabilir.");
        }
    }

    public static void CikisIcinYeterliBakiye(decimal mevcutBakiye, decimal tutar)
    {
        if (mevcutBakiye < tutar)
        {
            throw new DomainKuralIhlaliException("Yetersiz kasa bakiyesi.");
        }
    }

    public static void TransferKasalarıDogrula(int kaynakKasaId, int hedefKasaId)
    {
        if (kaynakKasaId <= 0 || hedefKasaId <= 0)
        {
            throw new DomainDogrulamaException("Kaynak ve hedef kasa zorunludur.");
        }

        if (kaynakKasaId == hedefKasaId)
        {
            throw new DomainKuralIhlaliException("Kaynak ve hedef kasa aynı olamaz.");
        }
    }

    public static void ParaBirimiEslesmeli(string kasaParaBirimi, string hareketParaBirimi)
    {
        var k = KasaParaBirimleri.Dogrula(kasaParaBirimi);
        var h = KasaParaBirimleri.Dogrula(hareketParaBirimi);
        if (!string.Equals(k, h, StringComparison.Ordinal))
        {
            throw new DomainKuralIhlaliException("Hareket para birimi kasa para birimi ile aynı olmalıdır.");
        }
    }

    public static decimal YeniBakiyeHesapla(string hareketTipi, decimal mevcutBakiye, decimal tutar)
    {
        TutarDogrula(tutar);
        var artir = KasaHareketTipleri.BakiyeArtirirMi(hareketTipi);
        if (!artir)
        {
            CikisIcinYeterliBakiye(mevcutBakiye, tutar);
        }

        var yeni = mevcutBakiye + (artir ? tutar : -tutar);
        KasaKurallari.BakiyeDogrula(yeni);
        return yeni;
    }
}
