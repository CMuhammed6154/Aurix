namespace Aurix.Infrastructure.Muhasebe;

/// <summary>Bir muhasebe sağlayıcısına (Logo/Mikro/Paraşüt) hareket gönderme adaptörü.</summary>
public interface IMuhasebeSaglayiciAdaptoru
{
    /// <summary>DB VARCHAR — <see cref="Aurix.Domain.ValueObjects.MuhasebeSaglayicilari"/>.</summary>
    string Saglayici { get; }

    Task<MuhasebeGonderimSonucu> GonderAsync(
        MuhasebeEntegrasyonAyarCozulmus ayar,
        MuhasebeHareketVerisi veri,
        CancellationToken ct);
}

public interface IMuhasebeSaglayiciAdaptoruFabrikasi
{
    IMuhasebeSaglayiciAdaptoru Al(string saglayici);
}

public sealed class MuhasebeSaglayiciAdaptoruFabrikasi : IMuhasebeSaglayiciAdaptoruFabrikasi
{
    private readonly IEnumerable<IMuhasebeSaglayiciAdaptoru> _adaptorler;

    public MuhasebeSaglayiciAdaptoruFabrikasi(IEnumerable<IMuhasebeSaglayiciAdaptoru> adaptorler)
    {
        _adaptorler = adaptorler;
    }

    public IMuhasebeSaglayiciAdaptoru Al(string saglayici) =>
        _adaptorler.FirstOrDefault(a => a.Saglayici == saglayici)
        ?? throw new InvalidOperationException($"'{saglayici}' için entegrasyon adaptörü bulunamadı.");
}
