using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Tamir / Servis yönetim iş akışı (FirmaCalismaContext + şube yetkisi).</summary>
public interface ITamirYonetimServisi
{
    Task<SayfalamaYanit<TamirListeDto>> ListeleAsync(
        TamirFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<TamirDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<TamirDto> OlusturAsync(TamirOlusturDto dto, CancellationToken iptalToken = default);

    Task<TamirDto> GuncelleAsync(int id, TamirGuncelleDto dto, CancellationToken iptalToken = default);

    Task<TamirDto> DurumGuncelleAsync(
        int id,
        TamirDurumGuncelleDto dto,
        CancellationToken iptalToken = default);

    Task<TamirDto> TeslimEtAsync(
        int id,
        TamirTeslimDto dto,
        CancellationToken iptalToken = default);

    Task<TamirDto> IptalEtAsync(int id, CancellationToken iptalToken = default);
}
