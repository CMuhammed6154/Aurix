using Aurix.Application.DTOs;
using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface ISistemYoneticisiRepository
{
    Task<SayfalamaYanit<SistemYoneticisi>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu);
    Task<SistemYoneticisi?> GetirAsync(int id);
    Task<bool> EmailKullaniliyorMuAsync(string email, int? haricId = null);
    Task<SistemYoneticisi> EkleAsync(SistemYoneticisi yonetici);
    Task GuncelleAsync(SistemYoneticisi yonetici);
}
