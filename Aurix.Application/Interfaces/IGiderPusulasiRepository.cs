using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IGiderPusulasiRepository
{
    Task<(IReadOnlyList<GiderPusulasiDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, string? arama,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default);

    Task<GiderPusulasiDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, GiderPusulasiOlusturDto dto, string paraBirimi,
        decimal stopajTutari, decimal netTutar, CancellationToken ct = default);

    Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default);
}
