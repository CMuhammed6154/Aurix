using Aurix.Application.DTOs;
using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface ILisansRepository
{
    Task<SayfalamaYanit<LisansDto>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu, int? firmaId = null);
    Task<Lisans?> GetirAsync(int id);
    Task<bool> FirmaVarMiAsync(int firmaId);
    Task<Lisans> EkleAsync(Lisans lisans);
    Task GuncelleAsync(Lisans lisans);
}
