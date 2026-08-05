using Aurix.Api.FirmaDatabase;

namespace Aurix.Api.Services;

public interface IFirmaSemaOlusturmaServisi
{
    Task<int> SemayiKurAsync(
        string baglantiDizesi,
        string yoneticiAdSoyad,
        string yoneticiEmail,
        string yoneticiSifre,
        int ilkSubeId);
}

public class FirmaSemaOlusturmaServisi : IFirmaSemaOlusturmaServisi
{
    private readonly FirmaSemaOlusturucu _semaOlusturucu;

    public FirmaSemaOlusturmaServisi(FirmaSemaOlusturucu semaOlusturucu)
    {
        _semaOlusturucu = semaOlusturucu;
    }

    public async Task<int> SemayiKurAsync(
        string baglantiDizesi,
        string yoneticiAdSoyad,
        string yoneticiEmail,
        string yoneticiSifre,
        int ilkSubeId)
    {
        await _semaOlusturucu.TablolariOlusturAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanRolleriEkleAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanSayfalariEkleAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanRolSayfaYetkileriniBaglaAsync(baglantiDizesi);
        var kullaniciId = await _semaOlusturucu.IlkYoneticiOlusturAsync(
            baglantiDizesi,
            yoneticiAdSoyad,
            yoneticiEmail,
            yoneticiSifre);
        await _semaOlusturucu.KullaniciSubeyeBaglaAsync(baglantiDizesi, kullaniciId, ilkSubeId);
        return kullaniciId;
    }
}
