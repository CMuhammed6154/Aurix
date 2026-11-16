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
    public decimal IscilikTutari { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }

    /// <summary>
    /// Satılan malın maliyeti (COGS, TRY, C-18) — stok çıkışı anındaki ağırlıklı ortalama ile
    /// hesaplanır, tamamlama sırasında <see cref="MaliyetSonucunuAta"/> ile dondurulur.
    /// Tamamlanmadan veya bu özellikten önce oluşmuş kalemlerde null kalır.
    /// </summary>
    public decimal? Maliyet { get; set; }
    /// <summary>Brüt kâr = (Miktar×BirimFiyat − İndirim + İşçilik) − Maliyet. Dondurulmuş.</summary>
    public decimal? BrutKar { get; set; }

    public static SatisKalem Olustur(
        int urunId,
        decimal miktar,
        decimal birimFiyat,
        int siraNo,
        decimal indirimTutari = 0,
        decimal? gram = null,
        decimal? hasGram = null,
        decimal? kdvOrani = null,
        decimal iscilikTutari = 0)
    {
        SatisKurallari.KalemDogrula(urunId, miktar, gram, hasGram, birimFiyat, indirimTutari);
        if (siraNo <= 0)
        {
            siraNo = 1;
        }

        var satir = SatisKurallari.SatirToplamiHesapla(miktar, birimFiyat, indirimTutari, kdvOrani, iscilikTutari);
        return new SatisKalem
        {
            UrunId = urunId,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            BirimFiyat = SatisKurallari.Yuvarla(birimFiyat),
            IndirimTutari = SatisKurallari.Yuvarla(indirimTutari),
            KdvOrani = kdvOrani,
            IscilikTutari = SatisKurallari.Yuvarla(iscilikTutari),
            SatirToplami = satir,
            SiraNo = siraNo
        };
    }

    /// <summary>
    /// Stok çıkışı uygulandıktan sonra satılan malın maliyetini ve brüt kârı dondurur.
    /// Maliyet bilinmiyorsa (çıkış anında ortalama maliyet bilgisi yoksa) her ikisi de null kalır.
    /// </summary>
    public void MaliyetSonucunuAta(decimal? maliyet)
    {
        Maliyet = maliyet;
        if (maliyet is not decimal m)
        {
            BrutKar = null;
            return;
        }

        var satisTutariKdvHaric = SatisKurallari.Yuvarla(
            (Miktar * BirimFiyat) + (Miktar * IscilikTutari) - IndirimTutari);
        BrutKar = StokMaliyetKurallari.BrutKarHesapla(satisTutariKdvHaric, m);
    }
}
