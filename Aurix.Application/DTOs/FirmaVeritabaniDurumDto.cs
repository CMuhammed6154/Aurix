namespace Aurix.Application.DTOs;

/// <summary>Firma tenant DB migration / sync durumu (Admin detay hazırlığı).</summary>
public class FirmaVeritabaniDurumDto
{
    public int FirmaId { get; set; }
    public string VeritabaniAdi { get; set; } = string.Empty;
    public bool BaglantiVarMi { get; set; }
    /// <summary>Başarılı uygulanan en yüksek migration versiyonu (yoksa null).</summary>
    public int? DatabaseVersiyon { get; set; }
    public string? SonMigration { get; set; }
    /// <summary>Guncel | EksikMigrationVar | BaglantiYok | Hata</summary>
    public string MigrationDurumu { get; set; } = FirmaMigrationDurumlari.BaglantiYok;
    public int BekleyenMigrationSayisi { get; set; }
    public List<string> BekleyenMigrationlar { get; set; } = new();
    public string? HataMesaji { get; set; }
    public FirmaSubeSyncDurumDto SubeSync { get; set; } = new();
}

public static class FirmaMigrationDurumlari
{
    public const string Guncel = "Guncel";
    public const string EksikMigrationVar = "EksikMigrationVar";
    public const string BaglantiYok = "BaglantiYok";
    public const string Hata = "Hata";
}

public class FirmaSubeSyncDurumDto
{
    /// <summary>Eslesik | DriftVar | KontrolEdilemedi</summary>
    public string Durum { get; set; } = FirmaSubeSyncDurumlari.KontrolEdilemedi;
    public int MerkezSubeSayisi { get; set; }
    public int FirmaSubeSayisi { get; set; }
    public List<int> EksikSubeIdleri { get; set; } = new();
    public List<int> FazlaSubeIdleri { get; set; } = new();
    public List<FirmaSubeIdUyumsuzlukDto> IdUyumsuzluklari { get; set; } = new();
    public string? HataMesaji { get; set; }
}

public static class FirmaSubeSyncDurumlari
{
    public const string Eslesik = "Eslesik";
    public const string DriftVar = "DriftVar";
    public const string KontrolEdilemedi = "KontrolEdilemedi";
}

public class FirmaSubeIdUyumsuzlukDto
{
    public int SubeId { get; set; }
    public Guid? MerkezGuid { get; set; }
    public Guid? FirmaGuid { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public class FirmaMigrasyonUygulaSonucDto
{
    public int FirmaId { get; set; }
    public bool Basarili { get; set; }
    public int UygulananSayisi { get; set; }
    public int? DatabaseVersiyon { get; set; }
    public string? SonMigration { get; set; }
    public string? HataMesaji { get; set; }
    public List<string> Uygulananlar { get; set; } = new();
}
