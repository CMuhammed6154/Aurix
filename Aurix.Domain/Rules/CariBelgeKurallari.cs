using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>
/// Satış/alış belge cari etkisi — mevcut CariHareket (Borç − Alacak) standardına uygun.
/// Belge hareketi ile kasa ödeme hareketi ayrıdır; çift yazım yapılmaz.
/// </summary>
public static class CariBelgeKurallari
{
    public const string KaynakSatis = "Satis";
    public const string KaynakAlis = "Alis";

    /// <summary>Satış belgesi: müşteri borcu (Borç artar).</summary>
    public static (string HareketTipi, decimal Borc, decimal Alacak) SatisBelgeHareketi(decimal genelToplam)
    {
        var tutar = Yuvarla(genelToplam);
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Satış belge cari tutarı sıfırdan büyük olmalıdır.");
        }

        return (CariHareketTipleri.Borc, tutar, 0m);
    }

    /// <summary>Satış iptali: belge borcunu tersler (Alacak).</summary>
    public static (string HareketTipi, decimal Borc, decimal Alacak) SatisBelgeIptalHareketi(decimal genelToplam)
    {
        var tutar = Yuvarla(genelToplam);
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Satış iptal cari tutarı sıfırdan büyük olmalıdır.");
        }

        return (CariHareketTipleri.Alacak, 0m, tutar);
    }

    /// <summary>Alış belgesi: tedarikçi alacağı (Alacak artar; net bakiyeyi düşürür).</summary>
    public static (string HareketTipi, decimal Borc, decimal Alacak) AlisBelgeHareketi(decimal genelToplam)
    {
        var tutar = Yuvarla(genelToplam);
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Alış belge cari tutarı sıfırdan büyük olmalıdır.");
        }

        return (CariHareketTipleri.Alacak, 0m, tutar);
    }

    /// <summary>Alış iptali: belge alacağını tersler (Borç).</summary>
    public static (string HareketTipi, decimal Borc, decimal Alacak) AlisBelgeIptalHareketi(decimal genelToplam)
    {
        var tutar = Yuvarla(genelToplam);
        if (tutar <= 0)
        {
            throw new DomainDogrulamaException("Alış iptal cari tutarı sıfırdan büyük olmalıdır.");
        }

        return (CariHareketTipleri.Borc, tutar, 0m);
    }

    /// <summary>
    /// Net açık = belge Borç/Alacak − ödeme tahsilat/ödeme etkisi.
    /// Satış: belge Borç − tahsilat Alacak. Alış: ödeme Borç − belge Alacak (işaretli net).
    /// </summary>
    public static decimal SatisNetAcik(decimal belgeGenel, decimal odemeToplami) =>
        Yuvarla(belgeGenel) - Yuvarla(odemeToplami);

    public static decimal AlisNetAcik(decimal belgeGenel, decimal odemeToplami) =>
        Yuvarla(belgeGenel) - Yuvarla(odemeToplami);

    private static decimal Yuvarla(decimal deger) =>
        Math.Round(deger, 2, MidpointRounding.AwayFromZero);
}
