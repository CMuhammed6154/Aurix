using System.Security.Cryptography;
using System.Text;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Refresh token için tek yönlü hash (SHA-256, hex).
/// Düz token yalnızca istemciye gider; DB'de TokenHash tutulur.
/// </summary>
public static class RefreshTokenHashYardimcisi
{
    public static string Hashle(string duzToken)
    {
        if (string.IsNullOrWhiteSpace(duzToken))
        {
            throw new ArgumentException("Refresh token boş olamaz.", nameof(duzToken));
        }

        var baytlar = Encoding.UTF8.GetBytes(duzToken.Trim());
        var hash = SHA256.HashData(baytlar);
        return Convert.ToHexString(hash);
    }

    public static bool EsitMi(string duzToken, string tokenHash)
    {
        if (string.IsNullOrWhiteSpace(duzToken) || string.IsNullOrWhiteSpace(tokenHash))
        {
            return false;
        }

        var hesaplanan = Hashle(duzToken);
        var a = Encoding.UTF8.GetBytes(hesaplanan);
        var b = Encoding.UTF8.GetBytes(tokenHash.Trim().ToUpperInvariant());
        if (a.Length != b.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}
