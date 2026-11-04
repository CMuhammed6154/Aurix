using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Şube bazlı stok bakiyesi iş kuralları (Firma + Şube + Ürün).</summary>
public static class StokKurallari
{
    public static void BaglamDogrula(int firmaId, int subeId, int urunId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (subeId <= 0)
        {
            throw new DomainDogrulamaException("Şube zorunludur.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün zorunludur.");
        }
    }

    public static void BakiyeleriDogrula(decimal miktar, decimal? gram, decimal? hasGram)
    {
        if (miktar < 0)
        {
            throw new DomainDogrulamaException("Stok miktarı negatif olamaz.");
        }

        if (gram is < 0)
        {
            throw new DomainDogrulamaException("Stok gram değeri negatif olamaz.");
        }

        if (hasGram is < 0)
        {
            throw new DomainDogrulamaException("Stok has gram değeri negatif olamaz.");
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

    /// <summary>Aktif olmayan ürün için yeni stok satırı açılamaz (geçmiş satırlar korunur).</summary>
    public static void YeniIslemIcinUrunAktifOlmali(bool urunAktifMi)
    {
        if (!urunAktifMi)
        {
            throw new DomainKuralIhlaliException(
                "Pasif ürün için yeni stok kaydı oluşturulamaz.");
        }
    }
}
