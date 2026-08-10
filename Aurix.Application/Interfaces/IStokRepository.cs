using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB şube bazlı stok bakiyesi.
/// Liste yetkili şube kümesiyle sınırlanır. Hareket işlemleri sonraki maddelerde.
/// </summary>
public interface IStokRepository : IFirmaDbRepository<Stok>
{
    Task<(IReadOnlyList<StokListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        int? subeId = null,
        int? urunId = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<StokDetaySatir?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    Task<Stok?> GetirEntityAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    Task<Stok?> GetirSubeUrunAsync(
        int firmaId,
        int subeId,
        int urunId,
        CancellationToken iptalToken = default);

    Task<int> OlusturAsync(Stok stok, CancellationToken iptalToken = default);

    Task<bool> GuncelleAsync(Stok stok, CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default);

    // —— Stok hareket ——

    Task<(IReadOnlyList<StokHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? urunId = null,
        int? subeId = null,
        string? hareketTipi = null,
        string? kaynakTipi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<StokHareketDetaySatir?> HareketGetirAsync(
        int firmaId,
        int hareketId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Hareket insert + stok bakiyesi güncelleme (yoksa oluştur) aynı transaction'da.
    /// </summary>
    Task<int> HareketUygulaAsync(
        StokHareket hareket,
        CancellationToken iptalToken = default);
}

public sealed class StokListeSatir
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
}

public sealed class StokDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public bool UrunAktifMi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class StokHareketListeSatir
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public sealed class StokHareketDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
