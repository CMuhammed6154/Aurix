namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Şifreli alanları (ApiAnahtari/Sifre) çözülmüş ayar görünümü. Yalnızca gönderim anında
/// bellekte oluşturulur; hiçbir DTO/log/response üzerinden dışarı taşınmaz.
/// </summary>
public sealed class MuhasebeEntegrasyonAyarCozulmus
{
    public required string Saglayici { get; init; }
    public required string ApiUrl { get; init; }
    public required string KullaniciAdi { get; init; }
    public required string Sifre { get; init; }
    public required string ApiAnahtari { get; init; }
    public required string FirmaKodu { get; init; }
    public required string EkBilgi { get; init; }
}
