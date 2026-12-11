using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IHavaleIstegiRepository
{
    Task<(IReadOnlyList<HavaleIstegiDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default);

    Task<HavaleIstegiDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, HavaleIstegiOlusturDto dto, CancellationToken ct = default);

    /// <summary>Bekleyen isteği sonuçlandırır; zaten sonuçlanmışsa false.</summary>
    Task<bool> SonuclandirAsync(
        int firmaId, int id, int kullaniciId, string yeniDurum, int? bankaHareketId, CancellationToken ct = default);
}
