using Aurix.Api.Models;

namespace Aurix.Api.Repositories;

public interface IFirmaRepository
{
    Task<List<Firma>> ListeleAsync();
    Task<Firma?> GetirAsync(int id);
    Task<Firma> EkleAsync(Firma firma);
    Task GuncelleAsync(Firma firma);
    Task KaydetAsync();
}
