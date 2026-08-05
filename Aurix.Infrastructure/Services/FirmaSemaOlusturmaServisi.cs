using Aurix.Infrastructure.FirmaDatabase;

namespace Aurix.Infrastructure.Services;

public interface IFirmaSemaOlusturmaServisi
{
    Task<int> SemayiKurAsync(
        string baglantiDizesi,
        string yoneticiAdSoyad,
        string yoneticiEmail,
        string yoneticiSifre,
        int ilkSubeId,
        Guid ilkSubeGuid,
        string ilkSubeAdi,
        string ilkSubeKodu);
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
        int ilkSubeId,
        Guid ilkSubeGuid,
        string ilkSubeAdi,
        string ilkSubeKodu)
    {
        await _semaOlusturucu.TablolariOlusturAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanRolleriEkleAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanSayfalariEkleAsync(baglantiDizesi);
        await _semaOlusturucu.VarsayilanRolSayfaYetkileriniBaglaAsync(baglantiDizesi);
        // Önce operasyonel Subeler kaydı (KullaniciSube FK buna bağlı)
        await _semaOlusturucu.SubeEkleAsync(
            baglantiDizesi,
            ilkSubeId,
            ilkSubeGuid,
            ilkSubeAdi,
            ilkSubeKodu);
        var kullaniciId = await _semaOlusturucu.IlkYoneticiOlusturAsync(
            baglantiDizesi,
            yoneticiAdSoyad,
            yoneticiEmail,
            yoneticiSifre);
        await _semaOlusturucu.KullaniciSubeyeBaglaAsync(baglantiDizesi, kullaniciId, ilkSubeId);
        return kullaniciId;
    }
}
