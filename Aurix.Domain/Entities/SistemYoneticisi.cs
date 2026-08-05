namespace Aurix.Domain.Entities;

public class SistemYoneticisi
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int BasarisizGirisSayisi { get; set; }
    public DateTime? SonBasarisizGirisTarihi { get; set; }
    public DateTime? KilitBitisTarihi { get; set; }
}
