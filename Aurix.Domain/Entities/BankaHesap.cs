using Aurix.Domain.Common;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — şube bazlı banka hesabı kartı.
/// Bakiye hareketlerle güncellenir; fiziksel DELETE yok (pasif).
/// </summary>
public class BankaHesap : SubeErpVarlikTemeli
{
    public string BankaAdi { get; set; } = string.Empty;
    /// <summary>Banka şubesi adı (opsiyonel) — firma şubesiyle karıştırılmamalı.</summary>
    public string BankaSubeAdi { get; set; } = string.Empty;
    /// <summary>Banka şube kodu (opsiyonel).</summary>
    public string BankaSubeKodu { get; set; } = string.Empty;
    public string HesapAdi { get; set; } = string.Empty;
    /// <summary>Boşluksuz, büyük harf, TR + 24 hane (mod-97 kontrol dahil).</summary>
    public string Iban { get; set; } = string.Empty;
    /// <summary>Hesap numarası (opsiyonel).</summary>
    public string HesapNo { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="KasaParaBirimleri"/>.</summary>
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Güncel hesap bakiyesi.</summary>
    public decimal Bakiye { get; set; }

    public static BankaHesap Olustur(
        int firmaId,
        int subeId,
        string bankaAdi,
        string hesapAdi,
        string iban,
        string paraBirimi,
        int olusturanKullaniciId,
        string? bankaSubeAdi = null,
        string? bankaSubeKodu = null,
        string? hesapNo = null,
        string? aciklama = null)
    {
        BankaKurallari.BaglamDogrula(firmaId, subeId);
        BankaKurallari.BankaAdiHesapAdiDogrula(bankaAdi, hesapAdi);
        var ibanNormalize = BankaKurallari.IbanDogrula(iban);
        BankaKurallari.AciklamaDogrula(aciklama);
        var pb = KasaParaBirimleri.Dogrula(paraBirimi);

        var kayit = new BankaHesap
        {
            BankaAdi = bankaAdi.Trim(),
            BankaSubeAdi = (bankaSubeAdi ?? string.Empty).Trim(),
            BankaSubeKodu = (bankaSubeKodu ?? string.Empty).Trim(),
            HesapAdi = hesapAdi.Trim(),
            Iban = ibanNormalize,
            HesapNo = (hesapNo ?? string.Empty).Trim(),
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
        string bankaAdi,
        string hesapAdi,
        string iban,
        string? bankaSubeAdi,
        string? bankaSubeKodu,
        string? hesapNo,
        string? aciklama,
        int guncelleyenKullaniciId)
    {
        BankaKurallari.BankaAdiHesapAdiDogrula(bankaAdi, hesapAdi);
        var ibanNormalize = BankaKurallari.IbanDogrula(iban);
        BankaKurallari.AciklamaDogrula(aciklama);

        BankaAdi = bankaAdi.Trim();
        HesapAdi = hesapAdi.Trim();
        Iban = ibanNormalize;
        BankaSubeAdi = (bankaSubeAdi ?? string.Empty).Trim();
        BankaSubeKodu = (bankaSubeKodu ?? string.Empty).Trim();
        HesapNo = (hesapNo ?? string.Empty).Trim();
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
        Bakiye = BankaHareketKurallari.YeniBakiyeHesapla(hareketTipi, Bakiye, tutar);
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
