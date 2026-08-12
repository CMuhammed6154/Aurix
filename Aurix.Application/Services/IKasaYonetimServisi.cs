using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Şube bazlı kasa kartları ve kasa hareketleri.</summary>
public interface IKasaYonetimServisi
{
    Task<SayfalamaYanit<KasaListeDto>> ListeleAsync(
        KasaFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<KasaDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<KasaDto> OlusturAsync(KasaOlusturDto dto, CancellationToken iptalToken = default);

    Task<KasaDto> GuncelleAsync(int id, KasaGuncelleDto dto, CancellationToken iptalToken = default);

    Task<SayfalamaYanit<KasaHareketListeDto>> HareketListeleAsync(
        KasaHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<KasaHareketDto?> HareketGetirAsync(int hareketId, CancellationToken iptalToken = default);

    Task<KasaHareketDto> HareketOlusturAsync(
        KasaHareketOlusturDto dto,
        CancellationToken iptalToken = default);

    Task<KasaTransferSonucDto> TransferAsync(
        KasaTransferDto dto,
        CancellationToken iptalToken = default);
}
