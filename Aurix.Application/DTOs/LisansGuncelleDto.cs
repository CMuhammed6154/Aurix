namespace Aurix.Application.DTOs;

public class LisansGuncelleDto
{
    public int FirmaId { get; set; }
    public Guid LisansPaketiId { get; set; }
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public bool AktifMi { get; set; }
}
