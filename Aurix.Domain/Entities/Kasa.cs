using Aurix.Domain.Common;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — şube bazlı kasa kartı.
/// Bakiye hareketlerle güncellenir; fiziksel DELETE yok (pasif).
/// </summary>
public class Kasa : SubeErpVarlikTemeli
{
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="KasaParaBirimleri"/>.</summary>
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Güncel kasa bakiyesi.</summary>
    public decimal Bakiye { get; set; }

    public static Kasa Olustur(
        int firmaId,
        int subeId,
        string kasaAdi,
        string kasaKodu,
        string paraBirimi,
        int olusturanKullaniciId,
        string? aciklama = null)
    {
        KasaKurallari.BaglamDogrula(firmaId, subeId);
        KasaKurallari.AdKodDogrula(kasaAdi, kasaKodu);
        KasaKurallari.AciklamaDogrula(aciklama);
        var pb = KasaParaBirimleri.Dogrula(paraBirimi);

        var kayit = new Kasa
        {
            KasaAdi = kasaAdi.Trim(),
            KasaKodu = kasaKodu.Trim().ToUpperInvariant(),
            ParaBirimi = pb,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            Bakiye = 0,
            AktifMi = true
        };
        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    public void Guncelle(
        string kasaAdi,
        string kasaKodu,
        string? aciklama,
        int guncelleyenKullaniciId)
    {
        KasaKurallari.AdKodDogrula(kasaAdi, kasaKodu);
        KasaKurallari.AciklamaDogrula(aciklama);
        KasaAdi = kasaAdi.Trim();
        KasaKodu = kasaKodu.Trim().ToUpperInvariant();
        Aciklama = (aciklama ?? string.Empty).Trim();
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void PasifYap(int guncelleyenKullaniciId)
    {
        AktifMi = false;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void AktifYap(int guncelleyenKullaniciId)
    {
        AktifMi = true;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void HareketUygula(string hareketTipi, decimal tutar, int guncelleyenKullaniciId)
    {
        Bakiye = KasaHareketKurallari.YeniBakiyeHesapla(hareketTipi, Bakiye, tutar);
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
