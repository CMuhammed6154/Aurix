using Aurix.Domain.Common;
using Aurix.Domain.Rules;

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

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
