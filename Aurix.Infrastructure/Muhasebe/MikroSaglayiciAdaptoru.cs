using Aurix.Domain.ValueObjects;

namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Mikro (ETA/Run) entegrasyonu. Mikro'nun herkese açık/evrensel bir bulut REST API'si yoktur —
/// entegrasyon genelde yerel SQL/ETA bağlantısı veya kurulum başına özel bir web servisi
/// üzerinden yapılır. Bu sürümde otomatik gönderim desteklenmez; hareket, sahte bir "gönderildi"
/// sonucu üretmek yerine "Desteklenmiyor" olarak işaretlenir.
/// </summary>
public sealed class MikroSaglayiciAdaptoru : IMuhasebeSaglayiciAdaptoru
{
    public string Saglayici => MuhasebeSaglayicilari.Mikro;

    public Task<MuhasebeGonderimSonucu> GonderAsync(
        MuhasebeEntegrasyonAyarCozulmus ayar,
        MuhasebeHareketVerisi veri,
        CancellationToken ct)
    {
        return Task.FromResult(MuhasebeGonderimSonucu.Desteklenmiyor(
            "Mikro entegrasyonu bu sürümde otomatik gönderim desteklemiyor. " +
            "Mikro ETA SQL / kurulum bazlı web servisi firma bazlı özel yapılandırma gerektirir; " +
            "hareketi Mikro'ya manuel aktarın veya özel entegrasyon talebi açın."));
    }
}
