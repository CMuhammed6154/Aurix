using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Şube bazlı stok bakiyesi ve stok hareketleri.</summary>
public interface IStokYonetimServisi
{
    Task<SayfalamaYanit<StokListeDto>> ListeleAsync(
        StokFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<StokDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<StokDto?> BakiyeGetirAsync(
        int subeId,
        int urunId,
        CancellationToken iptalToken = default);

    Task<StokUrunOzetDto?> UrunOzetGetirAsync(int urunId, CancellationToken iptalToken = default);

    /// <summary>Ürün kartındaki kritik stok eşiğini ayarlar (null = kaldırır).</summary>
    Task KritikEsikAyarlaAsync(int urunId, decimal? kritikStokMiktari, CancellationToken iptalToken = default);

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

    Task<StokTransferSonucDto> TransferAsync(
        StokTransferDto dto,
        CancellationToken iptalToken = default);

    /// <summary>Modül entegrasyonu (Tamir/Alış/Satış) — kaynaklı hareket.</summary>
    Task<StokHareketDto> KaynakliHareketUygulaAsync(
        int subeId,
        int urunId,
        string hareketTipi,
        string kaynakTipi,
        int kaynakId,
        decimal miktar,
        DateTime hareketTarihi,
        decimal? gram = null,
        decimal? hasGram = null,
        string? aciklama = null,
        CancellationToken iptalToken = default);

    Task<bool> KaynakHareketVarMiAsync(
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default);

    /// <summary>Kaynak hareket miktar/gram (Tamir iadesi simetrisi).</summary>
    Task<StokHareketDto?> KaynakHareketGetirAsync(
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default);
}
