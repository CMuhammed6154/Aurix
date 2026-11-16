using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Banka hesabı kartı ve bakiye kuralları.</summary>
public static class BankaKurallari
{
    public const int BankaAdiMax = 150;
    public const int HesapAdiMax = 150;
    public const int BankaSubeAdiMax = 100;
    public const int BankaSubeKoduMax = 20;
    public const int HesapNoMax = 40;
    public const int AciklamaMax = 2000;
    public const int IbanUzunluk = 26;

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

    public static void BankaAdiHesapAdiDogrula(string? bankaAdi, string? hesapAdi)
    {
        if (string.IsNullOrWhiteSpace(bankaAdi))
        {
            throw new DomainDogrulamaException("Banka adı zorunludur.");
        }

        if (bankaAdi.Trim().Length > BankaAdiMax)
        {
            throw new DomainDogrulamaException($"Banka adı en fazla {BankaAdiMax} karakter olabilir.");
        }

        if (string.IsNullOrWhiteSpace(hesapAdi))
        {
            throw new DomainDogrulamaException("Hesap adı zorunludur.");
        }

        if (hesapAdi.Trim().Length > HesapAdiMax)
        {
            throw new DomainDogrulamaException($"Hesap adı en fazla {HesapAdiMax} karakter olabilir.");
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
            throw new DomainKuralIhlaliException("Banka hesabı bakiyesi negatif olamaz.");
        }
    }

    /// <summary>
    /// IBAN formatını (TR + 26 karakter, harf/rakam) ve ISO 7064 MOD 97-10 kontrol toplamını
    /// doğrular. Boşlukları temizler, büyük harfe çevirir. Geçerliyse normalize edilmiş IBAN'ı döner.
    /// </summary>
    public static string IbanDogrula(string? iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            throw new DomainDogrulamaException("IBAN zorunludur.");
        }

        var temiz = iban.Replace(" ", string.Empty, StringComparison.Ordinal).Trim().ToUpperInvariant();

        if (temiz.Length != IbanUzunluk)
        {
            throw new DomainDogrulamaException($"IBAN {IbanUzunluk} karakter olmalıdır (TR + 24 hane).");
        }

        if (!temiz.StartsWith("TR", StringComparison.Ordinal))
        {
            throw new DomainDogrulamaException("IBAN 'TR' ile başlamalıdır.");
        }

        foreach (var c in temiz)
        {
            if (!char.IsAsciiLetterOrDigit(c))
            {
                throw new DomainDogrulamaException("IBAN yalnızca harf ve rakam içerebilir.");
            }
        }

        if (!IbanKontrolToplamiGecerliMi(temiz))
        {
            throw new DomainDogrulamaException("IBAN kontrol toplamı geçersiz.");
        }

        return temiz;
    }

    public static bool IbanGecerliMi(string? iban)
    {
        try
        {
            IbanDogrula(iban);
            return true;
        }
        catch (DomainDogrulamaException)
        {
            return false;
        }
    }

    /// <summary>ISO 7064 MOD 97-10: ilk 4 karakter sona taşınır, harfler iki haneli sayıya (A=10..Z=35) çevrilir, 97'ye bölüm kalanı 1 olmalıdır.</summary>
    private static bool IbanKontrolToplamiGecerliMi(string iban)
    {
        var yeniden = string.Concat(iban.AsSpan(4), iban.AsSpan(0, 4));
        var kalan = 0;
        foreach (var c in yeniden)
        {
            if (c is >= '0' and <= '9')
            {
                kalan = (kalan * 10 + (c - '0')) % 97;
            }
            else
            {
                var deger = c - 'A' + 10;
                kalan = (kalan * 100 + deger) % 97;
            }
        }

        return kalan == 1;
    }
}

/// <summary>Banka hesabı hareketi kuralları.</summary>
public static class BankaHareketKurallari
{
    public const int AciklamaMax = 2000;

    public static void BaglamDogrula(int firmaId, int subeId, int bankaHesapId, int kullaniciId)
    {
        BankaKurallari.BaglamDogrula(firmaId, subeId);
        if (bankaHesapId <= 0)
        {
            throw new DomainDogrulamaException("Banka hesabı kimliği geçersiz.");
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
            throw new DomainKuralIhlaliException("Yetersiz banka hesabı bakiyesi.");
        }
    }

    public static void TransferHesaplarınıDogrula(int kaynakHesapId, int hedefHesapId)
    {
        if (kaynakHesapId <= 0 || hedefHesapId <= 0)
        {
            throw new DomainDogrulamaException("Kaynak ve hedef banka hesabı zorunludur.");
        }

        if (kaynakHesapId == hedefHesapId)
        {
            throw new DomainKuralIhlaliException("Kaynak ve hedef banka hesabı aynı olamaz.");
        }
    }

    public static void ParaBirimiEslesmeli(string hesapParaBirimi, string hareketParaBirimi)
    {
        var h = KasaParaBirimleri.Dogrula(hesapParaBirimi);
        var hr = KasaParaBirimleri.Dogrula(hareketParaBirimi);
        if (!string.Equals(h, hr, StringComparison.Ordinal))
        {
            throw new DomainKuralIhlaliException("Hareket para birimi banka hesabı para birimi ile aynı olmalıdır.");
        }
    }

    public static decimal YeniBakiyeHesapla(string hareketTipi, decimal mevcutBakiye, decimal tutar)
    {
        TutarDogrula(tutar);
        var artir = BankaHareketTipleri.BakiyeArtirirMi(hareketTipi);
        if (!artir)
        {
            CikisIcinYeterliBakiye(mevcutBakiye, tutar);
        }

        var yeni = mevcutBakiye + (artir ? tutar : -tutar);
        BankaKurallari.BakiyeDogrula(yeni);
        return yeni;
    }
}
