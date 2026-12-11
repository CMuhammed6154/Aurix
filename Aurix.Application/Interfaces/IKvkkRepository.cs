using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IKvkkRepository
{
    Task<(IReadOnlyList<KvkkOnayDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, int? cariId, string? tur, string? durum, int limit, int offset, CancellationToken ct = default);

    Task<IReadOnlyList<KvkkCariOzetDto>> CariOzetAsync(int firmaId, string? arama, int limit, CancellationToken ct = default);

    Task<KvkkOnayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(int firmaId, int kullaniciId, KvkkOnayOlusturDto dto, CancellationToken ct = default);

    Task<bool> GeriAlAsync(int firmaId, int id, CancellationToken ct = default);
}
