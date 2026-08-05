using Microsoft.Extensions.Configuration;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Hassas ayarları önce ortam değişkeninden, yoksa yapılandırmadan (User Secrets) okur.
/// Değer yoksa anlaşılır hata fırlatır; appsettings içinde secret tutulmaz.
/// </summary>
public static class GizliAyarOkuyucu
{
    public const string OrtamMerkezBaglanti = "AURIX_MERKEZ_BAGLANTI";
    public const string OrtamJwtAdminSecret = "AURIX_JWT_ADMIN_SECRET";
    public const string OrtamJwtFirmaSecret = "AURIX_JWT_FIRMA_SECRET";
    public const string OrtamBaglantiSifreleme = "AURIX_DB_ENCRYPTION_KEY";

    public const string ConfigMerkezBaglanti = "BaglantiDizeleri:MerkezVeritabani";
    public const string ConfigJwtAdminSecret = "Jwt:AdminSecret";
    public const string ConfigJwtFirmaSecret = "Jwt:FirmaSecret";
    public const string ConfigBaglantiSifreleme = "Sifreleme:BaglantiAnahtari";

    public static string MerkezBaglantiAl(IConfiguration configuration) =>
        Al(
            configuration,
            ConfigMerkezBaglanti,
            OrtamMerkezBaglanti,
            """
            Merkez veritabanı bağlantı dizesi tanımlı değil.
            Development: dotnet user-secrets set "BaglantiDizeleri:MerkezVeritabani" "Host=...;Password=..."
            Production: ortam değişkeni AURIX_MERKEZ_BAGLANTI veya BaglantiDizeleri__MerkezVeritabani
            """);

    public static string JwtAdminSecretAl(IConfiguration configuration) =>
        Al(
            configuration,
            ConfigJwtAdminSecret,
            OrtamJwtAdminSecret,
            """
            JWT Admin secret tanımlı değil.
            Development: dotnet user-secrets set "Jwt:AdminSecret" "<en-az-32-karakter>"
            Production: ortam değişkeni AURIX_JWT_ADMIN_SECRET veya Jwt__AdminSecret
            """);

    public static string JwtFirmaSecretAl(IConfiguration configuration) =>
        Al(
            configuration,
            ConfigJwtFirmaSecret,
            OrtamJwtFirmaSecret,
            """
            JWT Firma (Client) secret tanımlı değil.
            Development: dotnet user-secrets set "Jwt:FirmaSecret" "<en-az-32-karakter>"
            Production: ortam değişkeni AURIX_JWT_FIRMA_SECRET veya Jwt__FirmaSecret
            """);

    public static string BaglantiSifrelemeAnahtariAl(IConfiguration configuration) =>
        Al(
            configuration,
            ConfigBaglantiSifreleme,
            OrtamBaglantiSifreleme,
            """
            Firma bağlantı şifreleme anahtarı tanımlı değil.
            Development: dotnet user-secrets set "Sifreleme:BaglantiAnahtari" "<gizli-anahtar>"
            Production: ortam değişkeni AURIX_DB_ENCRYPTION_KEY veya Sifreleme__BaglantiAnahtari
            Uyarı: Anahtar değişirse mevcut SifreliBaglantiBilgisi değerleri çözülemez.
            """);

    public static void JwtSecretUzunlugunuDogrula(string secret, string ad)
    {
        if (secret.Length < 32)
        {
            throw new InvalidOperationException(
                $"{ad} en az 32 karakter olmalıdır (HMAC-SHA256 için güvenli uzunluk).");
        }
    }

    private static string Al(
        IConfiguration configuration,
        string configAnahtari,
        string ortamDegiskeni,
        string hataMesaji)
    {
        var ortamDegeri = Environment.GetEnvironmentVariable(ortamDegiskeni);
        if (!string.IsNullOrWhiteSpace(ortamDegeri))
        {
            return ortamDegeri.Trim();
        }

        var configDegeri = configuration[configAnahtari];
        if (!string.IsNullOrWhiteSpace(configDegeri))
        {
            return configDegeri.Trim();
        }

        throw new InvalidOperationException(hataMesaji.Trim());
    }
}
