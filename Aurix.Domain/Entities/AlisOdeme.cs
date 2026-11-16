using Aurix.Domain.Exceptions;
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
    /// <summary>Ödemenin gerçekten yansıdığı kasanın para birimi.</summary>
    public string KasaParaBirimi { get; set; } = KasaParaBirimleri.Try;
    /// <summary>Kasadan çıkan tutar (KasaParaBirimi cinsinden). Dönüşüm yoksa Tutar ile aynıdır.</summary>
    public decimal KasaTutari { get; set; }
    /// <summary>Dönüşümde kullanılan kur (yabancı para biriminin TRY karşılığı). Dönüşüm yoksa null.</summary>
    public decimal? KurDegeri { get; set; }
    public string Aciklama { get; set; } = string.Empty;

    public static AlisOdeme Olustur(
        int kasaId,
        decimal tutar,
        string paraBirimi,
        string kasaParaBirimi,
        decimal kasaTutari,
        decimal? kurDegeri,
        string? odemeTipi = null,
        string? aciklama = null)
    {
        var tip = AlisOdemeTipleri.Dogrula(odemeTipi ?? AlisOdemeTipleri.Nakit);
        AlisKurallari.OdemeDogrula(kasaId, tutar, tip);
        var pb = AlisParaBirimleri.Dogrula(paraBirimi);
        var kasaPb = KasaParaBirimleri.Dogrula(kasaParaBirimi);

        if (kasaTutari <= 0)
        {
            throw new DomainDogrulamaException("Kasadan çıkan tutar sıfırdan büyük olmalıdır.");
        }

        if (kurDegeri is <= 0)
        {
            throw new DomainDogrulamaException("Kur değeri pozitif olmalıdır.");
        }

        return new AlisOdeme
        {
            OdemeTipi = tip,
            KasaId = kasaId,
            Tutar = AlisKurallari.Yuvarla(tutar),
            ParaBirimi = pb,
            KasaParaBirimi = kasaPb,
            KasaTutari = AlisKurallari.Yuvarla(kasaTutari),
            KurDegeri = kurDegeri,
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }
}
