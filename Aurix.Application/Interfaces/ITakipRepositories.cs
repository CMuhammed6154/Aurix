using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface ICekSenetRepository
{
    Task<(IReadOnlyList<CekSenetDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? durum, string? yon, string? arama,
        DateTime? vadeBitis, int limit, int offset, CancellationToken ct = default);

    Task<CekSenetDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, CekSenetOlusturDto dto, string paraBirimi,
        CancellationToken ct = default);

    Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default);
}

public interface ISiparisEmanetRepository
{
    Task<(IReadOnlyList<SiparisEmanetDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? tur, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default);

    Task<SiparisEmanetDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, SiparisEmanetOlusturDto dto, string paraBirimi,
        CancellationToken ct = default);

    Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default);
}

public interface IStokSayimRepository
{
    Task<IReadOnlyList<StokSayimListeDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, CancellationToken ct = default);

    Task<StokSayimDetayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    /// <summary>Şubenin güncel stok bakiyesinin anlık görüntüsüyle sayım başlatır.</summary>
    Task<int> OlusturAsync(int firmaId, int subeId, int kullaniciId, DateTime tarih, string aciklama,
        CancellationToken ct = default);

    Task KalemleriGuncelleAsync(int firmaId, int sayimId, IReadOnlyList<StokSayimKalemGirisDto> kalemler,
        CancellationToken ct = default);

    Task DurumGuncelleAsync(int firmaId, int id, string durum, CancellationToken ct = default);
}
