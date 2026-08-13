namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma JWT YetkiSurumu okuma / artırma (stale yetki-şube engeli).
/// </summary>
public interface IFirmaJwtGuvenlikServisi
{
    /// <summary>AktifMi + YetkiSurumu (kısa bellek önbelleği). Kullanıcı yoksa null.</summary>
    Task<(bool AktifMi, int YetkiSurumu)?> GuvenlikDurumuGetirAsync(
        int kullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>Tek kullanıcının YetkiSurumu artırılır; refresh token'lar iptal edilir.</summary>
    Task YetkiSurumuArtirAsync(
        int kullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>Role bağlı tüm kullanıcıların sürümü artırılır; refresh'leri iptal edilir.</summary>
    Task YetkiSurumuArtirRolIcinAsync(
        int rolId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Logout / tenant-dışı bağlantıda önbellek anahtarını temizler
    /// (YetkiSurumu DB güncellemesi sonrası stale cache engeli).
    /// </summary>
    void GuvenlikOnbellegiTemizle(int firmaId, int kullaniciId);
}
