using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — tamir / servis kaydı.
/// Operasyonel kayıt: Firma + Şube. Cari ve Ürün referanslıdır.
/// </summary>
public class Tamir : SubeErpVarlikTemeli
{
    public string TamirNo { get; set; } = string.Empty;
    public int CariId { get; set; }
    public int UrunId { get; set; }
    public DateTime KabulTarihi { get; set; }
    public string TeslimAlmaAciklamasi { get; set; } = string.Empty;
    public string YapilacakIslem { get; set; } = string.Empty;
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    /// <summary>DB VARCHAR — <see cref="TamirDurumlari"/>.</summary>
    public string Durum { get; set; } = TamirDurumlari.Beklemede;
    public DateTime? TeslimTarihi { get; set; }
    public string TeslimAciklamasi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;

    public static Tamir Olustur(
        int firmaId,
        int subeId,
        string tamirNo,
        int cariId,
        int urunId,
        DateTime kabulTarihi,
        int olusturanKullaniciId,
        string? teslimAlmaAciklamasi = null,
        string? yapilacakIslem = null,
        DateTime? tahminiTeslimTarihi = null,
        decimal? maliyet = null,
        decimal? musteriFiyati = null,
        string? aciklama = null)
    {
        TamirKurallari.BaglamDogrula(firmaId, subeId, cariId, urunId, olusturanKullaniciId);
        TamirKurallari.TamirNoDogrula(tamirNo);
        TamirKurallari.TarihleriDogrula(kabulTarihi, tahminiTeslimTarihi);
        TamirKurallari.TutarlariDogrula(maliyet, musteriFiyati);
        TamirKurallari.MetinUzunluklariDogrula(
            yapilacakIslem,
            teslimAlmaAciklamasi,
            null,
            aciklama);

        var kayit = new Tamir
        {
            TamirNo = tamirNo.Trim(),
            CariId = cariId,
            UrunId = urunId,
            KabulTarihi = kabulTarihi.Date,
            TeslimAlmaAciklamasi = (teslimAlmaAciklamasi ?? string.Empty).Trim(),
            YapilacakIslem = (yapilacakIslem ?? string.Empty).Trim(),
            TahminiTeslimTarihi = tahminiTeslimTarihi?.Date,
            Maliyet = maliyet,
            MusteriFiyati = musteriFiyati,
            Durum = TamirDurumlari.Beklemede,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            AktifMi = true
        };

        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    public void BilgileriGuncelle(
        int guncelleyenKullaniciId,
        DateTime kabulTarihi,
        string? teslimAlmaAciklamasi,
        string? yapilacakIslem,
        DateTime? tahminiTeslimTarihi,
        decimal? maliyet,
        decimal? musteriFiyati,
        string? aciklama)
    {
        TamirKurallari.DuzenlenebilirOlmali(Durum);
        TamirKurallari.TarihleriDogrula(kabulTarihi, tahminiTeslimTarihi);
        TamirKurallari.TutarlariDogrula(maliyet, musteriFiyati);
        TamirKurallari.MetinUzunluklariDogrula(
            yapilacakIslem,
            teslimAlmaAciklamasi,
            null,
            aciklama);

        KabulTarihi = kabulTarihi.Date;
        TeslimAlmaAciklamasi = (teslimAlmaAciklamasi ?? string.Empty).Trim();
        YapilacakIslem = (yapilacakIslem ?? string.Empty).Trim();
        TahminiTeslimTarihi = tahminiTeslimTarihi?.Date;
        Maliyet = maliyet;
        MusteriFiyati = musteriFiyati;
        Aciklama = (aciklama ?? string.Empty).Trim();
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void DurumGuncelle(string yeniDurum, int guncelleyenKullaniciId)
    {
        TamirKurallari.DurumGecisiniDogrula(Durum, yeniDurum);
        Durum = TamirDurumlari.Dogrula(yeniDurum);
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void TeslimEt(
        DateTime teslimTarihi,
        int guncelleyenKullaniciId,
        string? teslimAciklamasi = null)
    {
        TamirKurallari.TeslimEdilebilirOlmali(Durum);
        if (teslimTarihi == default)
        {
            throw new DomainDogrulamaException("Teslim tarihi zorunludur.");
        }

        if (teslimTarihi.Date < KabulTarihi.Date)
        {
            throw new DomainDogrulamaException("Teslim tarihi kabul tarihinden önce olamaz.");
        }

        TamirKurallari.MetinUzunluklariDogrula(null, null, teslimAciklamasi, null);

        TeslimTarihi = teslimTarihi.Date;
        TeslimAciklamasi = (teslimAciklamasi ?? string.Empty).Trim();
        Durum = TamirDurumlari.TeslimEdildi;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void IptalEt(int guncelleyenKullaniciId)
    {
        if (TamirDurumlari.KapaliMi(Durum))
        {
            throw new DomainKuralIhlaliException(
                "Kapalı tamir kaydı iptal edilemez.");
        }

        Durum = TamirDurumlari.Iptal;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
