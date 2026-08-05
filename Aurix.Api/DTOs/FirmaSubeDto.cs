namespace Aurix.Api.DTOs;

public class FirmaSubeDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public int FirmaId { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
    public string SubeKodu { get; set; } = string.Empty;
    public string YetkiliKisi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public class FirmaSubeOlusturDto
{
    public int FirmaId { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
    public string SubeKodu { get; set; } = string.Empty;
    public string YetkiliKisi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
}

public class FirmaSubeGuncelleDto
{
    public string SubeAdi { get; set; } = string.Empty;
    public string SubeKodu { get; set; } = string.Empty;
    public string YetkiliKisi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public string PostaKodu { get; set; } = string.Empty;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNo { get; set; } = string.Empty;
}

public class FirmaSubeOzetDto
{
    public int SubeId { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
}
