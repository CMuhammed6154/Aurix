namespace Aurix.Application.DTOs;

public class SistemYoneticisiDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
