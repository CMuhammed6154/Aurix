using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>StokHareket.HareketTipi kalıcı değerleri.</summary>
public static class StokHareketTipleri
{
    public const string ManuelGiris = "ManuelGiris";
    public const string ManuelCikis = "ManuelCikis";
    public const string AlisGirisi = "AlisGirisi";
    public const string SatisCikisi = "SatisCikisi";
    public const string TransferGirisi = "TransferGirisi";
    public const string TransferCikisi = "TransferCikisi";
    public const string IadeGirisi = "IadeGirisi";
    public const string IadeCikisi = "IadeCikisi";
    public const string TamirGirisi = "TamirGirisi";
    public const string TamirCikisi = "TamirCikisi";
    public const string KonsinyeGirisi = "KonsinyeGirisi";
    public const string KonsinyeCikisi = "KonsinyeCikisi";
    public const string Devir = "Devir";

    /// <summary>Geriye uyumluluk — eski kayıtlar.</summary>
    public const string Giris = "Giris";
    public const string Cikis = "Cikis";
    public const string TransferGiris = "TransferGiris";
    public const string TransferCikis = "TransferCikis";

    public static readonly IReadOnlyList<string> Tum =
    [
        ManuelGiris,
        ManuelCikis,
        AlisGirisi,
        SatisCikisi,
        TransferGirisi,
        TransferCikisi,
        IadeGirisi,
        IadeCikisi,
        TamirGirisi,
        TamirCikisi,
        KonsinyeGirisi,
        KonsinyeCikisi,
        Devir,
        Giris,
        Cikis,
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
                "Stok hareket tipi geçersiz.");
        }

        return deger!.Trim();
    }

    /// <summary>Bakiye artıran tipler (giriş yönü).</summary>
    public static bool BakiyeArtirirMi(string hareketTipi)
    {
        var tip = Dogrula(hareketTipi);
        return tip is ManuelGiris or AlisGirisi or TransferGirisi or IadeGirisi
            or TamirGirisi or KonsinyeGirisi or Devir or Giris or TransferGiris;
    }

    /// <summary>Bakiye azaltan tipler (çıkış yönü).</summary>
    public static bool BakiyeAzaltirMi(string hareketTipi) => !BakiyeArtirirMi(hareketTipi);
}

/// <summary>StokHareket.KaynakTipi — belge / modül bağlantısı.</summary>
public static class StokHareketKaynakTipleri
{
    public const string Manuel = "Manuel";
    public const string Satis = "Satis";
    public const string Alis = "Alis";
    public const string SubeTransfer = "SubeTransfer";
    public const string Devir = "Devir";
    public const string Tamir = "Tamir";
    public const string Iade = "Iade";
    public const string Konsinye = "Konsinye";

    public static readonly IReadOnlyList<string> Tum =
    [
        Manuel,
        Satis,
        Alis,
        SubeTransfer,
        Devir,
        Tamir,
        Iade,
        Konsinye
    ];
}
