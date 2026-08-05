namespace Aurix.Domain.Entities;

public class Lisans
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public int FirmaId { get; set; }
    public Guid LisansPaketiId { get; set; }
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; }

    public Firma? Firma { get; set; }
    public LisansPaketi? LisansPaketi { get; set; }
}
