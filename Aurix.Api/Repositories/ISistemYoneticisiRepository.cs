using Aurix.Api.Models;

namespace Aurix.Api.Repositories;

public interface ISistemYoneticisiRepository
{
    Task<List<SistemYoneticisi>> ListeleAsync();
    Task<SistemYoneticisi?> GetirAsync(int id);
    Task<bool> EmailKullaniliyorMuAsync(string email, int? haricId = null);
    Task<SistemYoneticisi> EkleAsync(SistemYoneticisi yonetici);
    Task GuncelleAsync(SistemYoneticisi yonetici);
}
