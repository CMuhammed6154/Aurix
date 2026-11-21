using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>Firma DB fiyat listesi + fiyat listesi ürün özel fiyatı veri erişimi (C7).</summary>
public interface IFiyatListesiRepository
{
    Task<IReadOnlyList<FiyatListesi>> ListeleAsync(
        int firmaId, bool? aktifMi = null, CancellationToken ct = default);

    Task<FiyatListesi?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    /// <summary>Firmanın varsayılan (VarsayilanMi=true) fiyat listesi; yoksa null.</summary>
    Task<FiyatListesi?> VarsayilanGetirAsync(int firmaId, CancellationToken ct = default);

    /// <summary>Şubeye atanmış varsayılan fiyat listesi Id'si ("Subeler".VarsayilanFiyatListesiId) — C7 §4.</summary>
    Task<int?> SubeFiyatListesiIdGetirAsync(int firmaId, int subeId, CancellationToken ct = default);

    /// <summary>Aynı firma içinde (büyük/küçük harf duyarsız) mükerrer ad var mı?</summary>
    Task<bool> AdVarMiAsync(int firmaId, string ad, int? haricId = null, CancellationToken ct = default);

    Task<int> OlusturAsync(FiyatListesi fiyatListesi, CancellationToken ct = default);

    /// <summary>VarsayilanMi true ise firmadaki diğer listelerin varsayılanlığını temizler.</summary>
    Task<bool> GuncelleAsync(FiyatListesi fiyatListesi, CancellationToken ct = default);

    // —— Fiyat listesi ürün özel fiyatı ——

    Task<IReadOnlyList<FiyatListesiUrun>> UrunleriGetirAsync(
        int firmaId, int fiyatListesiId, CancellationToken ct = default);

    Task<FiyatListesiUrun?> UrunOzelGetirAsync(
        int firmaId, int fiyatListesiId, int urunId, CancellationToken ct = default);

    Task<FiyatListesiUrun?> GetirUrunKaydiAsync(int firmaId, int id, CancellationToken ct = default);

    Task<bool> UrunKaydiVarMiAsync(
        int firmaId, int fiyatListesiId, int urunId, int? haricId = null, CancellationToken ct = default);

    Task<int> UrunOlusturAsync(FiyatListesiUrun kayit, CancellationToken ct = default);

    Task<bool> UrunGuncelleAsync(FiyatListesiUrun kayit, CancellationToken ct = default);
}
