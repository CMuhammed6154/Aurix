using Aurix.Api.Models;

namespace Aurix.Api.Repositories;

public interface ILisansRepository
{
    Task<List<Lisans>> ListeleAsync();
    Task<Lisans?> GetirAsync(int id);
    Task<bool> FirmaVarMiAsync(int firmaId);
    Task<Lisans> EkleAsync(Lisans lisans);
    Task GuncelleAsync(Lisans lisans);
}
