using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Ürün kartı (firma bazlı) iş kuralları.</summary>
public static class UrunKurallari
{
    public const string UrunNoOnEk = "UR";
    public const int UrunNoMaxUzunluk = 20;
    public const int UrunAdiMaxUzunluk = 250;
    public const int IscilikTuruMaxUzunluk = 50;
    public const int BarkodMaxUzunluk = 100;
    public const string BarkodTekrarMesaji = "Bu barkod başka bir üründe kullanılıyor.";
    public const int KodMaxUzunluk = 50;
    public const int TasRenkMaxUzunluk = 50;
    public const int TasBerraklikMaxUzunluk = 50;
    public const int TasKesimMaxUzunluk = 50;
    public const int TasAciklamaMaxUzunluk = 250;
    public const int SertifikaNoMaxUzunluk = 100;
    public const int SertifikaTuruMaxUzunluk = 100;
    public const int SertifikaKurumuMaxUzunluk = 150;
    public const int SertifikaAciklamaMaxUzunluk = 500;
    public const int SertifikaBelgeAdiMaxUzunluk = 255;

    public static void UrunNoDogrula(string? urunNo)
    {
        if (string.IsNullOrWhiteSpace(urunNo))
        {
            throw new DomainDogrulamaException("Ürün numarası zorunludur.");
        }

        var no = urunNo.Trim();
        if (no.Length > UrunNoMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Ürün numarası en fazla {UrunNoMaxUzunluk} karakter olabilir.");
        }
    }

    /// <summary>UR000001 biçiminde ürün numarası üretir. Sıra kaynağı repository/servistedir.</summary>
    public static string UrunNoBicimle(int sira)
    {
        if (sira <= 0)
        {
            throw new DomainDogrulamaException("Ürün numara sırası geçersiz.");
        }

        return $"{UrunNoOnEk}{sira:D6}";
    }

    public static void UrunAdiDogrula(string? urunAdi)
    {
        if (string.IsNullOrWhiteSpace(urunAdi))
        {
            throw new DomainDogrulamaException("Ürün adı zorunludur.");
        }

        if (urunAdi.Trim().Length > UrunAdiMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Ürün adı en fazla {UrunAdiMaxUzunluk} karakter olabilir.");
        }
    }

    public static void UrunTipiDogrula(string? urunTipi) =>
        _ = UrunTipi.Olustur(urunTipi);

    /// <summary>
    /// HasGram'ı sunucu tarafında üretir — istemciden gelen değer asla kullanılmaz.
    /// Gram veya milyem yoksa (metal bilgisi uygulanmıyor / ayar seçilmemiş) null döner.
    /// </summary>
    public static decimal? HasGramHesapla(decimal? gram, decimal? milyem)
    {
        if (!gram.HasValue || !milyem.HasValue)
        {
            return null;
        }

        return KurKurallari.HasHesapla(gram.Value, milyem.Value);
    }

    public static void GramHasIscilikDogrula(
        decimal? gram,
        decimal? hasGram,
        decimal? iscilikTutari,
        string? iscilikTuru)
    {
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

        if (iscilikTutari is < 0)
        {
            throw new DomainDogrulamaException("İşçilik tutarı negatif olamaz.");
        }

        if (!string.IsNullOrWhiteSpace(iscilikTuru) &&
            iscilikTuru.Trim().Length > IscilikTuruMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"İşçilik türü en fazla {IscilikTuruMaxUzunluk} karakter olabilir.");
        }
    }

    /// <summary>
    /// Seçilen ayarın madeni, ürün madeni ile aynı olmalıdır.
    /// <paramref name="ayarMadenId"/> ayar kaydının MadenId değeridir (repository/uygulama sağlar).
    /// </summary>
    public static void MadenAyarUyumuDogrula(int? urunMadenId, int? ayarId, int? ayarMadenId)
    {
        if (!ayarId.HasValue)
        {
            return;
        }

        if (!urunMadenId.HasValue || urunMadenId.Value <= 0)
        {
            throw new DomainDogrulamaException("Ayar seçildiğinde maden zorunludur.");
        }

        if (!ayarMadenId.HasValue || ayarMadenId.Value <= 0)
        {
            throw new DomainDogrulamaException("Ayar kaydının maden bilgisi geçersiz.");
        }

        if (ayarMadenId.Value != urunMadenId.Value)
        {
            throw new DomainDogrulamaException(
                "Seçilen ayar, ürün madeni ile uyumlu değil.");
        }
    }

    /// <summary>Tip için uygun olmayan metal / işçilik alanlarını temizler (null / boş).</summary>
    public static void TipIcinAlanlariNormalizeEt(
        UrunTipi tip,
        ref int? madenId,
        ref int? ayarId,
        ref decimal? gram,
        ref decimal? hasGram,
        ref string iscilikTuru,
        ref decimal? iscilikTutari)
    {
        if (!tip.MetalBilgisiUygunMu)
        {
            madenId = null;
            ayarId = null;
            gram = null;
            hasGram = null;
        }

        if (!tip.IscilikUygunMu)
        {
            iscilikTuru = string.Empty;
            iscilikTutari = null;
        }
    }

    public static void BarkodDogrula(string? barkod)
    {
        if (string.IsNullOrWhiteSpace(barkod))
        {
            throw new DomainDogrulamaException("Barkod zorunludur.");
        }

        if (barkod.Trim().Length > BarkodMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Barkod en fazla {BarkodMaxUzunluk} karakter olabilir.");
        }
    }

    public static void TasSatiriDogrula(
        int adet,
        decimal? karat,
        string? renk = null,
        string? berraklik = null,
        string? kesim = null,
        string? aciklama = null)
    {
        if (adet <= 0)
        {
            throw new DomainDogrulamaException("Taş adedi 1 veya daha büyük olmalıdır.");
        }

        if (karat is < 0)
        {
            throw new DomainDogrulamaException("Karat negatif olamaz.");
        }

        if (!string.IsNullOrWhiteSpace(renk) && renk.Trim().Length > TasRenkMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Taş rengi en fazla {TasRenkMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(berraklik) && berraklik.Trim().Length > TasBerraklikMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Taş berraklığı en fazla {TasBerraklikMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(kesim) && kesim.Trim().Length > TasKesimMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Taş kesimi en fazla {TasKesimMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > TasAciklamaMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Taş açıklaması en fazla {TasAciklamaMaxUzunluk} karakter olabilir.");
        }
    }

    public static void TasEklenebilirOlmali(string? urunTipi)
    {
        var tip = UrunTipi.Olustur(urunTipi);
        if (!tip.TasBilgisiUygunMu)
        {
            throw new DomainKuralIhlaliException(
                $"'{tip.Deger}' tipi ürünlere taş bilgisi eklenemez.");
        }
    }

    public static void SertifikaSatiriDogrula(
        string? sertifikaNo,
        string? sertifikaTuru = null,
        string? sertifikaKurumu = null,
        DateTime? sertifikaTarihi = null,
        string? aciklama = null,
        string? belgeAdi = null)
    {
        if (string.IsNullOrWhiteSpace(sertifikaNo))
        {
            throw new DomainDogrulamaException("Sertifika numarası zorunludur.");
        }

        if (sertifikaNo.Trim().Length > SertifikaNoMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Sertifika numarası en fazla {SertifikaNoMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(sertifikaTuru) &&
            sertifikaTuru.Trim().Length > SertifikaTuruMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Sertifika türü en fazla {SertifikaTuruMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(sertifikaKurumu) &&
            sertifikaKurumu.Trim().Length > SertifikaKurumuMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Sertifika kurumu en fazla {SertifikaKurumuMaxUzunluk} karakter olabilir.");
        }

        if (sertifikaTarihi.HasValue)
        {
            var t = sertifikaTarihi.Value;
            if (t == default || t.Year < 1900 || t.Year > 2100)
            {
                throw new DomainDogrulamaException("Sertifika tarihi geçersiz.");
            }
        }

        if (!string.IsNullOrWhiteSpace(aciklama) &&
            aciklama.Trim().Length > SertifikaAciklamaMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Sertifika açıklaması en fazla {SertifikaAciklamaMaxUzunluk} karakter olabilir.");
        }

        if (!string.IsNullOrWhiteSpace(belgeAdi) &&
            belgeAdi.Trim().Length > SertifikaBelgeAdiMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Belge adı en fazla {SertifikaBelgeAdiMaxUzunluk} karakter olabilir.");
        }
    }

    public static void FirmaUyumuDogrula(Urun urun, int calismaFirmaId)
    {
        ArgumentNullException.ThrowIfNull(urun);
        ErpKayitKurallari.FirmaUyumuDogrula(urun, calismaFirmaId);
    }

    public static void IslemIcinAktifOlmali(Urun urun) =>
        AktiflikKurallari.IslemIcinAktifOlmali(urun, "Ürün");

    /// <summary>
    /// Stok, stok hareketi veya ticari/tamir kullanımında olan ürün fiziksel silinemez.
    /// </summary>
    public static void SilinebilirOlmali(bool stokVeyaHareketVarMi)
    {
        if (stokVeyaHareketVarMi)
        {
            throw new DomainKuralIhlaliException(
                "Bu ürün stok veya ticari hareketlerde kullanıldığı için silinemez. Ürünü pasif hale getirebilirsiniz.");
        }
    }
}
