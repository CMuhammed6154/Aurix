using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>Pozitif firma kimliği.</summary>
public readonly struct FirmaKimlik : IEquatable<FirmaKimlik>
{
    public int Deger { get; }

    public FirmaKimlik(int deger)
    {
        if (deger <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği sıfırdan büyük olmalıdır.");
        }

        Deger = deger;
    }

    public static FirmaKimlik Olustur(int deger) => new(deger);

    public bool Equals(FirmaKimlik other) => Deger == other.Deger;
    public override bool Equals(object? obj) => obj is FirmaKimlik other && Equals(other);
    public override int GetHashCode() => Deger;
    public override string ToString() => Deger.ToString();

    public static bool operator ==(FirmaKimlik a, FirmaKimlik b) => a.Equals(b);
    public static bool operator !=(FirmaKimlik a, FirmaKimlik b) => !a.Equals(b);
}

/// <summary>Pozitif şube kimliği.</summary>
public readonly struct SubeKimlik : IEquatable<SubeKimlik>
{
    public int Deger { get; }

    public SubeKimlik(int deger)
    {
        if (deger <= 0)
        {
            throw new DomainDogrulamaException("Şube kimliği sıfırdan büyük olmalıdır.");
        }

        Deger = deger;
    }

    public static SubeKimlik Olustur(int deger) => new(deger);

    public bool Equals(SubeKimlik other) => Deger == other.Deger;
    public override bool Equals(object? obj) => obj is SubeKimlik other && Equals(other);
    public override int GetHashCode() => Deger;
    public override string ToString() => Deger.ToString();

    public static bool operator ==(SubeKimlik a, SubeKimlik b) => a.Equals(b);
    public static bool operator !=(SubeKimlik a, SubeKimlik b) => !a.Equals(b);
}

/// <summary>Pozitif kullanıcı kimliği.</summary>
public readonly struct KullaniciKimlik : IEquatable<KullaniciKimlik>
{
    public int Deger { get; }

    public KullaniciKimlik(int deger)
    {
        if (deger <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği sıfırdan büyük olmalıdır.");
        }

        Deger = deger;
    }

    public static KullaniciKimlik Olustur(int deger) => new(deger);

    public bool Equals(KullaniciKimlik other) => Deger == other.Deger;
    public override bool Equals(object? obj) => obj is KullaniciKimlik other && Equals(other);
    public override int GetHashCode() => Deger;
    public override string ToString() => Deger.ToString();

    public static bool operator ==(KullaniciKimlik a, KullaniciKimlik b) => a.Equals(b);
    public static bool operator !=(KullaniciKimlik a, KullaniciKimlik b) => !a.Equals(b);
}
