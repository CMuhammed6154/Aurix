using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IPersonelHedefRepository
{
    /// <summary>Aktif kullanıcılar için dönem hedefi ve gerçekleşen satış (verilen şubeler).</summary>
    Task<IReadOnlyList<PersonelHedefDto>> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, DateTime donemBaslangic, string donem, CancellationToken ct = default);

    Task<bool> KullaniciAktifMiAsync(int kullaniciId, CancellationToken ct = default);

    Task KaydetAsync(int firmaId, string donem, PersonelHedefKaydetDto dto, CancellationToken ct = default);
}
