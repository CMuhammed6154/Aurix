namespace Aurix.Application.DTOs;

public class GirisYanitDto
{
    public string Token { get; set; } = string.Empty;
    /// <summary>Düz refresh token (C-19) — yalnızca girişte/yenilemede döner, saklanmaz.</summary>
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime SonKullanma { get; set; }
    public int SistemYoneticisiId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
}

public sealed class AdminRefreshIstekDto
{
    public string RefreshToken { get; set; } = string.Empty;
}
