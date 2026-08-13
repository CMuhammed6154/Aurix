namespace Aurix.Application.DTOs;

/// <summary>TCMB / canlı kur paneli yanıtı (Firma DB'ye yazılmaz).</summary>
public sealed class KurCanliSonucDto
{
    public DateTime CekilmeZamaniUtc { get; init; }
    public string? BultenTarihi { get; init; }
    public string? BultenNo { get; init; }
    public string DovizKaynak { get; init; } = "TCMB";
    public string AltinKaynak { get; init; } = "TCMB";
    public string? Uyari { get; init; }
    public IReadOnlyList<KurCanliKalemDto> Dovizler { get; init; } = Array.Empty<KurCanliKalemDto>();
    public IReadOnlyList<KurCanliKalemDto> Altinlar { get; init; } = Array.Empty<KurCanliKalemDto>();
    public IReadOnlyList<KurCanliGecmisNoktaDto> Gecmis { get; init; } = Array.Empty<KurCanliGecmisNoktaDto>();
}

public sealed class KurCanliKalemDto
{
    public string Kod { get; init; } = string.Empty;
    public string Ad { get; init; } = string.Empty;
    /// <summary>Doviz | Altin</summary>
    public string Grup { get; init; } = "Doviz";
    public decimal? Alis { get; init; }
    public decimal? Satis { get; init; }
    public string ParaBirimi { get; init; } = "TRY";
    public string Kaynak { get; init; } = "TCMB";
    public decimal? DegisimYuzde { get; init; }
    public string? Aciklama { get; init; }
}

public sealed class KurCanliGecmisNoktaDto
{
    public string Tarih { get; init; } = string.Empty;
    public string Kod { get; init; } = string.Empty;
    public decimal Alis { get; init; }
}
