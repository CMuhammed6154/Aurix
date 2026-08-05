using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface ILisansYonetimServisi
{
    Task<SayfalamaYanit<LisansDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20, int? firmaId = null);
    Task<LisansDto?> GetirAsync(int id);
    Task<LisansDto?> OlusturAsync(LisansOlusturDto dto);
    Task<LisansDto?> GuncelleAsync(int id, LisansGuncelleDto dto);
    Task<LisansDto?> PasifYapAsync(int id);
}
