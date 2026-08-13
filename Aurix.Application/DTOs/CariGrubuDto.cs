namespace Aurix.Application.DTOs;

public sealed class CariGrubuDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class CariGrubuOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
}

public sealed class CariGrubuGuncelleDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
    public bool AktifMi { get; set; } = true;
}
