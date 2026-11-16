namespace Aurix.Application.DTOs;

/// <summary>Dışa aktarma yazıcılarının (CSV/XLSX/PDF) bir hücreyi nasıl biçimlendireceğini belirler.</summary>
public enum RaporKolonTipi
{
    Metin,
    Tamsayi,
    Ondalik,
    Tarih,
    ParaBirimi
}

public sealed class RaporTablosuKolonu
{
    /// <summary>Satır sözlüğündeki (Satirlar) anahtar adı.</summary>
    public string Anahtar { get; init; } = string.Empty;
    public string Baslik { get; init; } = string.Empty;
    public RaporKolonTipi Tipi { get; init; } = RaporKolonTipi.Metin;
}

/// <summary>
/// Rapor verisini format bağımsız (CSV/XLSX/PDF) biçimde taşıyan genel amaçlı tablo modeli.
/// Her rapor servisi kendi DTO listesini bu modele eşler; yazıcılar bu modelden habersizce üretim yapar.
/// </summary>
public sealed class RaporTablosuDto
{
    public string Baslik { get; init; } = string.Empty;
    public string FirmaAdi { get; init; } = string.Empty;
    public DateTime OlusturmaTarihi { get; init; } = DateTime.UtcNow;
    public IReadOnlyList<string> FiltreOzetleri { get; init; } = [];
    public IReadOnlyList<RaporTablosuKolonu> Kolonlar { get; init; } = [];
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Satirlar { get; init; } = [];
}

public sealed class RaporDisaAktarmaSonucDto
{
    public byte[] Veri { get; init; } = [];
    public string IcerikTipi { get; init; } = string.Empty;
    public string DosyaAdi { get; init; } = string.Empty;
}
