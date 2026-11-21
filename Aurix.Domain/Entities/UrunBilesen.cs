using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — ürünün taş dışı bileşeni (altın dışı metal / diğer malzeme — C9). Değerli taşlar
/// zaten <see cref="UrunTas"/> ile yönetildiğinden bu tablo taş TÜRLERİNİ tekrar etmez; sadece
/// <see cref="UrunBilesenTurleri"/> kapsamındaki iki türü karşılar. Ağırlık/maliyet toplamları
/// ürün kartındaki DigerBilesenGram/DigerMaliyet alanlarının itemleştirilmiş kaynağıdır —
/// kaydedildiğinde servis katmanı bu toplamları senkronlar (aynı veri iki ayrı yerde elle tutulmaz).
/// </summary>
public class UrunBilesen
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int UrunId { get; set; }
    public string BilesenTuru { get; set; } = UrunBilesenTurleri.DigerMalzeme;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Ağırlık (gram) — belirtilmişse DigerBilesenGram toplamına dahil edilir.</summary>
    public decimal? Agirlik { get; set; }
    public int Adet { get; set; } = 1;
    public int? BirimId { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    /// <summary>BirimMaliyet × (Agirlik varsa Agirlik, yoksa Adet) — satırda saklanmaz.</summary>
    public decimal? ToplamMaliyet =>
        BirimMaliyet is { } bm ? KuyumculukHesapKurallari.ParaYuvarla(bm * (Agirlik ?? Adet)) : null;

    public static UrunBilesen Olustur(
        int firmaId,
        int urunId,
        string bilesenTuru,
        string? aciklama = null,
        decimal? agirlik = null,
        int adet = 1,
        int? birimId = null,
        decimal? birimMaliyet = null)
    {
        Dogrula(firmaId, urunId, adet, agirlik, birimMaliyet);
        var tur = UrunBilesenTurleri.Dogrula(bilesenTuru);

        return new UrunBilesen
        {
            FirmaId = firmaId,
            UrunId = urunId,
            BilesenTuru = tur,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            Agirlik = agirlik,
            Adet = adet,
            BirimId = birimId is > 0 ? birimId : null,
            BirimMaliyet = birimMaliyet,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(
        string bilesenTuru,
        string? aciklama,
        decimal? agirlik,
        int adet,
        int? birimId,
        decimal? birimMaliyet)
    {
        Dogrula(FirmaId, UrunId, adet, agirlik, birimMaliyet);
        var tur = UrunBilesenTurleri.Dogrula(bilesenTuru);

        BilesenTuru = tur;
        Aciklama = (aciklama ?? string.Empty).Trim();
        Agirlik = agirlik;
        Adet = adet;
        BirimId = birimId is > 0 ? birimId : null;
        BirimMaliyet = birimMaliyet;
    }

    public void PasifeAl() => AktifMi = false;
    public void AktifeAl() => AktifMi = true;

    private static void Dogrula(int firmaId, int urunId, int adet, decimal? agirlik, decimal? birimMaliyet)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün kimliği geçersiz.");
        }

        if (adet <= 0)
        {
            throw new DomainDogrulamaException("Adet sıfırdan büyük olmalıdır.");
        }

        if (agirlik is < 0)
        {
            throw new DomainDogrulamaException("Ağırlık negatif olamaz.");
        }

        if (birimMaliyet is < 0)
        {
            throw new DomainDogrulamaException("Birim maliyet negatif olamaz.");
        }
    }
}
