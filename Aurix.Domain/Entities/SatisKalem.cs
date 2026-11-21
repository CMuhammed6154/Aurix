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
    /// <summary>Taş maliyeti (birim, C6) — satış para biriminde.</summary>
    public decimal TasMaliyeti { get; set; }
    /// <summary>Diğer ek maliyet (birim, C6) — satış para biriminde.</summary>
    public decimal DigerMaliyet { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }

    // ---- C6: belgeye özel hesaplama anlık görüntüsü — sonradan ayar/kur/milyem değişse de
    // bu kalemin kaydedildiği andaki değerleri korur. ----
    public int? AyarId { get; set; }
    public decimal? Milyem { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal? TasGram { get; set; }
    public decimal? FireMiktari { get; set; }
    /// <summary>Has altın kuru (TRY/gram) — kalem kaydedildiği andaki.</summary>
    public decimal? AltinKuru { get; set; }
    /// <summary>Belge para birimi TRY değilse kaydedildiği andaki döviz kuru.</summary>
    public decimal? DovizKuru { get; set; }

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
        decimal iscilikTutari = 0,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0,
        int? ayarId = null,
        decimal? milyem = null,
        decimal? brutGram = null,
        decimal? tasGram = null,
        decimal? fireMiktari = null,
        decimal? altinKuru = null,
        decimal? dovizKuru = null)
    {
        SatisKurallari.KalemDogrula(urunId, miktar, gram, hasGram, birimFiyat, indirimTutari);
        SatisKurallari.MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);
        if (siraNo <= 0)
        {
            siraNo = 1;
        }

        var satir = SatisKurallari.SatirToplamiHesapla(
            miktar, birimFiyat, indirimTutari, kdvOrani, iscilikTutari, tasMaliyeti, digerMaliyet);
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
            TasMaliyeti = SatisKurallari.Yuvarla(tasMaliyeti),
            DigerMaliyet = SatisKurallari.Yuvarla(digerMaliyet),
            SatirToplami = satir,
            SiraNo = siraNo,
            AyarId = ayarId,
            Milyem = milyem,
            BrutGram = brutGram,
            TasGram = tasGram,
            FireMiktari = fireMiktari,
            AltinKuru = altinKuru,
            DovizKuru = dovizKuru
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
            (Miktar * BirimFiyat) + (Miktar * IscilikTutari) + (Miktar * TasMaliyeti) + (Miktar * DigerMaliyet)
            - IndirimTutari);
        BrutKar = StokMaliyetKurallari.BrutKarHesapla(satisTutariKdvHaric, m);
    }
}
