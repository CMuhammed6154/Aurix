namespace Aurix.Infrastructure.Muhasebe;

/// <summary>Satış/alış hareketinin muhasebe sağlayıcısına gönderilecek sağlayıcı-bağımsız görünümü.</summary>
public sealed class MuhasebeHareketVerisi
{
    public required string HareketTipi { get; init; }
    public required string HareketNo { get; init; }
    public required DateTime Tarih { get; init; }
    public required string CariAdi { get; init; }
    public required string ParaBirimi { get; init; }
    public required decimal GenelToplam { get; init; }
    public required IReadOnlyList<MuhasebeHareketKalemi> Kalemler { get; init; }
}

public sealed class MuhasebeHareketKalemi
{
    public required string UrunAdi { get; init; }
    public required decimal Miktar { get; init; }
    public required decimal BirimFiyat { get; init; }
    public required decimal SatirToplami { get; init; }
}
