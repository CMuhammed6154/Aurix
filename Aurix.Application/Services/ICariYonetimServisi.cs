using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Cari yönetim iş akışı (FirmaCalismaContext + ICariRepository).</summary>
public interface ICariYonetimServisi
{
    Task<SayfalamaYanit<CariListeDto>> ListeleAsync(
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
        bool? musteriMi = null,
        bool? tedarikciMi = null,
        int sayfa = 1,
        int sayfaBoyutu = 20,
        CancellationToken iptalToken = default);

    Task<CariDetayDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<CariDto> OlusturAsync(CariOlusturDto dto, CancellationToken iptalToken = default);

    Task<CariDto> GuncelleAsync(int id, CariGuncelleDto dto, CancellationToken iptalToken = default);

    /// <summary>Fiziksel silme yok; AktifMi = false.</summary>
    Task<CariDto> PasifYapAsync(int id, CancellationToken iptalToken = default);

    /// <summary>Aktif/pasif durumunu günceller.</summary>
    Task<CariDto> AktifPasifAyarlaAsync(int id, bool aktifMi, CancellationToken iptalToken = default);

    /// <summary>
    /// Cariyi siler. Hareketi varsa engellenir (adres/yetkili CASCADE silinir).
    /// </summary>
    Task SilAsync(int id, CancellationToken iptalToken = default);

    Task<IReadOnlyList<CariAdresDto>> AdresListeleAsync(int cariId, CancellationToken iptalToken = default);

    Task<CariAdresDto> AdresEkleAsync(int cariId, CariAdresOlusturDto dto, CancellationToken iptalToken = default);

    Task<CariAdresDto> AdresGuncelleAsync(
        int cariId,
        int adresId,
        CariAdresGuncelleDto dto,
        CancellationToken iptalToken = default);

    Task AdresSilAsync(int cariId, int adresId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<CariYetkiliDto>> YetkiliListeleAsync(int cariId, CancellationToken iptalToken = default);

    Task<CariYetkiliDto> YetkiliEkleAsync(
        int cariId,
        CariYetkiliOlusturDto dto,
        CancellationToken iptalToken = default);

    Task<CariYetkiliDto> YetkiliGuncelleAsync(
        int cariId,
        int yetkiliId,
        CariYetkiliGuncelleDto dto,
        CancellationToken iptalToken = default);

    Task YetkiliSilAsync(int cariId, int yetkiliId, CancellationToken iptalToken = default);

    /// <summary>
    /// Hareket listesi + aktif filtreye göre gerçek (sayfa bağımsız) bakiye özeti.
    /// Varsayılan şube = aktif çalışma şubesi. Farklı SubeId istenirse yetkisiz sayılır.
    /// </summary>
    Task<CariHareketSayfaDto> HareketleriListeleAsync(
        int? cariId = null,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        int sayfa = 1,
        int sayfaBoyutu = 20,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Manuel cari hareket ekler (açılış bakiyesi, ödeme, tahsilat vb.).
    /// Aktif çalışma şubesinde oluşturulur.
    /// </summary>
    Task<CariHareketDto> HareketEkleAsync(
        int cariId,
        CariHareketOlusturDto dto,
        CancellationToken iptalToken = default);
}
