using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>
/// Stok değerleme (ağırlıklı ortalama maliyet) ve satış brüt kâr hesaplama kuralları.
/// Yalnızca TRY tutarlarla çalışır — gram/milyem/has hesapları <see cref="KurKurallari"/> ve
/// <see cref="UrunKurallari"/>'de kalır, burada karıştırılmaz.
/// </summary>
public static class StokMaliyetKurallari
{
    public const int MaliyetHassasiyet = 2;

    public static decimal Yuvarla(decimal tutar) =>
        Math.Round(tutar, MaliyetHassasiyet, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Hareketli (moving) ağırlıklı ortalama birim maliyet. Giriş hareketlerinde mevcut bakiye
    /// ile yeni girişin ağırlıklı ortalaması alınır; bu yöntem tüm giriş hareketlerinde tutarlı
    /// şekilde uygulanır (ticket C-18 madde 8-9).
    /// </summary>
    public static decimal AgirlikliOrtalamaHesapla(
        decimal eskiMiktar,
        decimal eskiBirimMaliyet,
        decimal girisMiktar,
        decimal girisBirimMaliyeti)
    {
        if (eskiMiktar < 0)
        {
            throw new DomainDogrulamaException("Mevcut stok miktarı negatif olamaz.");
        }

        if (eskiBirimMaliyet < 0)
        {
            throw new DomainDogrulamaException("Mevcut birim maliyet negatif olamaz.");
        }

        if (girisMiktar <= 0)
        {
            throw new DomainDogrulamaException("Giriş miktarı sıfırdan büyük olmalıdır.");
        }

        if (girisBirimMaliyeti < 0)
        {
            throw new DomainDogrulamaException("Giriş birim maliyeti negatif olamaz.");
        }

        var toplamMiktar = eskiMiktar + girisMiktar;
        if (toplamMiktar <= 0)
        {
            return Yuvarla(girisBirimMaliyeti);
        }

        var toplamDeger = (eskiMiktar * eskiBirimMaliyet) + (girisMiktar * girisBirimMaliyeti);
        return Yuvarla(toplamDeger / toplamMiktar);
    }

    /// <summary>
    /// Alış kalemi maliyet bileşenlerinden (has/altın + işçilik + taş + diğer, hepsi TRY ve
    /// satır toplamı olarak) birim ve toplam maliyeti üretir.
    /// </summary>
    public static (decimal BirimMaliyet, decimal ToplamMaliyet) GirisMaliyetiHesapla(
        decimal miktar,
        decimal hasMaliyetiToplam,
        decimal iscilikMaliyetiToplam,
        decimal tasMaliyetiToplam,
        decimal digerMaliyetToplam)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Miktar sıfırdan büyük olmalıdır.");
        }

        if (hasMaliyetiToplam < 0 || iscilikMaliyetiToplam < 0 || tasMaliyetiToplam < 0 || digerMaliyetToplam < 0)
        {
            throw new DomainDogrulamaException("Maliyet bileşenleri negatif olamaz.");
        }

        var toplam = Yuvarla(hasMaliyetiToplam + iscilikMaliyetiToplam + tasMaliyetiToplam + digerMaliyetToplam);
        var birim = Yuvarla(toplam / miktar);
        return (birim, toplam);
    }

    /// <summary>Çıkış hareketinin maliyeti: hareket anındaki ağırlıklı ortalama × miktar (COGS).</summary>
    public static decimal CikisMaliyetiHesapla(decimal birimMaliyet, decimal miktar)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Miktar sıfırdan büyük olmalıdır.");
        }

        if (birimMaliyet < 0)
        {
            throw new DomainDogrulamaException("Birim maliyet negatif olamaz.");
        }

        return Yuvarla(birimMaliyet * miktar);
    }

    /// <summary>Brüt kâr = satış tutarı (KDV hariç, indirim uygulanmış) − satılan malın maliyeti.</summary>
    public static decimal BrutKarHesapla(decimal satisTutariKdvHaric, decimal maliyetTutari) =>
        Yuvarla(satisTutariKdvHaric - maliyetTutari);
}
