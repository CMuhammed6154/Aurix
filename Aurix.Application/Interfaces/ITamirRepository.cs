using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB Tamir / Servis veri erişimi.
/// Operasyonel kayıt: FirmaId + SubeId. Liste yetkili şube kümesiyle sınırlanır.
/// </summary>
public interface ITamirRepository : IFirmaDbRepository<Tamir>
{
    Task<(IReadOnlyList<TamirListeSatir> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        IReadOnlyList<int> yetkiliSubeIdleri,
        string? arama = null,
        string? durum = null,
        int? subeId = null,
        int? cariId = null,
        DateTime? kabulBaslangic = null,
        DateTime? kabulBitis = null,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    Task<TamirDetaySatir?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    Task<Tamir?> GetirEntityAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    Task<string> SonrakiTamirNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default);

    Task<int> OlusturAsync(
        Tamir tamir,
        CancellationToken iptalToken = default);

    Task<bool> GuncelleAsync(
        Tamir tamir,
        CancellationToken iptalToken = default);

    Task<bool> SubeVarMiAsync(
        int subeId,
        CancellationToken iptalToken = default);
}

/// <summary>Liste satırı (Cari / Ürün / Şube adları join ile).</summary>
public sealed class TamirListeSatir
{
    public int Id { get; set; }
    public string TamirNo { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public DateTime KabulTarihi { get; set; }
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string Durum { get; set; } = string.Empty;
}

/// <summary>Detay satırı (ilişkili görüntüleme alanları dahil).</summary>
public sealed class TamirDetaySatir
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string TamirNo { get; set; } = string.Empty;
    public int CariId { get; set; }
    public string? CariAdi { get; set; }
    public string? CariKodu { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public string? UrunTipi { get; set; }
    public string? MadenAdi { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? Gram { get; set; }
    public DateTime KabulTarihi { get; set; }
    public string TeslimAlmaAciklamasi { get; set; } = string.Empty;
    public string YapilacakIslem { get; set; } = string.Empty;
    public DateTime? TahminiTeslimTarihi { get; set; }
    public decimal? Maliyet { get; set; }
    public decimal? MusteriFiyati { get; set; }
    public string Durum { get; set; } = string.Empty;
    public DateTime? TeslimTarihi { get; set; }
    public string TeslimAciklamasi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}
