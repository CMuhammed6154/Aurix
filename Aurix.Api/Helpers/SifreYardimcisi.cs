using System.Security.Cryptography;
using System.Text;

namespace Aurix.Api.Helpers;

public static class SifreYardimcisi
{
    public static string Hashle(string sifre)
    {
        var baytlar = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
        return Convert.ToHexString(baytlar);
    }

    public static bool Dogrula(string sifre, string sifreHash)
    {
        if (string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(sifreHash))
        {
            return false;
        }

        var hesaplanan = Hashle(sifre);
        var beklenen = sifreHash.Trim().ToUpperInvariant();

        if (hesaplanan.Length != beklenen.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(hesaplanan),
            Encoding.UTF8.GetBytes(beklenen));
    }
}
