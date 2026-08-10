using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — taş türü tanımı (Pırlanta, Yakut, …). Ürün satırı: <see cref="UrunTas"/>.</summary>
public class Tas : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static Tas Olustur(int firmaId, string kod, string ad)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Taş kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Taş adı zorunludur.");
        }

        return new Tas
        {
            FirmaId = firmaId,
            Kod = kod.Trim(),
            Ad = ad.Trim(),
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(string kod, string ad)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Taş kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Taş adı zorunludur.");
        }

        Kod = kod.Trim();
        Ad = ad.Trim();
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
