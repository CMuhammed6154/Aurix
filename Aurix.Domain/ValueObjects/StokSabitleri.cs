using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>StokHareket.HareketTipi kalıcı değerleri.</summary>
public static class StokHareketTipleri
{
    public const string Giris = "Giris";
    public const string Cikis = "Cikis";
    public const string Devir = "Devir";
    public const string TransferGiris = "TransferGiris";
    public const string TransferCikis = "TransferCikis";

    public static readonly IReadOnlyList<string> Tum =
    [
        Giris,
        Cikis,
        Devir,
        TransferGiris,
        TransferCikis
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new DomainDogrulamaException(
                "Stok hareket tipi geçersiz. Geçerli: Giris, Cikis, Devir, TransferGiris, TransferCikis.");
        }

        return deger!.Trim();
    }

    /// <summary>Bakiye artıran tipler (giriş yönü).</summary>
    public static bool BakiyeArtirirMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        return tip is Giris or Devir or TransferGiris;
    }

    /// <summary>Bakiye azaltan tipler (çıkış yönü).</summary>
    public static bool BakiyeAzaltirMi(string hareketTipi) => !BakiyeArtirirMi(hareketTipi);
}

/// <summary>StokHareket.KaynakTipi — ileride Satis/Alis/SubeTransfer bağlanır.</summary>
public static class StokHareketKaynakTipleri
{
    public const string Manuel = "Manuel";
    public const string Satis = "Satis";
    public const string Alis = "Alis";
    public const string SubeTransfer = "SubeTransfer";
    public const string Devir = "Devir";

    public static readonly IReadOnlyList<string> Tum =
    [
        Manuel,
        Satis,
        Alis,
        SubeTransfer,
        Devir
    ];
}
