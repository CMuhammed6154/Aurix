namespace Aurix.Application.Authorization;

/// <summary>V1 varsayılan firma rolleri (seed + yönetici bypass listesi).</summary>
public static class ErpVarsayilanRoller
{
    /// <summary>İlk yönetici kullanıcısına atanır; tam yetki.</summary>
    public const string Admin = "Admin";

    /// <summary>Firma yöneticisi — tüm ERP + ayarlar.</summary>
    public const string FirmaYonetici = "FirmaYonetici";

    public const string SatisPersoneli = "SatisPersoneli";
    public const string DepoPersoneli = "DepoPersoneli";
    public const string Muhasebe = "Muhasebe";

    /// <summary>Geriye uyumlu eski rol adları (mevcut tenant'lar).</summary>
    public const string EskiYonetici = "Yönetici";
    public const string EskiFirmaSahibi = "Firma Sahibi";

    public static readonly string[] SeedRolleri =
    [
        Admin,
        FirmaYonetici,
        SatisPersoneli,
        DepoPersoneli,
        Muhasebe
    ];

    /// <summary>FirmaYoneticisi policy / FirmaYetkiGerekli bypass.</summary>
    public static readonly string[] YoneticiRolleri =
    [
        Admin,
        FirmaYonetici,
        EskiYonetici,
        EskiFirmaSahibi
    ];
}
