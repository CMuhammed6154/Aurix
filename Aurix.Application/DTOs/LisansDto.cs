namespace Aurix.Application.DTOs;

public class LisansDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public int FirmaId { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public Guid LisansPaketiId { get; set; }
    public string PaketAdi { get; set; } = string.Empty;
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public int MaksimumKullaniciSayisi { get; set; }
    public int MaxSubeSayisi { get; set; }
    public List<string> ModulListesi { get; set; } = new();
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
