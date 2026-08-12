using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — satış belgesi (şube bazlı).
/// Taslak stok/kasa etkilemez; Tamamlandi stok çıkışı + kasa tahsilatı yapar.
/// </summary>
public class Satis : SubeErpVarlikTemeli
{
    public string SatisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public DateTime SatisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="SatisDurumlari"/>.</summary>
    public string Durum { get; set; } = SatisDurumlari.Taslak;

    public static Satis Olustur(
        int firmaId,
        int subeId,
        DateTime satisTarihi,
        string paraBirimi,
        int olusturanKullaniciId,
        int? cariId = null,
        decimal indirimTutari = 0,
        string? aciklama = null,
        string? satisNo = null)
    {
        SatisKurallari.BaglamDogrula(firmaId, subeId, olusturanKullaniciId);
        SatisKurallari.TarihDogrula(satisTarihi);
        SatisKurallari.AciklamaDogrula(aciklama);
        var pb = SatisParaBirimleri.Dogrula(paraBirimi);

        if (cariId is <= 0)
        {
            cariId = null;
        }

        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        var kayit = new Satis
        {
            SatisNo = (satisNo ?? string.Empty).Trim(),
            CariId = cariId,
            SatisTarihi = satisTarihi,
            AraToplam = 0,
            IndirimTutari = SatisKurallari.Yuvarla(indirimTutari),
            GenelToplam = 0,
            ParaBirimi = pb,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            Durum = SatisDurumlari.Taslak
        };
        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(olusturanKullaniciId);
        return kayit;
    }

    public void SatisNoAta(string satisNo)
    {
        SatisKurallari.SatisNoDogrula(satisNo);
        SatisNo = satisNo.Trim();
    }

    public void BilgileriGuncelle(
        DateTime satisTarihi,
        int? cariId,
        decimal indirimTutari,
        string? aciklama,
        int guncelleyenKullaniciId)
    {
        DuzenlenebilirMiDogrula();
        SatisKurallari.TarihDogrula(satisTarihi);
        SatisKurallari.AciklamaDogrula(aciklama);
        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        if (cariId is <= 0)
        {
            cariId = null;
        }

        SatisTarihi = satisTarihi;
        CariId = cariId;
        IndirimTutari = SatisKurallari.Yuvarla(indirimTutari);
        Aciklama = (aciklama ?? string.Empty).Trim();
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void ToplamlariAta(decimal araToplam, decimal genelToplam)
    {
        AraToplam = SatisKurallari.Yuvarla(araToplam);
        GenelToplam = SatisKurallari.Yuvarla(genelToplam);
    }

    public void Tamamla(int guncelleyenKullaniciId)
    {
        if (!SatisDurumlari.TamamlanabilirMi(Durum))
        {
            throw new DomainKuralIhlaliException("Yalnızca taslak satış tamamlanabilir.");
        }

        if (GenelToplam < 0)
        {
            throw new DomainKuralIhlaliException("Genel toplam geçersiz.");
        }

        Durum = SatisDurumlari.Tamamlandi;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void IptalEt(int guncelleyenKullaniciId)
    {
        if (!SatisDurumlari.IptalEdilebilirMi(Durum))
        {
            throw new DomainKuralIhlaliException(
                Durum == SatisDurumlari.Iptal
                    ? "Satış zaten iptal edilmiş."
                    : "Yalnızca tamamlanmış satış iptal edilebilir.");
        }

        Durum = SatisDurumlari.Iptal;
        GuncellemeBilgisiAta(guncelleyenKullaniciId);
    }

    public void DuzenlenebilirMiDogrula()
    {
        if (!SatisDurumlari.DuzenlenebilirMi(Durum))
        {
            throw new DomainKuralIhlaliException("Yalnızca taslak satış düzenlenebilir.");
        }
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
