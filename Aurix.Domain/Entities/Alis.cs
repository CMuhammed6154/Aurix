using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — alış belgesi (şube bazlı). Tedarikçi (CariId) zorunlu.
/// Taslak stok/kasa etkilemez; Tamamlandi stok girişi + kasa ödemesi yapar.
/// </summary>
public class Alis : SubeErpVarlikTemeli
{
    public string AlisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="AlisDurumlari"/>.</summary>
    public string Durum { get; set; } = AlisDurumlari.Taslak;
    /// <summary>DB VARCHAR — <see cref="AlisTurleri"/>.</summary>
    public string AlisTuru { get; set; } = AlisTurleri.Normal;
    /// <summary>Hurda alışında altını satan kişinin adı (kimlik kaydı).</summary>
    public string HurdaSahibiAdi { get; set; } = string.Empty;
    public string HurdaSahibiKimlikNo { get; set; } = string.Empty;
    public string HurdaSahibiTelefon { get; set; } = string.Empty;

    public void HurdaBilgisiAta(string? ad, string? kimlikNo, string? telefon)
    {
        AlisTuru = AlisTurleri.Hurda;
        HurdaSahibiAdi = (ad ?? string.Empty).Trim();
        HurdaSahibiKimlikNo = (kimlikNo ?? string.Empty).Trim();
        HurdaSahibiTelefon = (telefon ?? string.Empty).Trim();
    }

    public static Alis Olustur(
        int firmaId,
        int subeId,
        DateTime alisTarihi,
        string paraBirimi,
        int olusturanKullaniciId,
        int? cariId = null,
        decimal indirimTutari = 0,
        string? aciklama = null,
        string? alisNo = null)
    {
        AlisKurallari.BaglamDogrula(firmaId, subeId, olusturanKullaniciId);
        AlisKurallari.TarihDogrula(alisTarihi);
        AlisKurallari.AciklamaDogrula(aciklama);
        var pb = AlisParaBirimleri.Dogrula(paraBirimi);

        if (cariId is <= 0)
        {
            cariId = null;
        }

        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        var kayit = new Alis
        {
            AlisNo = (alisNo ?? string.Empty).Trim(),
            CariId = cariId,
            AlisTarihi = alisTarihi,
            AraToplam = 0,
            IndirimTutari = AlisKurallari.Yuvarla(indirimTutari),
            GenelToplam = 0,
            ParaBirimi = pb,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            Durum = AlisDurumlari.Taslak
        };
        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    public void AlisNoAta(string alisNo)
    {
        AlisKurallari.AlisNoDogrula(alisNo);
        AlisNo = alisNo.Trim();
    }

    public void BilgileriGuncelle(
        DateTime alisTarihi,
        int? cariId,
        decimal indirimTutari,
        string? aciklama,
        int guncelleyenKullaniciId)
    {
        DuzenlenebilirMiDogrula();
        AlisKurallari.TarihDogrula(alisTarihi);
        AlisKurallari.AciklamaDogrula(aciklama);
        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        if (cariId is <= 0)
        {
            cariId = null;
        }

        AlisTarihi = alisTarihi;
        CariId = cariId;
        IndirimTutari = AlisKurallari.Yuvarla(indirimTutari);
        Aciklama = (aciklama ?? string.Empty).Trim();
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void ToplamlariAta(decimal araToplam, decimal genelToplam)
    {
        AraToplam = AlisKurallari.Yuvarla(araToplam);
        GenelToplam = AlisKurallari.Yuvarla(genelToplam);
    }

    public void Tamamla(int guncelleyenKullaniciId)
    {
        if (!AlisDurumlari.TamamlanabilirMi(Durum))
        {
            throw new DomainKuralIhlaliException("Yalnızca taslak alış tamamlanabilir.");
        }

        if (GenelToplam < 0)
        {
            throw new DomainKuralIhlaliException("Genel toplam geçersiz.");
        }

        Durum = AlisDurumlari.Tamamlandi;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void IptalEt(int guncelleyenKullaniciId)
    {
        if (!AlisDurumlari.IptalEdilebilirMi(Durum))
        {
            throw new DomainKuralIhlaliException(
                Durum == AlisDurumlari.Iptal
                    ? "Alış zaten iptal edilmiş."
                    : "Yalnızca tamamlanmış alış iptal edilebilir.");
        }

        Durum = AlisDurumlari.Iptal;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void DuzenlenebilirMiDogrula()
    {
        if (!AlisDurumlari.DuzenlenebilirMi(Durum))
        {
            throw new DomainKuralIhlaliException("Yalnızca taslak alış düzenlenebilir.");
        }
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
