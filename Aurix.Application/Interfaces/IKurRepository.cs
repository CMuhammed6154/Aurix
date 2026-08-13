using Aurix.Application.DTOs;
using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface IKurRepository
{
    Task<KurSatir?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<IReadOnlyList<KurSatir>> GuncelListeleAsync(
        int firmaId,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default);

    Task<KurSatir?> GuncelGetirAsync(
        int firmaId,
        string kod,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default);

    Task<(IReadOnlyList<KurSatir> Liste, int Toplam)> GecmisListeleAsync(
        int firmaId,
        string? kurTuru,
        string? kod,
        DateTime? baslangic,
        DateTime? bitis,
        string? kaynak,
        bool? aktifMi,
        int limit,
        int offset,
        CancellationToken ct = default);

    /// <summary>
    /// Firma + KurTuru + Kod + Tarih (gün) kombinasyonu mevcut mu?
    /// </summary>
    Task<bool> AyniBusinessKeyVarMiAsync(
        int firmaId,
        string kurTuru,
        string kod,
        DateTime tarih,
        CancellationToken ct = default);

    Task<int> OlusturAsync(Kur kayit, CancellationToken ct = default);

    Task PasifeAlAsync(Kur kayit, CancellationToken ct = default);

    Task<bool> AyarVarMiAsync(int firmaId, int ayarId, CancellationToken ct = default);

    Task<decimal?> AyarMilyemGetirAsync(int firmaId, int ayarId, CancellationToken ct = default);
}
