using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface IAlisRepository : IFirmaDbRepository<Alis>
{
    Task<(IReadOnlyList<AlisListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? alisNo = null,
        int? cariId = null,
        int? subeId = null,
        string? durum = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<AlisDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<IReadOnlyList<AlisKalemSatir>> KalemleriGetirAsync(
        int firmaId, int alisId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<AlisOdemeSatir>> OdemeleriGetirAsync(
        int firmaId, int alisId, CancellationToken iptalToken = default);

    Task<int> OlusturAsync(
        Alis alis,
        IReadOnlyList<AlisKalem> kalemler,
        IReadOnlyList<AlisOdeme> odemeler,
        bool tamamla,
        CancellationToken iptalToken = default);

    Task GuncelleAsync(
        Alis alis,
        IReadOnlyList<AlisKalem> kalemler,
        IReadOnlyList<AlisOdeme> odemeler,
        CancellationToken iptalToken = default);

    Task TamamlaAsync(int firmaId, int alisId, int kullaniciId, CancellationToken iptalToken = default);

    Task IptalEtAsync(int firmaId, int alisId, int kullaniciId, CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default);
}

public sealed class AlisListeSatir
{
    public int Id { get; set; }
    public string AlisNo { get; set; } = string.Empty;
    public DateTime AlisTarihi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public string AlisTuru { get; set; } = "Normal";
    public string HurdaSahibiAdi { get; set; } = string.Empty;
}

public sealed class AlisDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string AlisNo { get; set; } = string.Empty;
    public int? CariId { get; set; }
    public string? CariAdi { get; set; }
    public DateTime AlisTarihi { get; set; }
    public decimal AraToplam { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal GenelToplam { get; set; }
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
    public string AlisTuru { get; set; } = "Normal";
    public string HurdaSahibiAdi { get; set; } = string.Empty;
    public string HurdaSahibiKimlikNo { get; set; } = string.Empty;
    public string HurdaSahibiTelefon { get; set; } = string.Empty;
}

public sealed class AlisKalemSatir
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

public sealed class AlisOdemeSatir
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
