using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface ILisansYonetimServisi
{
    Task<List<LisansDto>> ListeleAsync();
    Task<LisansDto?> GetirAsync(int id);
    Task<LisansDto?> OlusturAsync(LisansOlusturDto dto);
    Task<LisansDto?> GuncelleAsync(int id, LisansGuncelleDto dto);
    Task<LisansDto?> PasifYapAsync(int id);
}
