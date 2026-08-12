using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

public interface IRaporRepository
{
    Task<RaporOzetDto> OzetGetirAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bugunBas,
        DateTime bugunBit,
        DateTime seriBas,
        CancellationToken ct = default);

    Task<(RaporBelgeOzetDto Ozet, IReadOnlyList<RaporBelgeSatirDto> Liste, int Toplam, IReadOnlyList<RaporGunlukSeriDto> Seri)>
        SatisRaporuAsync(
            int firmaId,
            IReadOnlyList<int> yetkiliSubeIdleri,
            DateTime bas,
            DateTime bit,
            int? subeId,
            int? cariId,
            int? kullaniciId,
            string? durum,
            string? paraBirimi,
            int limit,
            int offset,
            CancellationToken ct = default);

    Task<(RaporBelgeOzetDto Ozet, IReadOnlyList<RaporBelgeSatirDto> Liste, int Toplam, IReadOnlyList<RaporGunlukSeriDto> Seri)>
        AlisRaporuAsync(
            int firmaId,
            IReadOnlyList<int> yetkiliSubeIdleri,
            DateTime bas,
            DateTime bit,
            int? subeId,
            int? cariId,
            int? kullaniciId,
            string? durum,
            string? paraBirimi,
            int limit,
            int offset,
            CancellationToken ct = default);

    Task<(RaporKasaOzetDto Ozet, IReadOnlyList<RaporKasaHareketSatirDto> Liste, int Toplam,
            IReadOnlyList<RaporGunlukSeriDto> GirisSeri, IReadOnlyList<RaporGunlukSeriDto> CikisSeri)>
        KasaRaporuAsync(
            int firmaId,
            IReadOnlyList<int> yetkiliSubeIdleri,
            DateTime bas,
            DateTime bit,
            int? subeId,
            int? kasaId,
            string? hareketTipi,
            int? cariId,
            string? paraBirimi,
            int limit,
            int offset,
            CancellationToken ct = default);

    Task<(IReadOnlyList<RaporStokDurumSatirDto> Liste, int Toplam)> StokDurumAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? subeId,
        int? urunId,
        int limit,
        int offset,
        CancellationToken ct = default);

    Task<(IReadOnlyList<RaporStokHareketSatirDto> Liste, int Toplam)> StokHareketAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bas,
        DateTime bit,
        int? subeId,
        int? urunId,
        string? hareketTipi,
        int limit,
        int offset,
        CancellationToken ct = default);

    Task<(IReadOnlyList<RaporCariOzetSatirDto> Liste, int Toplam)> CariOzetAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bas,
        DateTime bit,
        int? subeId,
        int? cariId,
        int limit,
        int offset,
        CancellationToken ct = default);

    Task<(IReadOnlyList<RaporCariHareketSatirDto> Liste, int Toplam)> CariHareketAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bas,
        DateTime bit,
        int? subeId,
        int? cariId,
        int limit,
        int offset,
        CancellationToken ct = default);

    Task<(IReadOnlyList<RaporUrunSatirDto> Liste, int Toplam)> UrunSatisAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bas,
        DateTime bit,
        int? subeId,
        int? urunId,
        int limit,
        int offset,
        CancellationToken ct = default);

    Task<(RaporTamirOzetDto Ozet, IReadOnlyList<RaporTamirSatirDto> Liste, int Toplam)> TamirRaporuAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        DateTime bas,
        DateTime bit,
        int? subeId,
        int? cariId,
        string? durum,
        int limit,
        int offset,
        CancellationToken ct = default);
}
