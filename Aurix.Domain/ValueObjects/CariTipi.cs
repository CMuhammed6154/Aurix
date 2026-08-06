using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Cari tipi değer nesnesi. DB'de VARCHAR olarak saklanır: Musteri | Tedarikci | HerIkisi.
/// </summary>
public readonly struct CariTipi : IEquatable<CariTipi>
{
    public string Deger { get; }

    private CariTipi(string deger) => Deger = deger;

    public static CariTipi Musteri { get; } = new(CariTipleri.Musteri);
    public static CariTipi Tedarikci { get; } = new(CariTipleri.Tedarikci);
    public static CariTipi HerIkisi { get; } = new(CariTipleri.HerIkisi);

    public bool MusteriIslemineUygunMu =>
        Deger is CariTipleri.Musteri or CariTipleri.HerIkisi;

    public bool TedarikciIslemineUygunMu =>
        Deger is CariTipleri.Tedarikci or CariTipleri.HerIkisi;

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
                $"Cari tipi geçersiz: '{normalize}'. Geçerli değerler: Musteri, Tedarikci, HerIkisi.");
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
    public const string Musteri = "Musteri";
    public const string Tedarikci = "Tedarikci";
    public const string HerIkisi = "HerIkisi";

    public static readonly IReadOnlyList<string> Tum =
    [
        Musteri,
        Tedarikci,
        HerIkisi
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);
}
