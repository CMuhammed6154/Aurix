using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — maden tanımı (Altın, Gümüş, …).</summary>
public class Maden : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static Maden Olustur(int firmaId, string kod, string ad)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Maden kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Maden adı zorunludur.");
        }

        return new Maden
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
            throw new DomainDogrulamaException("Maden kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Maden adı zorunludur.");
        }

        Kod = kod.Trim();
        Ad = ad.Trim();
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
