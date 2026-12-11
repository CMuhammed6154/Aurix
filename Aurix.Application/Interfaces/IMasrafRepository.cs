using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IMasrafRepository
{
    Task<IReadOnlyList<MasrafKategorisiDto>> KategorileriListeleAsync(int firmaId, bool? aktifMi, CancellationToken ct = default);
    Task<MasrafKategorisiDto?> KategoriGetirAsync(int firmaId, int id, CancellationToken ct = default);
    Task<bool> KategoriKodVarMiAsync(int firmaId, string kod, int? haricId, CancellationToken ct = default);
    Task<int> KategoriOlusturAsync(int firmaId, MasrafKategorisiKaydetDto dto, CancellationToken ct = default);
    Task KategoriGuncelleAsync(int firmaId, int id, MasrafKategorisiKaydetDto dto, CancellationToken ct = default);

    Task<(IReadOnlyList<MasrafDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, int? kategoriId, string? arama,
        DateTime? baslangic, DateTime? bitis, int limit, int offset, CancellationToken ct = default);

    Task<IReadOnlyList<MasrafOzetDto>> OzetAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime? baslangic, DateTime? bitis, CancellationToken ct = default);

    Task<MasrafDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, MasrafOlusturDto dto, string paraBirimi, CancellationToken ct = default);

    Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default);
}
