using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>BankaHareket.HareketTipi.</summary>
public static class BankaHareketTipleri
{
    /// <summary>Gelen havale/EFT (hesaba para girişi).</summary>
    public const string GelenHavale = "GelenHavale";
    /// <summary>Giden havale/EFT (hesaptan para çıkışı).</summary>
    public const string GidenHavale = "GidenHavale";
    /// <summary>Cari tahsilatı (bankaya giriş).</summary>
    public const string Tahsilat = "Tahsilat";
    /// <summary>Cari ödemesi (bankadan çıkış).</summary>
    public const string Odeme = "Odeme";
    public const string TransferCikisi = "TransferCikisi";
    public const string TransferGirisi = "TransferGirisi";
    public const string AcilisBakiyesi = "AcilisBakiyesi";
    public const string Duzeltme = "Duzeltme";

    public static readonly IReadOnlyList<string> Tum =
    [
        GelenHavale, GidenHavale, Tahsilat, Odeme,
        TransferCikisi, TransferGirisi, AcilisBakiyesi, Duzeltme
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException("Banka hareket tipi geçersiz.");
        }

        return deger!.Trim();
    }

    public static bool BakiyeArtirirMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        return tip is GelenHavale or Tahsilat or TransferGirisi or AcilisBakiyesi or Duzeltme;
    }

    public static bool BakiyeAzaltirMi(string hareketTipi) => !BakiyeArtirirMi(hareketTipi);

    /// <summary>Cari bağlı hareket tipleri (Tahsilat/Ödeme ailesi).</summary>
    public static bool CariBaglantiliMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        return tip is Tahsilat or Odeme;
    }
}

/// <summary>BankaHareket.KaynakTipi.</summary>
public static class BankaHareketKaynakTipleri
{
    public const string Manuel = "Manuel";
    public const string Cari = "Cari";
    public const string BankaTransfer = "BankaTransfer";
    public const string Acilis = "Acilis";
    public const string Duzeltme = "Duzeltme";

    public static readonly IReadOnlyList<string> Tum = [Manuel, Cari, BankaTransfer, Acilis, Duzeltme];
}
