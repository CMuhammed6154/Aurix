namespace Aurix.Application.DTOs;

public class GuncellemeDto
{
    public int Id { get; set; }
    public string Versiyon { get; set; } = string.Empty;
    public DateOnly YayinTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}

public class GuncellemeOlusturDto
{
    public string Versiyon { get; set; } = string.Empty;
    public DateOnly YayinTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}

public class GuncellemeGuncelleDto
{
    public string Versiyon { get; set; } = string.Empty;
    public DateOnly YayinTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
}
