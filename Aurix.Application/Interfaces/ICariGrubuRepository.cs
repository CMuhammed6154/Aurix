using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface ICariGrubuRepository
{
    Task<IReadOnlyList<CariGrubu>> ListeleAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<CariGrubu?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<bool> KodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default);

    Task<bool> AdVarMiAsync(
        int firmaId,
        string ad,
        int? haricId = null,
        CancellationToken iptalToken = default);

    Task<int> EkleAsync(CariGrubu kayit, CancellationToken iptalToken = default);

    Task<bool> GuncelleAsync(CariGrubu kayit, CancellationToken iptalToken = default);

    /// <summary>Bu gruba bağlı cari var mı?</summary>
    Task<bool> KullanimVarMiAsync(int firmaId, int cariGrubuId, CancellationToken iptalToken = default);
}
