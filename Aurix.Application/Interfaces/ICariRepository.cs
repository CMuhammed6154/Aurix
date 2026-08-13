using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB Cari veri erişimi (Dapper / tenant oturum).
/// Cari kart firma bazlıdır; CariHareket firma + şube bazlıdır.
/// </summary>
public interface ICariRepository : IFirmaDbRepository<Cari>
{
    // —— Cari kart ——

    /// <summary>Firma bazlı cari listesi (arama, tip, aktif, sayfalama).</summary>
    Task<(IReadOnlyList<Cari> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
        bool? musteriMi = null,
        bool? tedarikciMi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    /// <summary>Firma + Id ile cari getirir.</summary>
    Task<Cari?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Firma bazlı sonraki CariNo (CR000001…).
    /// Çağıran taraf Ekle ile aynı transaction'da kullanmalıdır.
    /// </summary>
    Task<string> SonrakiCariNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default);

    /// <summary>Yeni cari kartı ekler; oluşan Id döner.</summary>
    Task<int> EkleAsync(
        Cari cari,
        CancellationToken iptalToken = default);

    /// <summary>Mevcut cari kartını günceller (FirmaId doğrulamalı).</summary>
    Task<bool> GuncelleAsync(
        Cari cari,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Cari kartını siler (adres/yetkili CASCADE).
    /// Çağıran taraf <see cref="KullanimVarMiAsync"/> ile kullanım kontrolünü yapmalıdır.
    /// </summary>
    Task<bool> SilAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    /// <summary>Firmadaki cariye ait herhangi bir şubede CariHareket var mı?</summary>
    Task<bool> HareketVarMiAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// CariHareket, Satış, Alış, Tamir veya KasaHareket (CariId) kaydı var mı?
    /// Tüm şubeler dahil; adres/yetkili kart alt kayıtları sayılmaz.
    /// </summary>
    Task<bool> KullanimVarMiAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Bir carinin borç/alacak toplamı. subeId/tarih/tip verilmezse tüm şubeler ve tüm zamanlar.
    /// </summary>
    Task<(decimal Borc, decimal Alacak)> BakiyeHesaplaAsync(
        int firmaId,
        int cariId,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Verilen cari kimlikleri için net bakiye (Borç − Alacak), tüm şubeler / tüm zamanlar.
    /// Hareketi olmayan cariler sonuçta yer almaz (çağıran taraf 0 varsaymalı).
    /// </summary>
    Task<IReadOnlyDictionary<int, decimal>> TopluNetBakiyeHesaplaAsync(
        int firmaId,
        IReadOnlyCollection<int> cariIdleri,
        CancellationToken iptalToken = default);

    // —— CariAdres ——

    Task<IReadOnlyList<CariAdres>> AdresleriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default);

    Task<int> AdresEkleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default);

    Task<bool> AdresGuncelleAsync(
        int firmaId,
        CariAdres adres,
        CancellationToken iptalToken = default);

    Task<bool> AdresSilAsync(
        int firmaId,
        int cariId,
        int adresId,
        CancellationToken iptalToken = default);

    // —— CariYetkili ——

    Task<IReadOnlyList<CariYetkili>> YetkilileriGetirAsync(
        int firmaId,
        int cariId,
        CancellationToken iptalToken = default);

    Task<int> YetkiliEkleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default);

    Task<bool> YetkiliGuncelleAsync(
        int firmaId,
        CariYetkili yetkili,
        CancellationToken iptalToken = default);

    Task<bool> YetkiliSilAsync(
        int firmaId,
        int cariId,
        int yetkiliId,
        CancellationToken iptalToken = default);

    // —— CariHareket ——

    /// <summary>
    /// Hareket listesi. FirmaId zorunlu; SubeId / CariId / tarih / tip isteğe bağlı.
    /// Yalnızca CariId ile sorgu yapılmaz.
    /// </summary>
    Task<(IReadOnlyList<CariHareket> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        int? cariId = null,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    /// <summary>Manuel cari hareket ekler (açılış bakiyesi, ödeme, tahsilat vb.).</summary>
    Task<int> HareketEkleAsync(
        CariHareket hareket,
        CancellationToken iptalToken = default);
}
