using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IDovizCevrimRepository
{
    Task<(IReadOnlyList<DovizCevrimDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default);

    Task<DovizCevrimDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, DovizCevrimOlusturDto dto, string dovizParaBirimi,
        decimal tlTutar, CancellationToken ct = default);

    Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default);
}
