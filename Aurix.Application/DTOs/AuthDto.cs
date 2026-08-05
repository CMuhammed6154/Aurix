namespace Aurix.Application.DTOs;

public class AuthLoginIstekDto
{
    public string Email { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
}

public class AuthRefreshIstekDto
{
    public string RefreshToken { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
}

public class AuthLogoutIstekDto
{
    public string RefreshToken { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
}

public class AuthYanitDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    /// <summary>Geriye dönük uyumluluk: AccessToken ile aynı değer.</summary>
    public string Token { get; set; } = string.Empty;
    public DateTime SonKullanma { get; set; }
    public int KullaniciId { get; set; }
    public int FirmaId { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roller { get; set; } = new();
    public List<string> Yetkiler { get; set; } = new();
    public List<FirmaSubeOzetDto> Subeler { get; set; } = new();
}
