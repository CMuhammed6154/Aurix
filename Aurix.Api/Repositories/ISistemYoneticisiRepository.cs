using Aurix.Api.DTOs;
using Aurix.Api.Models;

namespace Aurix.Api.Repositories;

public interface ISistemYoneticisiRepository
{
    Task<SayfalamaYanit<SistemYoneticisi>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu);
    Task<SistemYoneticisi?> GetirAsync(int id);
    Task<bool> EmailKullaniliyorMuAsync(string email, int? haricId = null);
    Task<SistemYoneticisi> EkleAsync(SistemYoneticisi yonetici);
    Task GuncelleAsync(SistemYoneticisi yonetici);
}
