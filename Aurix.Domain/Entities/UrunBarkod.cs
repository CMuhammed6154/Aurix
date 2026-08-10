using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — ürün barkodu (Urun 1—N). Firma kapsamında benzersizdir.</summary>
public class UrunBarkod : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int UrunId { get; set; }
    public string Barkod { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="UrunBarkodTipleri"/>.</summary>
    public string BarkodTipi { get; set; } = UrunBarkodTipleri.Ana;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static UrunBarkod Olustur(
        int firmaId,
        int urunId,
        string barkod,
        string? barkodTipi = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün kimliği geçersiz.");
        }

        UrunKurallari.BarkodDogrula(barkod);

        return new UrunBarkod
        {
            FirmaId = firmaId,
            UrunId = urunId,
            Barkod = barkod.Trim(),
            BarkodTipi = UrunBarkodTipleri.Dogrula(barkodTipi),
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(string barkod, string? barkodTipi = null)
    {
        UrunKurallari.BarkodDogrula(barkod);
        Barkod = barkod.Trim();
        BarkodTipi = UrunBarkodTipleri.Dogrula(barkodTipi);
    }

    public void PasifeAl()
    {
        AktifMi = false;
    }

    public void AktifeAl()
    {
        AktifMi = true;
    }
}
