using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB şube bazlı stok bakiyesi ve stok hareketleri.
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
    /// OncekiStok / SonrakiStok hareket üzerine yazılır.
    /// </summary>
    Task<int> HareketUygulaAsync(
        StokHareket hareket,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Şube transferi: çıkış + giriş tek transaction; kilit sırası SubeId artan.
    /// </summary>
    Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        StokHareket cikisHareket,
        StokHareket girisHareket,
        CancellationToken iptalToken = default);

    Task<bool> KaynakHareketVarMiAsync(
        int firmaId,
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default);

    /// <summary>Kaynak + tip ile tek hareket (Tamir iadesi miktar/gram simetrisi).</summary>
    Task<StokHareketDetaySatir?> KaynakHareketGetirAsync(
        int firmaId,
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default);

    /// <summary>Ürünün kritik stok eşiğini ayarlar (null = eşiği kaldırır). Ürün yoksa false döner.</summary>
    Task<bool> KritikEsikGuncelleAsync(
        int firmaId,
        int urunId,
        decimal? kritikStokMiktari,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<StokListeSatir>> UrunSubeBakiyeleriAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int urunId,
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
    public decimal BirimMaliyet { get; set; }
    /// <summary>Ürün kartındaki kritik stok eşiği (null = tanımsız).</summary>
    public decimal? KritikStokMiktari { get; set; }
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
    public decimal BirimMaliyet { get; set; }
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
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? OncekiStok { get; set; }
    public decimal? SonrakiStok { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
    public decimal? HasMaliyeti { get; set; }
    public decimal? IscilikMaliyeti { get; set; }
    public decimal? TasMaliyeti { get; set; }
    public decimal? DigerMaliyet { get; set; }
    public decimal? KurDegeri { get; set; }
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
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? OncekiStok { get; set; }
    public decimal? SonrakiStok { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
    public decimal? HasMaliyeti { get; set; }
    public decimal? IscilikMaliyeti { get; set; }
    public decimal? TasMaliyeti { get; set; }
    public decimal? DigerMaliyet { get; set; }
    public decimal? KurDegeri { get; set; }
}
