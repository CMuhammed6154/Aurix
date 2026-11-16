using Aurix.Domain.Common;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — şube bazlı stok bakiyesi.
/// Ürün firma kartıdır; stok Firma + Şube + Ürün kapsamındadır.
/// Ürün adı / maden / ayar burada kopyalanmaz — UrunId referansı kullanılır.
/// </summary>
public class Stok : SubeErpVarlikTemeli
{
    public int UrunId { get; set; }
    /// <summary>Adetsel miktar (şube bakiyesi).</summary>
    public decimal Miktar { get; set; }
    /// <summary>Şubedeki ağırlık bakiyesi (kuyumculuk).</summary>
    public decimal? Gram { get; set; }
    /// <summary>Şubedeki has gram bakiyesi.</summary>
    public decimal? HasGram { get; set; }

    /// <summary>
    /// Ağırlıklı ortalama birim maliyet (TRY/adet). Yalnızca giriş hareketlerinde (maliyet bilgisi
    /// verildiğinde) güncellenir; çıkış hareketleri bu değeri değiştirmez (C-18).
    /// </summary>
    public decimal BirimMaliyet { get; set; }

    /// <summary>
    /// Yeni şube stok satırı. Aynı Firma+Şube+Ürün tekillliği DB unique index ile korunur.
    /// </summary>
    public static Stok Olustur(
        int firmaId,
        int subeId,
        int urunId,
        int olusturanKullaniciId,
        decimal miktar = 0,
        decimal? gram = null,
        decimal? hasGram = null,
        bool urunAktifMi = true)
    {
        StokKurallari.BaglamDogrula(firmaId, subeId, urunId);
        StokKurallari.YeniIslemIcinUrunAktifOlmali(urunAktifMi);
        StokKurallari.BakiyeleriDogrula(miktar, gram, hasGram);

        var kayit = new Stok
        {
            UrunId = urunId,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            AktifMi = true
        };

        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    /// <summary>Bakiye güncelleme — stok hareketi uygulandıktan sonra.</summary>
    public void BakiyeleriGuncelle(
        decimal miktar,
        decimal? gram,
        decimal? hasGram,
        int guncelleyenKullaniciId)
    {
        StokKurallari.BakiyeleriDogrula(miktar, gram, hasGram);
        Miktar = miktar;
        Gram = gram;
        HasGram = hasGram;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    /// <summary>Hareket tipine göre bakiyeyi günceller (giriş artırır, çıkış azaltır).</summary>
    public void HareketUygula(
        string hareketTipi,
        decimal hareketMiktar,
        decimal? hareketGram,
        decimal? hareketHasGram,
        int guncelleyenKullaniciId)
    {
        var (miktar, gram, hasGram) = StokHareketKurallari.YeniBakiyeHesapla(
            hareketTipi,
            Miktar,
            Gram,
            HasGram,
            hareketMiktar,
            hareketGram,
            hareketHasGram);
        BakiyeleriGuncelle(miktar, gram, hasGram, guncelleyenKullaniciId);
    }

    /// <summary>
    /// Bakiyeyi günceller VE maliyeti (C-18) ağırlıklı ortalama ile işler.
    /// Giriş hareketinde <paramref name="girisBirimMaliyeti"/> verilmişse ortalama güncellenir ve
    /// bu değer hareketin kendi maliyeti olarak döner; verilmemişse ortalama değişmez (null döner).
    /// Çıkış hareketinde ortalama hiçbir zaman değişmez; hareketin maliyeti işlem anındaki
    /// (önceki) ortalamadır — standart hareketli ağırlıklı ortalama (moving average) yöntemi.
    /// </summary>
    public decimal? MaliyetliHareketUygula(
        string hareketTipi,
        decimal hareketMiktar,
        decimal? hareketGram,
        decimal? hareketHasGram,
        decimal? girisBirimMaliyeti,
        int guncelleyenKullaniciId)
    {
        var eskiMiktar = Miktar;
        var eskiBirimMaliyet = BirimMaliyet;
        var (miktar, gram, hasGram) = StokHareketKurallari.YeniBakiyeHesapla(
            hareketTipi, Miktar, Gram, HasGram, hareketMiktar, hareketGram, hareketHasGram);

        decimal? uygulananBirimMaliyet;
        if (StokHareketTipleri.BakiyeArtirirMi(hareketTipi) && girisBirimMaliyeti is >= 0)
        {
            BirimMaliyet = StokMaliyetKurallari.AgirlikliOrtalamaHesapla(
                eskiMiktar, eskiBirimMaliyet, hareketMiktar, girisBirimMaliyeti.Value);
            uygulananBirimMaliyet = girisBirimMaliyeti.Value;
        }
        else if (!StokHareketTipleri.BakiyeArtirirMi(hareketTipi))
        {
            uygulananBirimMaliyet = eskiBirimMaliyet;
        }
        else
        {
            uygulananBirimMaliyet = null;
        }

        BakiyeleriGuncelle(miktar, gram, hasGram, guncelleyenKullaniciId);
        return uygulananBirimMaliyet;
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
