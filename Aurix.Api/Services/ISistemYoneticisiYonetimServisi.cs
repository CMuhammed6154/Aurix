using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface ISistemYoneticisiYonetimServisi
{
    Task<List<SistemYoneticisiDto>> ListeleAsync();
    Task<SistemYoneticisiDto?> GetirAsync(int id);
    Task<(SistemYoneticisiDto? Kayit, string? Hata)> OlusturAsync(SistemYoneticisiOlusturDto dto);
    Task<(SistemYoneticisiDto? Kayit, string? Hata)> GuncelleAsync(int id, SistemYoneticisiGuncelleDto dto);
    Task<SistemYoneticisiDto?> PasifYapAsync(int id);
}
