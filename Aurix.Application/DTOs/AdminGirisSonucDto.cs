namespace Aurix.Application.DTOs;

/// <summary>Admin login sonucu (başarı veya kilit/hata ayrımı).</summary>
public sealed class AdminGirisSonucDto
{
    public bool Basarili { get; init; }
    public GirisYanitDto? Yanit { get; init; }
    public string? HataMesaji { get; init; }
    public bool HesapKilitliMi { get; init; }
    public DateTime? KilitBitisTarihi { get; init; }

    public static AdminGirisSonucDto Ok(GirisYanitDto yanit) => new()
    {
        Basarili = true,
        Yanit = yanit
    };

    public static AdminGirisSonucDto KimlikHatali() => new()
    {
        Basarili = false,
        HataMesaji = "E-posta veya şifre hatalı."
    };

    public static AdminGirisSonucDto Hata(string mesaj) => new()
    {
        Basarili = false,
        HataMesaji = mesaj
    };

    public static AdminGirisSonucDto Kilitli(DateTime kilitBitis, string mesaj) => new()
    {
        Basarili = false,
        HesapKilitliMi = true,
        KilitBitisTarihi = kilitBitis,
        HataMesaji = mesaj
    };
}
