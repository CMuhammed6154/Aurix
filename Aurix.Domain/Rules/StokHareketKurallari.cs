using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Stok hareketi iş kuralları (geçmiş kayıt; UPDATE/DELETE yok).</summary>
public static class StokHareketKurallari
{
    public const int AciklamaMaxUzunluk = 2000;

    public static void BaglamDogrula(int firmaId, int subeId, int urunId, int kullaniciId)
    {
        StokKurallari.BaglamDogrula(firmaId, subeId, urunId);
        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }
    }

    public static void HareketMiktarlariniDogrula(decimal miktar, decimal? gram, decimal? hasGram)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Hareket miktarı sıfırdan büyük olmalıdır.");
        }

        if (gram is < 0)
        {
            throw new DomainDogrulamaException("Hareket gram değeri negatif olamaz.");
        }

        if (hasGram is < 0)
        {
            throw new DomainDogrulamaException("Hareket has gram değeri negatif olamaz.");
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

    /// <summary>
    /// Belge kaleminde gram yoksa, ürün kartındaki birim gram × miktar ile tamamlanır.
    /// Adet-only (kartta gram yok) ürünlerde null kalır — mevcut model korunur.
    /// </summary>
    public static (decimal? Gram, decimal? HasGram) HareketAgirliklariniCoz(
        decimal miktar,
        decimal? kalemGram,
        decimal? kalemHasGram,
        decimal? urunKartGram,
        decimal? urunKartHasGram)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Hareket miktarı sıfırdan büyük olmalıdır.");
        }

        var gram = kalemGram;
        var has = kalemHasGram;

        if (!gram.HasValue && urunKartGram is > 0)
        {
            gram = decimal.Round(urunKartGram.Value * miktar, 4, MidpointRounding.AwayFromZero);
        }

        if (!has.HasValue && urunKartHasGram is > 0 && gram.HasValue)
        {
            has = decimal.Round(urunKartHasGram.Value * miktar, 4, MidpointRounding.AwayFromZero);
        }

        HareketMiktarlariniDogrula(miktar, gram, has);
        return (gram, has);
    }

    public static void AciklamaDogrula(string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(aciklama) &&
            aciklama.Trim().Length > AciklamaMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Açıklama en fazla {AciklamaMaxUzunluk} karakter olabilir.");
        }
    }

    public static void YeniHareketIcinUrunAktifOlmali(bool urunAktifMi) =>
        StokKurallari.YeniIslemIcinUrunAktifOlmali(urunAktifMi);

    public static void CikisIcinYeterliBakiye(
        decimal mevcutMiktar,
        decimal? mevcutGram,
        decimal? mevcutHasGram,
        decimal hareketMiktar,
        decimal? hareketGram,
        decimal? hareketHasGram)
    {
        if (mevcutMiktar < hareketMiktar)
        {
            throw new DomainKuralIhlaliException("Yetersiz stok miktarı.");
        }

        var gram = hareketGram ?? 0;
        if (gram > 0 && (mevcutGram ?? 0) < gram)
        {
            throw new DomainKuralIhlaliException("Yetersiz stok gram bakiyesi.");
        }

        var has = hareketHasGram ?? 0;
        if (has > 0 && (mevcutHasGram ?? 0) < has)
        {
            throw new DomainKuralIhlaliException("Yetersiz stok has gram bakiyesi.");
        }
    }

    public static void TransferSubeleriDogrula(int kaynakSubeId, int hedefSubeId)
    {
        if (kaynakSubeId <= 0 || hedefSubeId <= 0)
        {
            throw new DomainDogrulamaException("Kaynak ve hedef şube zorunludur.");
        }

        if (kaynakSubeId == hedefSubeId)
        {
            throw new DomainKuralIhlaliException("Kaynak ve hedef şube aynı olamaz.");
        }
    }

    public static (decimal Miktar, decimal? Gram, decimal? HasGram) YeniBakiyeHesapla(
        string hareketTipi,
        decimal mevcutMiktar,
        decimal? mevcutGram,
        decimal? mevcutHasGram,
        decimal hareketMiktar,
        decimal? hareketGram,
        decimal? hareketHasGram)
    {
        HareketMiktarlariniDogrula(hareketMiktar, hareketGram, hareketHasGram);
        var artir = StokHareketTipleri.BakiyeArtirirMi(hareketTipi);

        if (!artir)
        {
            CikisIcinYeterliBakiye(
                mevcutMiktar, mevcutGram, mevcutHasGram,
                hareketMiktar, hareketGram, hareketHasGram);
        }

        var isaret = artir ? 1m : -1m;
        var yeniMiktar = mevcutMiktar + (isaret * hareketMiktar);
        var yeniGram = NullableToplam(mevcutGram, hareketGram, isaret);
        var yeniHas = NullableToplam(mevcutHasGram, hareketHasGram, isaret);

        StokKurallari.BakiyeleriDogrula(yeniMiktar, yeniGram, yeniHas);
        return (yeniMiktar, yeniGram, yeniHas);
    }

    private static decimal? NullableToplam(decimal? mevcut, decimal? hareket, decimal isaret)
    {
        var delta = hareket ?? 0m;
        if (delta == 0m && !mevcut.HasValue)
        {
            return mevcut;
        }

        var sonuc = (mevcut ?? 0m) + (isaret * delta);
        return sonuc;
    }
}
