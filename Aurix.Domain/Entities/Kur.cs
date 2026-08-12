using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — altın / döviz kur kaydı (firma geneli, şube bağımsız).
/// Geçmiş append-only: yeni kur = yeni satır; eski satırlar silinmez.
/// </summary>
public class Kur : FirmaErpVarlikTemeli
{
    public string KurTuru { get; set; } = KurTurleri.Doviz;
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public decimal Alis { get; set; }
    public decimal Satis { get; set; }
    public string ParaBirimi { get; set; } = KurParaBirimleri.Try;
    /// <summary>Kurun geçerli olduğu takvim günü (UTC date kısmı).</summary>
    public DateTime Tarih { get; set; }
    public string Kaynak { get; set; } = KurKaynaklari.Manuel;
    /// <summary>Altın kurunda mevcut Ayar tanımına isteğe bağlı bağ.</summary>
    public int? AyarId { get; set; }

    public static Kur Olustur(
        int firmaId,
        string kurTuru,
        string kod,
        string ad,
        decimal alis,
        decimal satis,
        string paraBirimi,
        DateTime tarih,
        int olusturanKullaniciId,
        string? kaynak = null,
        int? ayarId = null)
    {
        KurKurallari.BaglamDogrula(firmaId, olusturanKullaniciId);
        var tur = KurTurleri.Dogrula(kurTuru);
        var k = KurKurallari.KodDogrula(kod);
        var a = KurKurallari.AdDogrula(ad);
        var pb = KurParaBirimleri.Dogrula(paraBirimi);
        KurKurallari.TarihDogrula(tarih);
        var kay = KurKaynaklari.Dogrula(kaynak ?? KurKaynaklari.Manuel);

        if (ayarId is <= 0)
        {
            ayarId = null;
        }

        if (tur == KurTurleri.Doviz && ayarId.HasValue)
        {
            throw new DomainDogrulamaException("Döviz kurunda ayar bağlantısı kullanılamaz.");
        }

        var kayit = new Kur
        {
            KurTuru = tur,
            Kod = k,
            Ad = a,
            Alis = KurKurallari.TutarDogrula(alis, "Alış kuru"),
            Satis = KurKurallari.TutarDogrula(satis, "Satış kuru"),
            ParaBirimi = pb,
            Tarih = tarih.Date,
            Kaynak = kay,
            AyarId = ayarId,
            AktifMi = true
        };
        kayit.FirmaBaglamiAta(firmaId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    public void PasifeAl(int guncelleyenKullaniciId)
    {
        if (!AktifMi)
        {
            throw new DomainKuralIhlaliException("Kur kaydı zaten pasif.");
        }

        AktifMi = false;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }
}
