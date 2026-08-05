namespace Aurix.Infrastructure.Helpers;

/// <summary>Login kilit / sayaç hesapları (DB bağımsız, test edilebilir).</summary>
public static class GirisKilitYardimcisi
{
    public static bool KilitliMi(DateTime? kilitBitisTarihi, DateTime utcSimdi)
    {
        return kilitBitisTarihi.HasValue && kilitBitisTarihi.Value > utcSimdi;
    }

    /// <summary>
    /// Başarısız giriş sonrası yeni sayaç ve (limit aşıldıysa) kilit bitiş zamanı.
    /// </summary>
    public static (int YeniSayac, DateTime? KilitBitis) BasarisizKaydet(
        int mevcutSayac,
        DateTime? mevcutKilitBitis,
        int maxBasarisiz,
        int kilitDakika,
        DateTime utcSimdi)
    {
        if (KilitliMi(mevcutKilitBitis, utcSimdi))
        {
            return (mevcutSayac, mevcutKilitBitis);
        }

        var yeniSayac = Math.Max(0, mevcutSayac) + 1;
        if (yeniSayac >= maxBasarisiz && maxBasarisiz > 0)
        {
            return (yeniSayac, utcSimdi.AddMinutes(Math.Max(1, kilitDakika)));
        }

        return (yeniSayac, null);
    }

    public static string KilitMesaji(DateTime kilitBitisTarihi, DateTime utcSimdi)
    {
        var kalan = kilitBitisTarihi - utcSimdi;
        if (kalan < TimeSpan.Zero)
        {
            kalan = TimeSpan.Zero;
        }

        var dakika = (int)Math.Ceiling(kalan.TotalMinutes);
        if (dakika < 1)
        {
            dakika = 1;
        }

        return $"Hesap geçici olarak kilitlendi. Yaklaşık {dakika} dakika sonra tekrar deneyin.";
    }
}
