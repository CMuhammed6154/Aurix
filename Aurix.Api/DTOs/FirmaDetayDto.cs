namespace Aurix.Api.DTOs;

public class FirmaDetayDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string FirmaAdi { get; set; } = string.Empty;
    public string AltAlanAdi { get; set; } = string.Empty;
    public string VeritabaniAdi { get; set; } = string.Empty;
    public bool BaglantiBilgisiVarMi { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public List<FirmaLisansOzetDto> Lisanslar { get; set; } = new();
    public List<FirmaSubeDto> Subeler { get; set; } = new();
}

public class FirmaLisansOzetDto
{
    public int Id { get; set; }
    public string PaketAdi { get; set; } = string.Empty;
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public int MaxSubeSayisi { get; set; }
    public bool AktifMi { get; set; }
}
