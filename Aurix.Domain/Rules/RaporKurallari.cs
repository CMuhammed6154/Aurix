using Aurix.Domain.Exceptions;
using Aurix.Domain.Helpers;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>
/// Rapor tarih aralığı. Önceden tanımlı dönemler (Bugün/Dün/Bu Hafta/Bu Ay/Geçen Ay) Türkiye
/// takvim gününe göre hesaplanır; sonuç her zaman UTC aralığı olarak döner (DB UTC saklama
/// standardıyla uyumlu). "Özel" dönemde kullanıcının gönderdiği tarihler dönüşümsüz kullanılır.
/// </summary>
public static class RaporKurallari
{
    public static (DateTime Baslangic, DateTime Bitis) DonemCoz(
        string? donem,
        DateTime? baslangic,
        DateTime? bitis,
        DateTime? referansUtc = null)
    {
        var turkiyeBugun = ZamanDilimiYardimcisi.TurkiyeTarihi(referansUtc ?? DateTime.UtcNow);
        var d = string.IsNullOrWhiteSpace(donem)
            ? RaporTarihDonemleri.BuAy
            : RaporTarihDonemleri.Dogrula(donem);

        return d switch
        {
            RaporTarihDonemleri.Bugun => GunAraligi(turkiyeBugun, turkiyeBugun),
            RaporTarihDonemleri.Dun => GunAraligi(turkiyeBugun.AddDays(-1), turkiyeBugun.AddDays(-1)),
            RaporTarihDonemleri.BuHafta => BuHafta(turkiyeBugun),
            RaporTarihDonemleri.BuAy => BuAy(turkiyeBugun),
            RaporTarihDonemleri.GecenAy => GecenAy(turkiyeBugun),
            RaporTarihDonemleri.Ozel => OzelAralik(baslangic, bitis),
            _ => throw new DomainDogrulamaException("Rapor dönemi çözülemedi.")
        };
    }

    /// <summary>Türkiye takvim günü aralığını (bas..bit, her ikisi dahil) UTC aralığına çevirir.</summary>
    private static (DateTime Baslangic, DateTime Bitis) GunAraligi(DateTime turkiyeBasGun, DateTime turkiyeBitGun)
    {
        var bas = ZamanDilimiYardimcisi.TurkiyeGunBaslangiciUtc(turkiyeBasGun);
        var bit = ZamanDilimiYardimcisi.TurkiyeGunBaslangiciUtc(turkiyeBitGun.AddDays(1)).AddTicks(-1);
        return (bas, bit);
    }

    private static (DateTime Baslangic, DateTime Bitis) BuHafta(DateTime turkiyeBugun)
    {
        // Pazartesi başlangıç (ISO)
        var fark = ((int)turkiyeBugun.DayOfWeek + 6) % 7;
        var bas = turkiyeBugun.AddDays(-fark);
        return GunAraligi(bas, bas.AddDays(6));
    }

    private static (DateTime Baslangic, DateTime Bitis) BuAy(DateTime turkiyeBugun)
    {
        var ayBas = new DateTime(turkiyeBugun.Year, turkiyeBugun.Month, 1);
        var ayBit = ayBas.AddMonths(1).AddDays(-1);
        return GunAraligi(ayBas, ayBit);
    }

    private static (DateTime Baslangic, DateTime Bitis) GecenAy(DateTime turkiyeBugun)
    {
        var buAy = new DateTime(turkiyeBugun.Year, turkiyeBugun.Month, 1);
        var onceki = buAy.AddMonths(-1);
        return GunAraligi(onceki, buAy.AddDays(-1));
    }

    private static (DateTime Baslangic, DateTime Bitis) OzelAralik(DateTime? baslangic, DateTime? bitis)
    {
        if (baslangic is null || bitis is null)
        {
            throw new DomainDogrulamaException("Özel dönem için başlangıç ve bitiş tarihi zorunludur.");
        }

        var bas = baslangic.Value.Date;
        var bit = bitis.Value.Date.AddDays(1).AddTicks(-1);
        if (bit < bas)
        {
            throw new DomainDogrulamaException("Bitiş tarihi başlangıçtan önce olamaz.");
        }

        return (bas, bit);
    }
}
