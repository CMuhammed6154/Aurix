using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Şube bazlı banka hesapları ve banka hareketleri.</summary>
public interface IBankaYonetimServisi
{
    Task<SayfalamaYanit<BankaHesapListeDto>> ListeleAsync(
        BankaHesapFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<BankaHesapDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<BankaHesapDto> OlusturAsync(BankaHesapOlusturDto dto, CancellationToken iptalToken = default);

    Task<BankaHesapDto> GuncelleAsync(int id, BankaHesapGuncelleDto dto, CancellationToken iptalToken = default);

    Task<SayfalamaYanit<BankaHareketListeDto>> HareketListeleAsync(
        BankaHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<BankaHareketDto?> HareketGetirAsync(int hareketId, CancellationToken iptalToken = default);

    Task<BankaHareketDto> HareketOlusturAsync(
        BankaHareketOlusturDto dto,
        CancellationToken iptalToken = default);

    Task<BankaTransferSonucDto> TransferAsync(
        BankaTransferDto dto,
        CancellationToken iptalToken = default);
}
