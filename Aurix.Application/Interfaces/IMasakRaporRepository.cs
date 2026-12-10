using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IMasakRaporRepository
{
    Task<IReadOnlyList<MasakSatirDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime baslangic, DateTime bitis, decimal esik,
        CancellationToken ct = default);
}
