using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IGunSonuRepository
{
    /// <summary>Şubenin aktif kasaları için gün hareket özeti ve gün sonu sistem bakiyesi.</summary>
    Task<IReadOnlyList<GunSonuKasaDto>> OnizlemeAsync(int firmaId, int subeId, DateTime tarih, CancellationToken ct = default);

    Task<bool> VarMiAsync(int firmaId, int subeId, DateTime tarih, CancellationToken ct = default);

    Task<int> KaydetAsync(
        int firmaId, int subeId, int kullaniciId, DateTime tarih, string aciklama,
        IReadOnlyList<GunSonuKasaDto> satirlar, CancellationToken ct = default);

    Task<IReadOnlyList<GunSonuDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime? baslangic, DateTime? bitis, int limit, CancellationToken ct = default);

    Task<GunSonuDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);
}
