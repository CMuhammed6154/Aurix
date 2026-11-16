using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

public interface IBankaHesapRepository : IFirmaDbRepository<BankaHesap>
{
    Task<(IReadOnlyList<BankaHesapListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        int? subeId = null,
        string? paraBirimi = null,
        bool? aktifMi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<BankaHesapDetaySatir?> GetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<BankaHesap?> GetirEntityAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<int> OlusturAsync(BankaHesap hesap, CancellationToken iptalToken = default);

    Task<bool> GuncelleAsync(BankaHesap hesap, CancellationToken iptalToken = default);

    Task<bool> IbanVarMiAsync(int firmaId, string iban, int? haricId = null, CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(int subeId, CancellationToken iptalToken = default);

    Task<(IReadOnlyList<BankaHareketListeSatir> Liste, int Toplam)> HareketleriListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        int? bankaHesapId = null,
        int? subeId = null,
        string? hareketTipi = null,
        int? cariId = null,
        string? paraBirimi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<BankaHareketDetaySatir?> HareketGetirAsync(int firmaId, int hareketId, CancellationToken iptalToken = default);

    Task<int> HareketUygulaAsync(BankaHareket hareket, CancellationToken iptalToken = default);

    Task<(int CikisHareketId, int GirisHareketId)> TransferUygulaAsync(
        BankaHareket cikis,
        BankaHareket giris,
        CancellationToken iptalToken = default);
}

public sealed class BankaHesapListeSatir
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class BankaHesapDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string BankaAdi { get; set; } = string.Empty;
    public string BankaSubeAdi { get; set; } = string.Empty;
    public string BankaSubeKodu { get; set; } = string.Empty;
    public string HesapAdi { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public string HesapNo { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Bakiye { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class BankaHareketListeSatir
{
    public int Id { get; set; }
    public int BankaHesapId { get; set; }
    public string? HesapAdi { get; set; }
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

public sealed class BankaHareketDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int BankaHesapId { get; set; }
    public string? HesapAdi { get; set; }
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
