using Aurix.Domain.Exceptions;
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
    /// <summary>Tahsilatın gerçekten yansıdığı kasanın para birimi — kasa ile aynı para biriminde tahsilatta Tutar/ParaBirimi ile eşittir.</summary>
    public string KasaParaBirimi { get; set; } = KasaParaBirimleri.Try;
    /// <summary>Kasaya yansıyan tutar (KasaParaBirimi cinsinden). Dönüşüm yoksa Tutar ile aynıdır.</summary>
    public decimal KasaTutari { get; set; }
    /// <summary>Dönüşümde kullanılan kur (yabancı para biriminin TRY karşılığı). Dönüşüm yoksa null.</summary>
    public decimal? KurDegeri { get; set; }
    public string Aciklama { get; set; } = string.Empty;

    public static SatisOdeme Olustur(
        int kasaId,
        decimal tutar,
        string paraBirimi,
        string kasaParaBirimi,
        decimal kasaTutari,
        decimal? kurDegeri,
        string? odemeTipi = null,
        string? aciklama = null)
    {
        var tip = SatisOdemeTipleri.Dogrula(odemeTipi ?? SatisOdemeTipleri.Nakit);
        SatisKurallari.OdemeDogrula(kasaId, tutar, tip);
        var pb = SatisParaBirimleri.Dogrula(paraBirimi);
        var kasaPb = KasaParaBirimleri.Dogrula(kasaParaBirimi);

        if (kasaTutari <= 0)
        {
            throw new DomainDogrulamaException("Kasaya yansıyan tutar sıfırdan büyük olmalıdır.");
        }

        if (kurDegeri is <= 0)
        {
            throw new DomainDogrulamaException("Kur değeri pozitif olmalıdır.");
        }

        return new SatisOdeme
        {
            OdemeTipi = tip,
            KasaId = kasaId,
            Tutar = SatisKurallari.Yuvarla(tutar),
            ParaBirimi = pb,
            KasaParaBirimi = kasaPb,
            KasaTutari = SatisKurallari.Yuvarla(kasaTutari),
            KurDegeri = kurDegeri,
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }
}
