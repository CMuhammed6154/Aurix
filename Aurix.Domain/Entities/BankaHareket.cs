using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — banka hesabı hareketi (geçmiş kayıt). Fiziksel UPDATE/DELETE yok.
/// </summary>
public class BankaHareket : ISubeBaglamli
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public int BankaHesapId { get; set; }
    /// <summary>DB VARCHAR — <see cref="BankaHareketTipleri"/>.</summary>
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = KasaParaBirimleri.Try;
    public decimal OncekiBakiye { get; set; }
    public decimal SonrakiBakiye { get; set; }
    public int? CariId { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static BankaHareket Olustur(
        int firmaId,
        int subeId,
        int bankaHesapId,
        string hareketTipi,
        decimal tutar,
        string paraBirimi,
        DateTime hareketTarihi,
        int olusturanKullaniciId,
        int? cariId = null,
        string? aciklama = null,
        string? kaynakTipi = null,
        int? kaynakId = null,
        int? ilgiliHareketId = null)
    {
        BankaHareketKurallari.BaglamDogrula(firmaId, subeId, bankaHesapId, olusturanKullaniciId);
        var tip = BankaHareketTipleri.Dogrula(hareketTipi);
        BankaHareketKurallari.TutarDogrula(tutar);
        var pb = KasaParaBirimleri.Dogrula(paraBirimi);
        BankaHareketKurallari.AciklamaDogrula(aciklama);

        if (hareketTarihi == default)
        {
            throw new DomainDogrulamaException("Hareket tarihi zorunludur.");
        }

        if (cariId is <= 0)
        {
            cariId = null;
        }

        if (BankaHareketTipleri.CariBaglantiliMi(tip) && cariId is null)
        {
            throw new DomainDogrulamaException("Bu hareket tipi için cari zorunludur.");
        }

        var kaynak = string.IsNullOrWhiteSpace(kaynakTipi)
            ? (cariId.HasValue ? BankaHareketKaynakTipleri.Cari : BankaHareketKaynakTipleri.Manuel)
            : kaynakTipi.Trim();

        return new BankaHareket
        {
            FirmaId = firmaId,
            SubeId = subeId,
            BankaHesapId = bankaHesapId,
            HareketTipi = tip,
            Tutar = tutar,
            ParaBirimi = pb,
            CariId = cariId,
            KaynakTipi = kaynak,
            KaynakId = kaynakId,
            IlgiliHareketId = ilgiliHareketId is > 0 ? ilgiliHareketId : null,
            HareketTarihi = hareketTarihi,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void BakiyeAnliklariniAta(decimal onceki, decimal sonraki)
    {
        OncekiBakiye = onceki;
        SonrakiBakiye = sonraki;
    }

    public void IlgiliHareketBagla(int ilgiliHareketId)
    {
        if (ilgiliHareketId <= 0)
        {
            throw new DomainDogrulamaException("İlgili hareket kimliği geçersiz.");
        }

        IlgiliHareketId = ilgiliHareketId;
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
