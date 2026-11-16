using Aurix.Domain.ValueObjects;

namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Logo (Tiger/Go) entegrasyonu. Logo'nun herkese açık/evrensel bir bulut REST API'si yoktur —
/// entegrasyon genelde yerel kurulumdaki Logo Object Model / Logo Connect üzerinden yapılır ve
/// kurulum başına özel bağlantı bilgisi gerektirir. Bu sürümde otomatik gönderim desteklenmez;
/// hareket, sahte bir "gönderildi" sonucu üretmek yerine "Desteklenmiyor" olarak işaretlenir.
/// </summary>
public sealed class LogoSaglayiciAdaptoru : IMuhasebeSaglayiciAdaptoru
{
    public string Saglayici => MuhasebeSaglayicilari.Logo;

    public Task<MuhasebeGonderimSonucu> GonderAsync(
        MuhasebeEntegrasyonAyarCozulmus ayar,
        MuhasebeHareketVerisi veri,
        CancellationToken ct)
    {
        return Task.FromResult(MuhasebeGonderimSonucu.Desteklenmiyor(
            "Logo entegrasyonu bu sürümde otomatik gönderim desteklemiyor. " +
            "Logo Object Model / Logo Connect kurulumu firma bazlı özel yapılandırma gerektirir; " +
            "hareketi Logo'ya manuel aktarın veya özel entegrasyon talebi açın."));
    }
}
