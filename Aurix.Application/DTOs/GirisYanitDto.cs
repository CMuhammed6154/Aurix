namespace Aurix.Application.DTOs;

public class GirisYanitDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime SonKullanma { get; set; }
    public int SistemYoneticisiId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
}
