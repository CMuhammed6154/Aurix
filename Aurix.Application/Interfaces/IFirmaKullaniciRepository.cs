using System.Security.Claims;
using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>Firma DB kullanıcı veri erişimi (Dapper / tenant oturum).</summary>
public interface IFirmaKullaniciRepository
{
    Task<(IReadOnlyList<FirmaKullaniciDto> Liste, int Toplam)> ListeleAsync(
        ClaimsPrincipal kullanici,
        int limit,
        int offset,
        CancellationToken iptalToken = default);

    Task<FirmaKullaniciDto?> GetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default);

    Task RolleriDoldurAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<FirmaKullaniciDto> liste,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<(int KullaniciId, int SubeId)>> KullaniciSubeIliskileriniGetirAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> kullaniciIdleri,
        CancellationToken iptalToken = default);

    /// <summary>Tenant "Subeler" tablosundan adları dener; tablo yoksa null.</summary>
    Task<IReadOnlyDictionary<int, string>?> SubeAdlariniDeneAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default);

    Task<bool> EmailVarMiAsync(
        ClaimsPrincipal kullanici,
        string email,
        int? haricId,
        CancellationToken iptalToken = default);

    Task<int> AktifRolSayisiAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> rolIdleri,
        CancellationToken iptalToken = default);

    /// <summary>Aktif şube sayısı; "Subeler" tablosu yoksa null.</summary>
    Task<int?> AktifSubeSayisiniDeneAsync(
        ClaimsPrincipal kullanici,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default);

    Task<int> OlusturAsync(
        ClaimsPrincipal kullanici,
        string adSoyad,
        string email,
        string sifreHash,
        bool aktifMi,
        int varsayilanSubeId,
        IReadOnlyList<int> rolIdleri,
        IReadOnlyList<int> subeIdleri,
        CancellationToken iptalToken = default);

    Task GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string adSoyad,
        string email,
        bool aktifMi,
        int varsayilanSubeId,
        IReadOnlyList<int> subeIdleri,
        IReadOnlyList<int> rolIdleri,
        CancellationToken iptalToken = default);

    Task<string?> SifreHashGetirAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default);

    Task SifreHashGuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        string sifreHash,
        CancellationToken iptalToken = default);

    Task PasifYapAsync(
        ClaimsPrincipal kullanici,
        int id,
        CancellationToken iptalToken = default);
}
