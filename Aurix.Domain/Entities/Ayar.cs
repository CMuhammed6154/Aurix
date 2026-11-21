using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — ayar tanımı (madene bağlı; örn. 14, 925).</summary>
public class Ayar : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int MadenId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    /// <summary>0–1 arası saflik (örn. 14 ayar ≈ 0.5833). Has gram hesabı için.</summary>
    public decimal? Milyem { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Bu madende yeni kayıtlarda önerilen/varsayılan ayar — madende en fazla bir satırda true olabilir.</summary>
    public bool VarsayilanMi { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static Ayar Olustur(
        int firmaId,
        int madenId,
        string kod,
        string ad,
        decimal? milyem = null,
        string? aciklama = null,
        bool varsayilanMi = false)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (madenId <= 0)
        {
            throw new DomainDogrulamaException("Maden kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Ayar kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Ayar adı zorunludur.");
        }

        if (milyem is <= 0 or > 1)
        {
            throw new DomainDogrulamaException("Milyem 0 ile 1 arasında olmalıdır.");
        }

        return new Ayar
        {
            FirmaId = firmaId,
            MadenId = madenId,
            Kod = kod.Trim(),
            Ad = ad.Trim(),
            Milyem = milyem,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            VarsayilanMi = varsayilanMi,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(
        int madenId, string kod, string ad, decimal? milyem = null,
        string? aciklama = null, bool varsayilanMi = false)
    {
        if (madenId <= 0)
        {
            throw new DomainDogrulamaException("Maden kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new DomainDogrulamaException("Ayar kodu zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Ayar adı zorunludur.");
        }

        if (milyem is <= 0 or > 1)
        {
            throw new DomainDogrulamaException("Milyem 0 ile 1 arasında olmalıdır.");
        }

        MadenId = madenId;
        Kod = kod.Trim();
        Ad = ad.Trim();
        Milyem = milyem;
        Aciklama = (aciklama ?? string.Empty).Trim();
        VarsayilanMi = varsayilanMi;
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
