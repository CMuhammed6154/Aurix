using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>Kayıt altına alınacak konsinye kalemi (ürün gram bilgisi servis tarafından doldurulur).</summary>
public sealed record KonsinyeKalemKayit(int UrunId, decimal Miktar, decimal? BirimGram, decimal? BirimHasGram);

public interface IKonsinyeRepository
{
    Task<(IReadOnlyList<KonsinyeListeDto> Liste, int Toplam)> ListeleAsync(
        int firmaId, IReadOnlyList<int> subeIdleri, string? yon, string? durum, string? arama,
        int limit, int offset, CancellationToken ct = default);

    Task<KonsinyeDetayDto?> GetirAsync(int firmaId, int id, CancellationToken ct = default);

    Task<int> OlusturAsync(
        int firmaId, int subeId, int kullaniciId, KonsinyeOlusturDto dto,
        IReadOnlyList<KonsinyeKalemKayit> kalemler, CancellationToken ct = default);

    /// <summary>
    /// Kalemin satılan veya iade edilen miktarını artırır ve konsinye durumunu yeniden hesaplar.
    /// Kalan miktarı aşıyorsa güncelleme yapılmaz (false döner).
    /// </summary>
    Task<bool> KalemIslemUygulaAsync(
        int firmaId, int konsinyeId, int kalemId, bool iadeMi, decimal miktar, CancellationToken ct = default);

    Task IptalEtAsync(int firmaId, int id, CancellationToken ct = default);
}
