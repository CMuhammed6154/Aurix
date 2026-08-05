using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Şifre hash: PBKDF2-SHA256 (yeni). Eski tuzsuz SHA256 hex kayıtları login'de doğrulanıp yükseltilir.
/// Format: PBKDF2$v1${iterasyon}${saltBase64}${hashBase64}
/// </summary>
public static class SifreYardimcisi
{
    private const string OnEk = "PBKDF2$v1$";
    private const int Iterasyon = 100_000;
    private const int SaltBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int MinimumUzunluk = 8;

    public static string Hashle(string sifre)
    {
        ArgumentException.ThrowIfNullOrEmpty(sifre);

        var salt = RandomNumberGenerator.GetBytes(SaltBoyutu);
        var hash = Pbkdf2Uret(sifre, salt, Iterasyon);
        return $"{OnEk}{Iterasyon}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Dogrula(string sifre, string sifreHash) =>
        Dogrula(sifre, sifreHash, out _);

    /// <summary>
    /// Doğrulama. <paramref name="yenidenHashGerekli"/> true ise kayıt PBKDF2'ye yükseltilmelidir.
    /// </summary>
    public static bool Dogrula(string sifre, string sifreHash, out bool yenidenHashGerekli)
    {
        yenidenHashGerekli = false;

        if (string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(sifreHash))
        {
            return false;
        }

        var saklanan = sifreHash.Trim();

        if (saklanan.StartsWith(OnEk, StringComparison.Ordinal))
        {
            return Pbkdf2Dogrula(sifre, saklanan);
        }

        if (EskiSha256HashMi(saklanan))
        {
            var hesaplanan = Sha256Hex(sifre);
            var beklenen = saklanan.ToUpperInvariant();
            if (hesaplanan.Length != beklenen.Length)
            {
                return false;
            }

            var eslesir = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(hesaplanan),
                Encoding.UTF8.GetBytes(beklenen));

            if (eslesir)
            {
                yenidenHashGerekli = true;
            }

            return eslesir;
        }

        return false;
    }

    /// <summary>
    /// Null dönerse politika uygun; aksi halde kullanıcıya gösterilecek mesaj.
    /// </summary>
    public static string? PolitikaKontrolEt(string? sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < MinimumUzunluk)
        {
            return $"Şifre en az {MinimumUzunluk} karakter olmalıdır.";
        }

        if (!sifre.Any(char.IsUpper))
        {
            return "Şifre en az bir büyük harf içermelidir.";
        }

        if (!sifre.Any(char.IsLower))
        {
            return "Şifre en az bir küçük harf içermelidir.";
        }

        if (!sifre.Any(char.IsDigit))
        {
            return "Şifre en az bir rakam içermelidir.";
        }

        return null;
    }

    private static bool Pbkdf2Dogrula(string sifre, string saklanan)
    {
        // PBKDF2$v1${iter}${salt}${hash}
        var parcalar = saklanan.Split('$', StringSplitOptions.None);
        if (parcalar.Length != 5 ||
            !string.Equals(parcalar[0], "PBKDF2", StringComparison.Ordinal) ||
            !string.Equals(parcalar[1], "v1", StringComparison.Ordinal) ||
            !int.TryParse(parcalar[2], out var iterasyon) ||
            iterasyon < 10_000)
        {
            return false;
        }

        byte[] salt;
        byte[] beklenenHash;
        try
        {
            salt = Convert.FromBase64String(parcalar[3]);
            beklenenHash = Convert.FromBase64String(parcalar[4]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length == 0 || beklenenHash.Length == 0)
        {
            return false;
        }

        var hesaplanan = Pbkdf2Uret(sifre, salt, iterasyon);
        return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenenHash);
    }

    private static byte[] Pbkdf2Uret(string sifre, byte[] salt, int iterasyon) =>
        Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(sifre),
            salt,
            iterasyon,
            HashAlgorithmName.SHA256,
            HashBoyutu);

    private static string Sha256Hex(string sifre)
    {
        var baytlar = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
        return Convert.ToHexString(baytlar);
    }

    private static bool EskiSha256HashMi(string deger) =>
        deger.Length == 64 && Regex.IsMatch(deger, "^[0-9A-Fa-f]{64}$");
}
