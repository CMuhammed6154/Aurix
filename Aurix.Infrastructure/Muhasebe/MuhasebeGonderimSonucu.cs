using Aurix.Domain.ValueObjects;

namespace Aurix.Infrastructure.Muhasebe;

public sealed class MuhasebeGonderimSonucu
{
    /// <summary>DB VARCHAR — <see cref="MuhasebeGonderimDurumlari"/>.</summary>
    public required string Durum { get; init; }
    public string? DisKayitId { get; init; }
    public string? HataMesaji { get; init; }

    public static MuhasebeGonderimSonucu Basarili(string disKayitId) => new()
    {
        Durum = MuhasebeGonderimDurumlari.Gonderildi,
        DisKayitId = disKayitId
    };

    public static MuhasebeGonderimSonucu HataSonucu(string hataMesaji) => new()
    {
        Durum = MuhasebeGonderimDurumlari.Hata,
        HataMesaji = hataMesaji
    };

    public static MuhasebeGonderimSonucu Desteklenmiyor(string mesaj) => new()
    {
        Durum = MuhasebeGonderimDurumlari.Desteklenmiyor,
        HataMesaji = mesaj
    };
}
