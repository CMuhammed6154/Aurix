using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IKarmaIslemRepository
{
    Task<(IReadOnlyList<KarmaIslemDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, int? cariId,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default);

    Task<KarmaIslemDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, KarmaIslemOlusturDto dto,
        IReadOnlyList<KarmaIslemSatirKayit> satirlar, CancellationToken ct = default);

    Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default);
}
