using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Ürün tipi. DB VARCHAR: Taki | Kulce | Hurda | Maden | Tas | Sarf | Diger.
/// </summary>
public readonly struct UrunTipi : IEquatable<UrunTipi>
{
    public string Deger { get; }

    private UrunTipi(string deger) => Deger = deger;

    public static UrunTipi Taki { get; } = new(UrunTipleri.Taki);
    public static UrunTipi Kulce { get; } = new(UrunTipleri.Kulce);
    public static UrunTipi Hurda { get; } = new(UrunTipleri.Hurda);
    public static UrunTipi Maden { get; } = new(UrunTipleri.Maden);
    public static UrunTipi Tas { get; } = new(UrunTipleri.Tas);
    public static UrunTipi Sarf { get; } = new(UrunTipleri.Sarf);
    public static UrunTipi Diger { get; } = new(UrunTipleri.Diger);

    public bool TakiMi => Deger == UrunTipleri.Taki;
    public bool KulceMi => Deger == UrunTipleri.Kulce;
    public bool HurdaMi => Deger == UrunTipleri.Hurda;
    public bool MadenMi => Deger == UrunTipleri.Maden;
    public bool TasMi => Deger == UrunTipleri.Tas;
    public bool SarfMi => Deger == UrunTipleri.Sarf;
    public bool DigerMi => Deger == UrunTipleri.Diger;

    /// <summary>Maden / ayar / gram alanları bu tipte anlamlıdır.</summary>
    public bool MetalBilgisiUygunMu =>
        TakiMi || KulceMi || HurdaMi || MadenMi;

    /// <summary>İşçilik bu tipte kullanılabilir.</summary>
    public bool IscilikUygunMu => TakiMi || DigerMi;

    /// <summary>Ürün taş satırı bu tipte eklenebilir.</summary>
    public bool TasBilgisiUygunMu => TakiMi || TasMi || DigerMi;

    public static UrunTipi Olustur(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new DomainDogrulamaException("Ürün tipi zorunludur.");
        }

        var normalize = deger.Trim();
        if (!UrunTipleri.GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                $"Ürün tipi geçersiz: '{normalize}'. Geçerli: Taki, Kulce, Hurda, Maden, Tas, Sarf, Diger.");
        }

        return new UrunTipi(normalize);
    }

    public static bool TryParse(string? deger, out UrunTipi tip)
    {
        tip = default;
        if (string.IsNullOrWhiteSpace(deger))
        {
            return false;
        }

        var normalize = deger.Trim();
        if (!UrunTipleri.GecerliMi(normalize))
        {
            return false;
        }

        tip = new UrunTipi(normalize);
        return true;
    }

    public bool Equals(UrunTipi other) =>
        string.Equals(Deger, other.Deger, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is UrunTipi other && Equals(other);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Deger ?? string.Empty);
    public override string ToString() => Deger;

    public static bool operator ==(UrunTipi a, UrunTipi b) => a.Equals(b);
    public static bool operator !=(UrunTipi a, UrunTipi b) => !a.Equals(b);

    public static implicit operator string(UrunTipi tip) => tip.Deger;
}

/// <summary>Urun.UrunTipi kalıcı değerleri (DB VARCHAR).</summary>
public static class UrunTipleri
{
    public const string Taki = "Taki";
    public const string Kulce = "Kulce";
    public const string Hurda = "Hurda";
    public const string Maden = "Maden";
    public const string Tas = "Tas";
    public const string Sarf = "Sarf";
    public const string Diger = "Diger";

    public static readonly IReadOnlyList<string> Tum =
    [
        Taki,
        Kulce,
        Hurda,
        Maden,
        Tas,
        Sarf,
        Diger
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);
}
