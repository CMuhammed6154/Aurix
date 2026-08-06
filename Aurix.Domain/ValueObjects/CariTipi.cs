using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Cari tipi. DB VARCHAR: Kisi | Firma.
/// </summary>
public readonly struct CariTipi : IEquatable<CariTipi>
{
    public string Deger { get; }

    private CariTipi(string deger) => Deger = deger;

    public static CariTipi Kisi { get; } = new(CariTipleri.Kisi);
    public static CariTipi Firma { get; } = new(CariTipleri.Firma);

    public bool KisiMi => Deger == CariTipleri.Kisi;
    public bool FirmaMi => Deger == CariTipleri.Firma;

    public static CariTipi Olustur(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new DomainDogrulamaException("Cari tipi zorunludur.");
        }

        var normalize = deger.Trim();
        if (!CariTipleri.GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                $"Cari tipi geçersiz: '{normalize}'. Geçerli değerler: Kisi, Firma.");
        }

        return new CariTipi(normalize);
    }

    public static bool TryParse(string? deger, out CariTipi tip)
    {
        tip = default;
        if (string.IsNullOrWhiteSpace(deger))
        {
            return false;
        }

        var normalize = deger.Trim();
        if (!CariTipleri.GecerliMi(normalize))
        {
            return false;
        }

        tip = new CariTipi(normalize);
        return true;
    }

    public bool Equals(CariTipi other) =>
        string.Equals(Deger, other.Deger, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is CariTipi other && Equals(other);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Deger ?? string.Empty);
    public override string ToString() => Deger;

    public static bool operator ==(CariTipi a, CariTipi b) => a.Equals(b);
    public static bool operator !=(CariTipi a, CariTipi b) => !a.Equals(b);

    public static implicit operator string(CariTipi tip) => tip.Deger;
}

/// <summary>Cari.CariTipi kalıcı değerleri (DB VARCHAR).</summary>
public static class CariTipleri
{
    public const string Kisi = "Kisi";
    public const string Firma = "Firma";

    public static readonly IReadOnlyList<string> Tum = [Kisi, Firma];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);
}
