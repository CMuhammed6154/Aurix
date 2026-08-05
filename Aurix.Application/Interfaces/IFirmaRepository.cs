using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface IFirmaRepository
{
    Task<List<Firma>> ListeleAsync();
    Task<Firma?> GetirAsync(int id);
    Task<Firma> EkleAsync(Firma firma);
    Task GuncelleAsync(Firma firma);
    Task KaydetAsync();
}
