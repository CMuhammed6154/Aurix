using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Şube bazlı stok bakiyesi ve stok hareketleri.</summary>
public interface IStokYonetimServisi
{
    Task<SayfalamaYanit<StokListeDto>> ListeleAsync(
        StokFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<StokDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    /// <summary>Şube + ürün bakiyesi (yoksa miktar 0; şube yetkisi zorunlu).</summary>
    Task<StokDto?> BakiyeGetirAsync(
        int subeId,
        int urunId,
        CancellationToken iptalToken = default);

    Task<SayfalamaYanit<StokHareketListeDto>> HareketListeleAsync(
        StokHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<StokHareketDto?> HareketGetirAsync(int hareketId, CancellationToken iptalToken = default);

    Task<StokHareketDto> ManuelGirisAsync(
        StokHareketManuelDto dto,
        CancellationToken iptalToken = default);

    Task<StokHareketDto> ManuelCikisAsync(
        StokHareketManuelDto dto,
        CancellationToken iptalToken = default);
}
