using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Rapor tarih aralığı (UTC date). Mevcut ERP tarih standardı ile uyumlu.</summary>
public static class RaporKurallari
{
    public static (DateTime Baslangic, DateTime Bitis) DonemCoz(
        string? donem,
        DateTime? baslangic,
        DateTime? bitis,
        DateTime? referansUtc = null)
    {
        var refGun = (referansUtc ?? DateTime.UtcNow).Date;
        var d = string.IsNullOrWhiteSpace(donem)
            ? RaporTarihDonemleri.BuAy
            : RaporTarihDonemleri.Dogrula(donem);

        return d switch
        {
            RaporTarihDonemleri.Bugun => (refGun, refGun.AddDays(1).AddTicks(-1)),
            RaporTarihDonemleri.Dun =>
                (refGun.AddDays(-1), refGun.AddTicks(-1)),
            RaporTarihDonemleri.BuHafta => BuHafta(refGun),
            RaporTarihDonemleri.BuAy =>
                (new DateTime(refGun.Year, refGun.Month, 1, 0, 0, 0, DateTimeKind.Utc),
                    new DateTime(refGun.Year, refGun.Month, 1, 0, 0, 0, DateTimeKind.Utc)
                        .AddMonths(1).AddTicks(-1)),
            RaporTarihDonemleri.GecenAy => GecenAy(refGun),
            RaporTarihDonemleri.Ozel => OzelAralik(baslangic, bitis),
            _ => throw new DomainDogrulamaException("Rapor dönemi çözülemedi.")
        };
    }

    private static (DateTime Baslangic, DateTime Bitis) BuHafta(DateTime refGun)
    {
        // Pazartesi başlangıç (ISO)
        var fark = ((int)refGun.DayOfWeek + 6) % 7;
        var bas = refGun.AddDays(-fark);
        return (bas, bas.AddDays(7).AddTicks(-1));
    }

    private static (DateTime Baslangic, DateTime Bitis) GecenAy(DateTime refGun)
    {
        var buAy = new DateTime(refGun.Year, refGun.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var onceki = buAy.AddMonths(-1);
        return (onceki, buAy.AddTicks(-1));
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
