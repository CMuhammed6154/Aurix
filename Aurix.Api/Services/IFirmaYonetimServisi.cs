using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface IFirmaYonetimServisi
{
    Task<List<FirmaDto>> ListeleAsync();
    Task<FirmaDto?> GetirAsync(int id);
    Task<FirmaDetayDto?> GetirDetayAsync(int id);
    Task<FirmaDto?> GuncelleAsync(int id, FirmaGuncelleDto dto);
    Task<FirmaDto?> PasifYapAsync(int id);
    Task<FirmaDto?> AktifYapAsync(int id);
}
