using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

/// <summary>Ürün yönetim iş akışı (FirmaCalismaContext + IUrunRepository).</summary>
public interface IUrunYonetimServisi
{
    Task<SayfalamaYanit<UrunListeDto>> ListeleAsync(
        UrunFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<UrunDetayDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<UrunDto> OlusturAsync(UrunOlusturDto dto, CancellationToken iptalToken = default);

    Task<UrunDto> GuncelleAsync(int id, UrunGuncelleDto dto, CancellationToken iptalToken = default);

    /// <summary>Fiziksel silme yok; AktifMi = false.</summary>
    Task<UrunDto> PasifYapAsync(int id, CancellationToken iptalToken = default);

    Task<UrunDto> AktifPasifAyarlaAsync(int id, bool aktifMi, CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünü siler. Stok/hareket bağlanınca engellenecektir.
    /// </summary>
    Task SilAsync(int id, CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunBarkodDto>> BarkodListeleAsync(int urunId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunBarkodDto>> BarkodlariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunBarkodOlusturDto> barkodlar,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunTasDto>> TasListeleAsync(int urunId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunTasDto>> TaslariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunTasOlusturDto> taslar,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunBilesenDto>> BilesenListeleAsync(int urunId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunBilesenDto>> BilesenleriKaydetAsync(
        int urunId,
        IReadOnlyList<UrunBilesenOlusturDto> bilesenler,
        CancellationToken iptalToken = default);

    /// <summary>Bir ana ürüne bağlı varyantları listeler (C9).</summary>
    Task<IReadOnlyList<UrunListeDto>> VaryantListeleAsync(int anaUrunId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunSertifikaDto>> SertifikaListeleAsync(
        int urunId,
        bool? aktifMi = null,
        CancellationToken iptalToken = default);

    Task<UrunSertifikaDto?> SertifikaGetirAsync(
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default);

    Task<UrunSertifikaDto> SertifikaEkleAsync(
        int urunId,
        UrunSertifikaOlusturDto dto,
        CancellationToken iptalToken = default);

    Task<UrunSertifikaDto> SertifikaGuncelleAsync(
        int urunId,
        int sertifikaId,
        UrunSertifikaGuncelleDto dto,
        CancellationToken iptalToken = default);

    Task<UrunSertifikaDto> SertifikaPasifYapAsync(
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunSertifikaDto>> SertifikalariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunSertifikaOlusturDto> sertifikalar,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunGrubuDto>> GruplariListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<UrunGrubuDto> GrupOlusturAsync(UrunGrubuOlusturDto dto, CancellationToken iptalToken = default);

    Task<UrunGrubuDto> GrupGuncelleAsync(
        int id,
        UrunGrubuGuncelleDto dto,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<MadenDto>> MadenleriListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<AyarDto>> AyarlariListeleAsync(
        int? madenId = null,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<AyarDto> AyarOlusturAsync(AyarOlusturDto dto, CancellationToken iptalToken = default);

    Task<AyarDto> AyarGuncelleAsync(int id, AyarGuncelleDto dto, CancellationToken iptalToken = default);

    Task<IReadOnlyList<BirimDto>> BirimleriListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<MarkaDto>> MarkalariListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<MarkaDto> MarkaOlusturAsync(MarkaOlusturDto dto, CancellationToken iptalToken = default);

    Task<MarkaDto> MarkaGuncelleAsync(int id, MarkaGuncelleDto dto, CancellationToken iptalToken = default);

    Task<IReadOnlyList<TasTanimDto>> TasTurleriniListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);
}
