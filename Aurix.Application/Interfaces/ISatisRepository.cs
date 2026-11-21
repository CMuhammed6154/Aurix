using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface ISatisRepository : IFirmaDbRepository<Satis>
{
    Task<(IReadOnlyList<SatisListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? satisNo = null,
        int? cariId = null,
        int? subeId = null,
        string? durum = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<SatisDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<IReadOnlyList<SatisKalemSatir>> KalemleriGetirAsync(
        int firmaId, int satisId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<SatisOdemeSatir>> OdemeleriGetirAsync(
        int firmaId, int satisId, CancellationToken iptalToken = default);

    Task<int> OlusturAsync(
        Satis satis,
        IReadOnlyList<SatisKalem> kalemler,
        IReadOnlyList<SatisOdeme> odemeler,
        bool tamamla,
        CancellationToken iptalToken = default);

    Task GuncelleAsync(
        Satis satis,
        IReadOnlyList<SatisKalem> kalemler,
        IReadOnlyList<SatisOdeme> odemeler,
        CancellationToken iptalToken = default);

    Task TamamlaAsync(int firmaId, int satisId, int kullaniciId, CancellationToken iptalToken = default);

    Task IptalEtAsync(int firmaId, int satisId, int kullaniciId, CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default);
}

public sealed class SatisListeSatir
{
    public int Id { get; set; }
    public string SatisNo { get; set; } = string.Empty;
    public DateTime SatisTarihi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
}

public sealed class SatisDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string SatisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime SatisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class SatisKalemSatir
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal? KdvOrani { get; set; }
    public decimal IscilikTutari { get; set; }
    public decimal TasMaliyeti { get; set; }
    public decimal DigerMaliyet { get; set; }
    public decimal SatirToplami { get; set; }
    public int SiraNo { get; set; }
    /// <summary>Satılan malın maliyeti (COGS, TRY, C-18) — tamamlanmamış satışlarda null.</summary>
    public decimal? Maliyet { get; set; }
    public decimal? BrutKar { get; set; }

    // ---- C6: kalemin kendi hesaplama anlık görüntüsü (belge kaydedildiği andaki) ----
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Milyem { get; set; }
    public decimal? BrutGram { get; set; }
    public decimal? TasGram { get; set; }
    public decimal? FireMiktari { get; set; }
    public decimal? AltinKuru { get; set; }
    public decimal? DovizKuru { get; set; }
}

public sealed class SatisOdemeSatir
{
    public int Id { get; set; }
    public string OdemeTipi { get; set; } = string.Empty;
    public string KasaParaBirimi { get; set; } = string.Empty;
    public decimal KasaTutari { get; set; }
    public decimal? KurDegeri { get; set; }
    public int KasaId { get; set; }
    public string? KasaAdi { get; set; }
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
}
