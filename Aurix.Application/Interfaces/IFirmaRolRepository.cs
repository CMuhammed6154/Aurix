using System.Security.Claims;
using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>Firma DB rol ve sayfa yetkisi veri erişimi (Dapper / tenant oturum).</summary>
public interface IFirmaRolRepository
{
    Task<(IReadOnlyList<FirmaRolDto> Liste, int Toplam)> ListeleAsync(
        ClaimsPrincipal kullanici,
        int limit,
        int offset,
        CancellationToken iptalToken = default);

    Task<FirmaRolDto?> GetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default);

    Task<bool> RolAdiVarMiAsync(
        ClaimsPrincipal kullanici,
        string rolAdi,
        int? haricId,
        CancellationToken iptalToken = default);

    Task<int> OlusturAsync(
        ClaimsPrincipal kullanici,
        string rolAdi,
        string aciklama,
        bool aktifMi,
        CancellationToken iptalToken = default);

    Task GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string rolAdi,
        string aciklama,
        bool aktifMi,
        CancellationToken iptalToken = default);

    Task SilAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        CancellationToken iptalToken = default);

    Task<int> AktifSayfaSayisiAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> sayfaIdleri,
        CancellationToken iptalToken = default);

    Task RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        IReadOnlyList<FirmaRolSayfaYetkiKalemDto> kalemler,
        CancellationToken iptalToken = default);
}
