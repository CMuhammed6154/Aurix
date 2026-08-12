using Aurix.Domain.Rules;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — alış kalemi.</summary>
public class AlisKalem
{
    public int Id { get; set; }
    public int AlisId { get; set; }
    public int UrunId { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal? KdvOrani { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }

    public static AlisKalem Olustur(
        int urunId,
        decimal miktar,
        decimal birimFiyat,
        int siraNo,
        decimal indirimTutari = 0,
        decimal? gram = null,
        decimal? hasGram = null,
        decimal? kdvOrani = null)
    {
        AlisKurallari.KalemDogrula(urunId, miktar, gram, hasGram, birimFiyat, indirimTutari);
        if (siraNo <= 0)
        {
            siraNo = 1;
        }

        var satir = AlisKurallari.SatirToplamiHesapla(miktar, birimFiyat, indirimTutari, kdvOrani);
        return new AlisKalem
        {
            UrunId = urunId,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            BirimFiyat = AlisKurallari.Yuvarla(birimFiyat),
            IndirimTutari = AlisKurallari.Yuvarla(indirimTutari),
            KdvOrani = kdvOrani,
            SatirToplami = satir,
            SiraNo = siraNo
        };
    }
}
