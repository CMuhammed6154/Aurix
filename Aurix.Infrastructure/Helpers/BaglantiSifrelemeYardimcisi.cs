using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Firma DB bağlantı dizelerini şifreler/çözer (C-22).
/// Yeni format: PBKDF2 (per-kayıt rastgele salt) ile türetilmiş anahtar + AES-256-GCM
/// (doğrulanmış şifreleme — bütünlük/kurcalama tespiti dahil). "AGCM1:" önekiyle işaretlenir.
/// Eski format (SHA256 anahtar + AES-CBC, önek yok) yalnızca ÇÖZME için desteklenir; geriye
/// dönük uyumluluk içindir, yeni şifreleme hiçbir zaman eski formatı üretmez.
/// Anahtar kod içinde tutulmaz; Program başlangıcında Yapilandir ile yüklenir.
/// </summary>
public static class BaglantiSifrelemeYardimcisi
{
    private const string YeniFormatOnEki = "AGCM1:";
    private const int SaltBoyutu = 16;
    private const int NonceBoyutu = 12;
    private const int TagBoyutu = 16;
    private const int AnahtarBoyutu = 32;
    private const int Pbkdf2Iterasyon = 210_000;

    private static string? _anahtarMetin;

    public static void Yapilandir(IConfiguration configuration)
    {
        _anahtarMetin = GizliAyarOkuyucu.BaglantiSifrelemeAnahtariAl(configuration);
    }

    /// <summary>PBKDF2 ile türetilmiş anahtar ve AES-256-GCM ile şifreler (yeni format).</summary>
    public static string Sifrele(string duzMetin)
    {
        var anahtarMetin = AnahtarMetniAl();
        var salt = RandomNumberGenerator.GetBytes(SaltBoyutu);
        var nonce = RandomNumberGenerator.GetBytes(NonceBoyutu);
        var anahtar = AnahtarTuret(anahtarMetin, salt);

        var duzBaytlar = Encoding.UTF8.GetBytes(duzMetin);
        var sifreliBaytlar = new byte[duzBaytlar.Length];
        var etiket = new byte[TagBoyutu];

        try
        {
            using var gcm = new AesGcm(anahtar, TagBoyutu);
            gcm.Encrypt(nonce, duzBaytlar, sifreliBaytlar, etiket);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(anahtar);
        }

        var paket = new byte[SaltBoyutu + NonceBoyutu + TagBoyutu + sifreliBaytlar.Length];
        var ofset = 0;
        Buffer.BlockCopy(salt, 0, paket, ofset, SaltBoyutu);
        ofset += SaltBoyutu;
        Buffer.BlockCopy(nonce, 0, paket, ofset, NonceBoyutu);
        ofset += NonceBoyutu;
        Buffer.BlockCopy(etiket, 0, paket, ofset, TagBoyutu);
        ofset += TagBoyutu;
        Buffer.BlockCopy(sifreliBaytlar, 0, paket, ofset, sifreliBaytlar.Length);

        return YeniFormatOnEki + Convert.ToBase64String(paket);
    }

    /// <summary>Hem yeni (AGCM1) hem eski (ham base64/CBC) formatı çözer.</summary>
    public static string Coz(string sifreliMetin)
    {
        if (string.IsNullOrWhiteSpace(sifreliMetin))
        {
            throw new InvalidOperationException("Şifreli bağlantı bilgisi boş olamaz.");
        }

        return sifreliMetin.StartsWith(YeniFormatOnEki, StringComparison.Ordinal)
            ? YeniFormatCoz(sifreliMetin[YeniFormatOnEki.Length..])
            : EskiFormatCoz(sifreliMetin);
    }

    /// <summary>Bir değerin zaten yeni (AES-GCM) formatta olup olmadığını bildirir.</summary>
    public static bool YeniFormatMi(string? sifreliMetin) =>
        !string.IsNullOrEmpty(sifreliMetin) &&
        sifreliMetin.StartsWith(YeniFormatOnEki, StringComparison.Ordinal);

    /// <summary>
    /// Eski formatta kayıtlı bir değeri çözüp yeni formatla yeniden şifreler. Kontrollü taşıma
    /// içindir (C-22 madde 5) — hiçbir yerde otomatik/toplu olarak çağrılmaz; çağıran taraf
    /// (örn. bakım işlemi) sonucu kalıcı depoya kendisi yazar.
    /// </summary>
    public static string YenidenSifrele(string eskiSifreliMetin) => Sifrele(Coz(eskiSifreliMetin));

    private static string YeniFormatCoz(string govdeBase64)
    {
        var paket = Base64Coz(govdeBase64);

        var minimumUzunluk = SaltBoyutu + NonceBoyutu + TagBoyutu;
        if (paket.Length < minimumUzunluk)
        {
            throw new InvalidOperationException("Şifreli bağlantı bilgisi bozuk.");
        }

        var salt = paket.AsSpan(0, SaltBoyutu).ToArray();
        var nonce = paket.AsSpan(SaltBoyutu, NonceBoyutu).ToArray();
        var etiket = paket.AsSpan(SaltBoyutu + NonceBoyutu, TagBoyutu).ToArray();
        var sifreliBaytlar = paket.AsSpan(minimumUzunluk).ToArray();

        var anahtarMetin = AnahtarMetniAl();
        var anahtar = AnahtarTuret(anahtarMetin, salt);
        var duzBaytlar = new byte[sifreliBaytlar.Length];
        try
        {
            using var gcm = new AesGcm(anahtar, TagBoyutu);
            gcm.Decrypt(nonce, sifreliBaytlar, etiket, duzBaytlar);
        }
        catch (CryptographicException)
        {
            // AesGcm bütünlük doğrulaması başarısız: yanlış anahtar veya kurcalanmış veri.
            // Çözülen/şifreli içerik hiçbir şekilde loglanmaz.
            throw new InvalidOperationException(
                "Şifreli bağlantı bilgisi çözülemedi (anahtar hatalı veya veri değiştirilmiş).");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(anahtar);
        }

        return Encoding.UTF8.GetString(duzBaytlar);
    }

    private static string EskiFormatCoz(string sifreliMetin)
    {
        var tumBaytlar = Base64Coz(sifreliMetin);
        if (tumBaytlar.Length < 17)
        {
            throw new InvalidOperationException("Şifreli bağlantı bilgisi geçersiz.");
        }

        var iv = tumBaytlar.AsSpan(0, 16).ToArray();
        var sifreliBaytlar = tumBaytlar.AsSpan(16).ToArray();

        var anahtarMetin = AnahtarMetniAl();
        var anahtar = EskiAnahtarTuret(anahtarMetin);

        try
        {
            using var aes = Aes.Create();
            aes.Key = anahtar;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var cozucu = aes.CreateDecryptor();
            var duzBaytlar = cozucu.TransformFinalBlock(sifreliBaytlar, 0, sifreliBaytlar.Length);
            return Encoding.UTF8.GetString(duzBaytlar);
        }
        catch (CryptographicException)
        {
            throw new InvalidOperationException(
                "Şifreli bağlantı bilgisi çözülemedi (anahtar hatalı veya veri bozuk).");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(anahtar);
        }
    }

    private static byte[] Base64Coz(string metin)
    {
        try
        {
            return Convert.FromBase64String(metin);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Şifreli bağlantı bilgisi bozuk (base64 geçersiz).");
        }
    }

    private static byte[] AnahtarTuret(string anahtarMetin, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(anahtarMetin),
            salt,
            Pbkdf2Iterasyon,
            HashAlgorithmName.SHA256,
            AnahtarBoyutu);

    /// <summary>Yalnızca eski formatı çözebilmek için korunur — yeni şifrelemede kullanılmaz.</summary>
    private static byte[] EskiAnahtarTuret(string anahtarMetin) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(anahtarMetin));

    private static string AnahtarMetniAl()
    {
        if (string.IsNullOrWhiteSpace(_anahtarMetin))
        {
            throw new InvalidOperationException(
                "Bağlantı şifreleme anahtarı yapılandırılmamış. " +
                "AURIX_DB_ENCRYPTION_KEY veya Sifreleme:BaglantiAnahtari tanımlayın.");
        }

        return _anahtarMetin;
    }
}
