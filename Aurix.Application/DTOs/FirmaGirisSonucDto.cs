namespace Aurix.Application.DTOs;

public class FirmaGirisSonucDto
{
    public bool Basarili { get; set; }
    public FirmaGirisYanitDto? Yanit { get; set; }
    public string? HataMesaji { get; set; }
    public int? HataKodu { get; set; }
}

public static class FirmaGirisHataKodlari
{
    public const int KimlikHatali = 401;
    public const int FirmaPasif = 403;
    public const int LisansGecersiz = 403;
    public const int FirmaBulunamadi = 401;
    /// <summary>Brute-force geçici kilit (HTTP 423).</summary>
    public const int HesapKilitli = 423;
}
