namespace Aurix.Api.DTOs;

/// <summary>Standart API hata cevabı — istemciye StackTrace gitmez.</summary>
public class ApiHataCevabi
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public string Kod { get; set; } = "ERR_500";
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
    public Guid HataId { get; set; }
}

public static class HataKategorileri
{
    public const string Validation = "Validation Error";
    public const string Authorization = "Authorization Error";
    public const string NotFound = "Not Found Error";
    public const string Business = "Business Error";
    public const string System = "System Error";
}

public static class HataKodlari
{
    public const string Validation = "ERR_400";
    public const string Unauthorized = "ERR_401";
    public const string Forbidden = "ERR_403";
    public const string NotFound = "ERR_404";
    public const string Business = "ERR_BUSINESS";
    public const string System = "ERR_500";
}

public class HataLogDto
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public string? FirmaAdi { get; set; }
    public int? KullaniciId { get; set; }
    public string HataKodu { get; set; } = string.Empty;
    public string HataMesaji { get; set; } = string.Empty;
    /// <summary>Yalnızca admin detayında dolu; listede boş bırakılabilir.</summary>
    public string? StackTrace { get; set; }
    public string RequestUrl { get; set; } = string.Empty;
    public string HttpMethod { get; set; } = string.Empty;
    public string IpAdresi { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public class HataLogFiltreDto
{
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int? FirmaId { get; set; }
    public string? HataKodu { get; set; }
    public string? Durum { get; set; }
    public int Adet { get; set; } = 100;
}

public class HataLogDurumGuncelleDto
{
    public string Durum { get; set; } = string.Empty;
}
