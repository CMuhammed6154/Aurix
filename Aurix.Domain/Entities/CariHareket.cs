using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — cari finans hareketi.
/// Firma + Şube + Kullanıcı bağlamında oluşur; yalnızca CariId ile tanımlanmaz.
/// </summary>
public class CariHareket : ISubeBaglamli
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public int CariId { get; set; }
    public DateTime HareketTarihi { get; set; }
    /// <summary>DB VARCHAR — <see cref="CariHareketTipleri"/>.</summary>
    public string HareketTipi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Borc { get; set; }
    public decimal Alacak { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    /// <summary>Firma bakışında net etki (Borç − Alacak).</summary>
    public decimal NetBakiyeKatki => Borc - Alacak;

    /// <summary>
    /// Yeni hareket oluşturur. FirmaId, SubeId, CariId ve kullanıcı zorunludur.
    /// </summary>
    public static CariHareket Olustur(
        int firmaId,
        int subeId,
        int cariId,
        DateTime hareketTarihi,
        string hareketTipi,
        decimal borc,
        decimal alacak,
        int olusturanKullaniciId,
        string? aciklama = null,
        string? kaynakTipi = null,
        int? kaynakId = null)
    {
        CariHareketKurallari.BaglamDogrula(firmaId, subeId, cariId, olusturanKullaniciId);
        var tip = CariHareketTipleri.Dogrula(hareketTipi);
        CariHareketKurallari.TutarlariDogrula(borc, alacak);

        if (hareketTarihi == default)
        {
            throw new DomainDogrulamaException("Hareket tarihi zorunludur.");
        }

        var hareket = new CariHareket
        {
            FirmaId = firmaId,
            SubeId = subeId,
            CariId = cariId,
            HareketTarihi = hareketTarihi,
            HareketTipi = tip,
            Borc = borc,
            Alacak = alacak,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            KaynakTipi = (kaynakTipi ?? string.Empty).Trim(),
            KaynakId = kaynakId,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };

        CariHareketKurallari.HareketiDogrula(hareket);
        return hareket;
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);

    public void AktifCariIcinDogrula(Cari cari) =>
        CariHareketKurallari.CariFirmaUyumuDogrula(cari, this);
}
