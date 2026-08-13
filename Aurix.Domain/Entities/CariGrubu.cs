using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — cari grubu tanımı (seçmeli alan).</summary>
public class CariGrubu : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static CariGrubu Olustur(int firmaId, string ad, string? kod = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Cari grubu adı zorunludur.");
        }

        return new CariGrubu
        {
            FirmaId = firmaId,
            Ad = ad.Trim(),
            Kod = (kod ?? string.Empty).Trim(),
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(string ad, string? kod = null)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Cari grubu adı zorunludur.");
        }

        Ad = ad.Trim();
        Kod = (kod ?? string.Empty).Trim();
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
