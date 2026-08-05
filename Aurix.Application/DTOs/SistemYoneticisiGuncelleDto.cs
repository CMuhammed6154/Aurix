namespace Aurix.Application.DTOs;

public class SistemYoneticisiGuncelleDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Sifre { get; set; }
    public bool AktifMi { get; set; }
}
