using Aurix.Domain.Rules;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — satış kalemi.</summary>
public class SatisKalem
{
    public int Id { get; set; }
    public int SatisId { get; set; }
    public int UrunId { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal? KdvOrani { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }

    public static SatisKalem Olustur(
        int urunId,
        decimal miktar,
        decimal birimFiyat,
        int siraNo,
        decimal indirimTutari = 0,
        decimal? gram = null,
        decimal? hasGram = null,
        decimal? kdvOrani = null)
    {
        SatisKurallari.KalemDogrula(urunId, miktar, gram, hasGram, birimFiyat, indirimTutari);
        if (siraNo <= 0)
        {
            siraNo = 1;
        }

        var satir = SatisKurallari.SatirToplamiHesapla(miktar, birimFiyat, indirimTutari, kdvOrani);
        return new SatisKalem
        {
            UrunId = urunId,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            BirimFiyat = SatisKurallari.Yuvarla(birimFiyat),
            IndirimTutari = SatisKurallari.Yuvarla(indirimTutari),
            KdvOrani = kdvOrani,
            SatirToplami = satir,
            SiraNo = siraNo
        };
    }
}
