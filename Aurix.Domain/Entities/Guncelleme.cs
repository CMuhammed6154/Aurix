namespace Aurix.Domain.Entities;

public class Guncelleme
{
    public int Id { get; set; }
    public string Versiyon { get; set; } = string.Empty;
    public DateOnly YayinTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}
