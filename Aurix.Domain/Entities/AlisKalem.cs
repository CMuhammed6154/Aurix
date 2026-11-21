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
    public decimal IscilikTutari { get; set; }
    /// <summary>Taş maliyeti (birim, C-18) — alış para biriminde.</summary>
    public decimal TasMaliyeti { get; set; }
    /// <summary>Diğer ek maliyet (birim, C-18) — alış para biriminde.</summary>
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

    public static AlisKalem Olustur(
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
        AlisKurallari.KalemDogrula(urunId, miktar, gram, hasGram, birimFiyat, indirimTutari);
        AlisKurallari.MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);
        if (siraNo <= 0)
        {
            siraNo = 1;
        }

        var satir = AlisKurallari.SatirToplamiHesapla(
            miktar, birimFiyat, indirimTutari, kdvOrani, iscilikTutari, tasMaliyeti, digerMaliyet);
        return new AlisKalem
        {
            UrunId = urunId,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            BirimFiyat = AlisKurallari.Yuvarla(birimFiyat),
            IndirimTutari = AlisKurallari.Yuvarla(indirimTutari),
            KdvOrani = kdvOrani,
            IscilikTutari = AlisKurallari.Yuvarla(iscilikTutari),
            TasMaliyeti = AlisKurallari.Yuvarla(tasMaliyeti),
            DigerMaliyet = AlisKurallari.Yuvarla(digerMaliyet),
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
}
