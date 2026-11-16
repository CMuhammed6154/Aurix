namespace Aurix.Application.DTOs;

/// <summary>Standart API hata cevabı — StackTrace / SQL / path / connection gitmez.</summary>
public class ApiHataCevabi
{
    public bool Basarili { get; set; }
    public Guid HataId { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public string Kod { get; set; } = "ERR_500";
}

public static class HataKategorileri
{
    public const string Validation = "Validation Error";
    public const string Authorization = "Authorization Error";
    public const string NotFound = "Not Found Error";
    public const string Business = "Business Error";
    public const string System = "System Error";
    /// <summary>Dış servis erişim hatası (örn. TCMB kur bülteni alınamadı).</summary>
    public const string DisServis = "External Service Error";
}

public static class HataKodlari
{
    /// <summary>Doğrulama / model hataları (tercihen HTTP 422).</summary>
    public const string Validation = "ERR_VALIDATION";
    public const string Unauthorized = "ERR_401";
    public const string Forbidden = "ERR_403";
    /// <summary>Yetki / izin reddi (standart 403 gövdesi).</summary>
    public const string Yetki = "ERR_YETKI";
    /// <summary>Şube bağlamı zorunlu; X-Sube-Id eksik veya geçersiz format.</summary>
    public const string SubeRequired = "ERR_SUBE_REQUIRED";
    /// <summary>Şube başka firmaya ait veya kullanıcının yetkisi yok.</summary>
    public const string SubeYetki = "ERR_SUBE_YETKI";
    /// <summary>Şube pasif.</summary>
    public const string SubePasif = "ERR_SUBE_PASIF";
    /// <summary>Tenant (alt alan) ile firma bulunamadı.</summary>
    public const string TenantNotFound = "ERR_TENANT_NOT_FOUND";
    /// <summary>Tenant firma pasif.</summary>
    public const string TenantPasif = "ERR_TENANT_PASIF";
    /// <summary>Tenant firma DB bağlantısı yok veya çözülemedi.</summary>
    public const string TenantBaglanti = "ERR_TENANT_BAGLANTI";
    /// <summary>Firma lisansı yok, süresi dolmuş veya pasif.</summary>
    public const string LisansGecersiz = "ERR_LISANS_GECERSIZ";
    /// <summary>İstenen modül firmanın lisans paketinde yok.</summary>
    public const string LisansModulYok = "ERR_LISANS_MODUL_YOK";
    /// <summary>JWT FirmaId ile çözümlenen tenant uyuşmuyor.</summary>
    public const string TenantUyusmazlik = "ERR_TENANT_UYUSMAZLIK";
    public const string NotFound = "ERR_404";
    public const string Conflict = "ERR_CONFLICT";
    /// <summary>Rate limit aşıldı (HTTP 429).</summary>
    public const string RateLimit = "ERR_RATE_LIMIT";
    public const string Business = "ERR_BUSINESS";
    public const string System = "ERR_500";
    /// <summary>Dış servis erişilemedi/geçersiz veri döndü (HTTP 502).</summary>
    public const string DisServis = "ERR_DIS_SERVIS";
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
    public int Adet { get; set; } = 20;
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public class HataLogDurumGuncelleDto
{
    public string Durum { get; set; } = string.Empty;
}
