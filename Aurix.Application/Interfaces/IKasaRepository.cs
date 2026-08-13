using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface IKasaRepository : IFirmaDbRepository<Kasa>
{
    Task<(IReadOnlyList<KasaListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        int? subeId = null,
        string? paraBirimi = null,
        bool? aktifMi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<KasaDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<Kasa?> GetirEntityAsync(int firmaId, int id, CancellationToken iptalToken = default);

    /// <summary>Firma bazlı kasaları Id listesiyle tek sorguda getirir (ödeme N+1 önleme).</summary>
    Task<IReadOnlyList<Kasa>> GetirByIdsAsync(
        int firmaId,
        IReadOnlyList<int> ids,
        CancellationToken iptalToken = default);

    Task<int> OlusturAsync(Kasa kasa, CancellationToken iptalToken = default);

    Task<bool> GuncelleAsync(Kasa kasa, CancellationToken iptalToken = default);

    Task<bool> KodVarMiAsync(int firmaId, int subeId, string kasaKodu, int? haricId = null, CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default);

    Task<(IReadOnlyList<KasaHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? kasaId = null,
        int? subeId = null,
        string? hareketTipi = null,
        int? cariId = null,
        string? paraBirimi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<KasaHareketDetaySatir?> HareketGetirAsync(int firmaId, int hareketId, CancellationToken iptalToken = default);

    Task<int> HareketUygulaAsync(KasaHareket hareket, CancellationToken iptalToken = default);

    Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        KasaHareket cikis,
        KasaHareket giris,
        CancellationToken iptalToken = default);
}

public sealed class KasaListeSatir
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class KasaDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string KasaAdi { get; set; } = string.Empty;
    public string KasaKodu { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class KasaHareketListeSatir
{
    public int Id { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal OncekiBakiye { get; set; }
    public decimal SonrakiBakiye { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
}

public sealed class KasaHareketDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal OncekiBakiye { get; set; }
    public decimal SonrakiBakiye { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
