using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

public interface IFirmaYonetimServisi
{
    Task<SayfalamaYanit<FirmaDto>> ListeleAsync(
        int sayfa = 1,
        int sayfaBoyutu = 20,
        string? arama = null,
        bool? aktifMi = null);
    Task<FirmaDto?> GetirAsync(int id);
    Task<FirmaDetayDto?> GetirDetayAsync(int id);
    Task<FirmaDto?> GuncelleAsync(int id, FirmaGuncelleDto dto);
    Task<FirmaDto?> PasifYapAsync(int id);
    Task<FirmaDto?> AktifYapAsync(int id);

    /// <summary>
    /// Merkez kaydını siler (lisans, şube vb.).
    /// Firma PostgreSQL veritabanına dokunulmaz — manuel silinir.
    /// </summary>
    Task<(bool Basarili, string? Hata)> SilAsync(int id);
}
