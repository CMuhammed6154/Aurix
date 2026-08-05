using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Firma DB bağlantı dizelerini şifreler/çözer.
/// Anahtar kod içinde tutulmaz; Program başlangıcında Yapilandir ile yüklenir.
/// </summary>
public static class BaglantiSifrelemeYardimcisi
{
    private static string? _anahtarMetin;

    public static void Yapilandir(IConfiguration configuration)
    {
        _anahtarMetin = GizliAyarOkuyucu.BaglantiSifrelemeAnahtariAl(configuration);
    }

    public static string Sifrele(string duzMetin)
    {
        var anahtar = AnahtarAl();
        var iv = RandomNumberGenerator.GetBytes(16);
        using var aes = Aes.Create();
        aes.Key = anahtar;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var sifreleyici = aes.CreateEncryptor();
        var duzBaytlar = Encoding.UTF8.GetBytes(duzMetin);
        var sifreliBaytlar = sifreleyici.TransformFinalBlock(duzBaytlar, 0, duzBaytlar.Length);

        var sonuc = new byte[iv.Length + sifreliBaytlar.Length];
        Buffer.BlockCopy(iv, 0, sonuc, 0, iv.Length);
        Buffer.BlockCopy(sifreliBaytlar, 0, sonuc, iv.Length, sifreliBaytlar.Length);
        return Convert.ToBase64String(sonuc);
    }

    public static string Coz(string sifreliMetin)
    {
        var anahtar = AnahtarAl();
        var tumBaytlar = Convert.FromBase64String(sifreliMetin);
        if (tumBaytlar.Length < 17)
        {
            throw new InvalidOperationException("Şifreli bağlantı bilgisi geçersiz.");
        }

        var iv = tumBaytlar.AsSpan(0, 16).ToArray();
        var sifreliBaytlar = tumBaytlar.AsSpan(16).ToArray();

        using var aes = Aes.Create();
        aes.Key = anahtar;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var cozucu = aes.CreateDecryptor();
        var duzBaytlar = cozucu.TransformFinalBlock(sifreliBaytlar, 0, sifreliBaytlar.Length);
        return Encoding.UTF8.GetString(duzBaytlar);
    }

    private static byte[] AnahtarAl()
    {
        if (string.IsNullOrWhiteSpace(_anahtarMetin))
        {
            throw new InvalidOperationException(
                "Bağlantı şifreleme anahtarı yapılandırılmamış. " +
                "AURIX_DB_ENCRYPTION_KEY veya Sifreleme:BaglantiAnahtari tanımlayın.");
        }

        return SHA256.HashData(Encoding.UTF8.GetBytes(_anahtarMetin));
    }
}
