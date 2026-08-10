using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — ürün taş satırı (Urun 1—N). Firma kapsamı ürün üzerinden gelir; SubeId yoktur.
/// Taş türü <see cref="Tas"/> sözlüğüne bağlanır; adet/karat/renk vb. satırda tutulur.
/// </summary>
public class UrunTas
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public int TasId { get; set; }
    public int Adet { get; set; } = 1;
    public decimal? Karat { get; set; }
    public string Renk { get; set; } = string.Empty;
    public string Berraklik { get; set; } = string.Empty;
    public string Kesim { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;

    public static UrunTas Olustur(
        int urunId,
        int tasId,
        string? urunTipi = null,
        int adet = 1,
        decimal? karat = null,
        string? renk = null,
        string? berraklik = null,
        string? kesim = null,
        string? aciklama = null)
    {
        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün kimliği geçersiz.");
        }

        if (tasId <= 0)
        {
            throw new DomainDogrulamaException("Taş kimliği geçersiz.");
        }

        if (!string.IsNullOrWhiteSpace(urunTipi))
        {
            UrunKurallari.TasEklenebilirOlmali(urunTipi);
        }

        UrunKurallari.TasSatiriDogrula(adet, karat, renk, berraklik, kesim, aciklama);

        return new UrunTas
        {
            UrunId = urunId,
            TasId = tasId,
            Adet = adet,
            Karat = karat,
            Renk = (renk ?? string.Empty).Trim(),
            Berraklik = (berraklik ?? string.Empty).Trim(),
            Kesim = (kesim ?? string.Empty).Trim(),
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }

    public void Guncelle(
        int tasId,
        int adet,
        decimal? karat = null,
        string? renk = null,
        string? berraklik = null,
        string? kesim = null,
        string? aciklama = null)
    {
        if (tasId <= 0)
        {
            throw new DomainDogrulamaException("Taş kimliği geçersiz.");
        }

        UrunKurallari.TasSatiriDogrula(adet, karat, renk, berraklik, kesim, aciklama);

        TasId = tasId;
        Adet = adet;
        Karat = karat;
        Renk = (renk ?? string.Empty).Trim();
        Berraklik = (berraklik ?? string.Empty).Trim();
        Kesim = (kesim ?? string.Empty).Trim();
        Aciklama = (aciklama ?? string.Empty).Trim();
    }
}
