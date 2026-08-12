using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>Kasa.ParaBirimi kalıcı değerleri.</summary>
public static class KasaParaBirimleri
{
    public const string Try = "TRY";
    public const string Usd = "USD";
    public const string Eur = "EUR";

    public static readonly IReadOnlyList<string> Tum = [Try, Usd, Eur];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Para birimi geçersiz. Geçerli: TRY, USD, EUR.");
        }

        return deger!.Trim().ToUpperInvariant();
    }
}

/// <summary>KasaHareket.HareketTipi.</summary>
public static class KasaHareketTipleri
{
    public const string Tahsilat = "Tahsilat";
    public const string Odeme = "Odeme";
    public const string KasaGirisi = "KasaGirisi";
    public const string KasaCikisi = "KasaCikisi";
    public const string TransferCikisi = "TransferCikisi";
    public const string TransferGirisi = "TransferGirisi";
    public const string IadeTahsilat = "IadeTahsilat";
    public const string IadeOdeme = "IadeOdeme";
    public const string AcilisBakiyesi = "AcilisBakiyesi";
    public const string Duzeltme = "Duzeltme";

    public static readonly IReadOnlyList<string> Tum =
    [
        Tahsilat, Odeme, KasaGirisi, KasaCikisi,
        TransferCikisi, TransferGirisi,
        IadeTahsilat, IadeOdeme, AcilisBakiyesi, Duzeltme
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Kasa hareket tipi geçersiz.");
        }

        return deger!.Trim();
    }

    public static bool BakiyeArtirirMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        // İadeTahsilat: tahsilat iadesi → kasadan çıkış; İadeÖdeme: ödeme iadesi → kasaya giriş
        return tip is Tahsilat or KasaGirisi or TransferGirisi or IadeOdeme
            or AcilisBakiyesi or Duzeltme;
    }

    public static bool BakiyeAzaltirMi(string hareketTipi) => !BakiyeArtirirMi(hareketTipi);

    /// <summary>Cari bağlı hareket tipleri (Tahsilat/Ödeme ailesi).</summary>
    public static bool CariBaglantiliMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        return tip is Tahsilat or Odeme or IadeTahsilat or IadeOdeme;
    }
}

/// <summary>KasaHareket.KaynakTipi — Satış/Alış ileride bağlanır.</summary>
public static class KasaHareketKaynakTipleri
{
    public const string Manuel = "Manuel";
    public const string Cari = "Cari";
    public const string KasaTransfer = "KasaTransfer";
    public const string Satis = "Satis";
    public const string Alis = "Alis";
    public const string Acilis = "Acilis";
    public const string Duzeltme = "Duzeltme";

    public static readonly IReadOnlyList<string> Tum =
    [
        Manuel, Cari, KasaTransfer, Satis, Alis, Acilis, Duzeltme
    ];
}
