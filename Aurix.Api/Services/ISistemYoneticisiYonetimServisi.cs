using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface ISistemYoneticisiYonetimServisi
{
    Task<SayfalamaYanit<SistemYoneticisiDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20);
    Task<SistemYoneticisiDto?> GetirAsync(int id);
    Task<(SistemYoneticisiDto? Kayit, string? Hata)> OlusturAsync(SistemYoneticisiOlusturDto dto);
    Task<(SistemYoneticisiDto? Kayit, string? Hata)> GuncelleAsync(int id, SistemYoneticisiGuncelleDto dto);
    Task<SistemYoneticisiDto?> PasifYapAsync(int id);
}
