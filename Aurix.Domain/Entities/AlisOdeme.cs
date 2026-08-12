using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — alış ödeme satırı.</summary>
public class AlisOdeme
{
    public int Id { get; set; }
    public int AlisId { get; set; }
    public string OdemeTipi { get; set; } = AlisOdemeTipleri.Nakit;
    public int KasaId { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;

    public static AlisOdeme Olustur(
        int kasaId,
        decimal tutar,
        string paraBirimi,
        string? odemeTipi = null,
        string? aciklama = null)
    {
        var tip = AlisOdemeTipleri.Dogrula(odemeTipi ?? AlisOdemeTipleri.Nakit);
        AlisKurallari.OdemeDogrula(kasaId, tutar, tip);
        var pb = AlisParaBirimleri.Dogrula(paraBirimi);

        return new AlisOdeme
        {
            OdemeTipi = tip,
            KasaId = kasaId,
            Tutar = AlisKurallari.Yuvarla(tutar),
            ParaBirimi = pb,
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }
}
