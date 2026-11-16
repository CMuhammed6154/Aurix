namespace Aurix.Domain.Helpers;

/// <summary>
/// UTC ↔ Türkiye saat dilimi (Europe/Istanbul, DST yok, sabit UTC+03:00) dönüşümleri için
/// merkezi, tek nokta. Uygulama veritabanında her zaman UTC saklar; kullanıcıya gösterim veya
/// "bugün/bu ay" gibi takvim günü hesapları gerektiğinde bu sınıf kullanılır.
/// </summary>
public static class ZamanDilimiYardimcisi
{
    public static readonly TimeZoneInfo TurkiyeSaatDilimi = BulTurkiyeSaatDilimi();

    private static TimeZoneInfo BulTurkiyeSaatDilimi()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
        }
    }

    /// <summary>Bir UTC anının Türkiye'de karşılık geldiği takvim gününü (saat bilgisi olmadan) döner.</summary>
    public static DateTime TurkiyeTarihi(DateTime utcAn)
    {
        var utc = DateTime.SpecifyKind(utcAn, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, TurkiyeSaatDilimi).Date;
    }

    /// <summary>Verilen Türkiye takvim gününün saat 00:00'ının (TR saatiyle) karşılık geldiği UTC anını döner.</summary>
    public static DateTime TurkiyeGunBaslangiciUtc(DateTime turkiyeTarihi)
    {
        var yerelGunBaslangici = DateTime.SpecifyKind(turkiyeTarihi.Date, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(yerelGunBaslangici, TurkiyeSaatDilimi);
    }

    /// <summary>Bir UTC anını Türkiye yerel saatine (gösterim amaçlı) çevirir.</summary>
    public static DateTime UtcdenTurkiyeyeCevir(DateTime utcAn)
    {
        var utc = DateTime.SpecifyKind(utcAn, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, TurkiyeSaatDilimi);
    }
}
