using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — satış ödeme satırı.</summary>
public class SatisOdeme
{
    public int Id { get; set; }
    public int SatisId { get; set; }
    public string OdemeTipi { get; set; } = SatisOdemeTipleri.Nakit;
    public int KasaId { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;

    public static SatisOdeme Olustur(
        int kasaId,
        decimal tutar,
        string paraBirimi,
        string? odemeTipi = null,
        string? aciklama = null)
    {
        var tip = SatisOdemeTipleri.Dogrula(odemeTipi ?? SatisOdemeTipleri.Nakit);
        SatisKurallari.OdemeDogrula(kasaId, tutar, tip);
        var pb = SatisParaBirimleri.Dogrula(paraBirimi);

        return new SatisOdeme
        {
            OdemeTipi = tip,
            KasaId = kasaId,
            Tutar = SatisKurallari.Yuvarla(tutar),
            ParaBirimi = pb,
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }
}
