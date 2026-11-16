namespace Aurix.Infrastructure.Tenant;

/// <summary>
/// İstek boyunca aktif tenant (firma) bilgisi.
/// Firma çözümleme JWT değil; subdomain / X-AltAlanAdi ile yapılır.
/// </summary>
public sealed class TenantContext
{
    public required int FirmaId { get; init; }
    public required string AltAlanAdi { get; init; }
    public required string VeritabaniAdi { get; init; }
    /// <summary>Çözülmüş (düz) firma DB bağlantı dizesi — yalnızca istek kapsamında.</summary>
    public required string ConnectionString { get; init; }
    public Guid FirmaGuid { get; init; }
    public string FirmaAdi { get; init; } = string.Empty;
    public bool AktifMi { get; init; }
    /// <summary>Firmanın geçerli (aktif + tarih aralığında) bir lisansı var mı.</summary>
    public bool LisansGecerliMi { get; init; }
    /// <summary>Geçerli lisansın paket modül listesi (kanonik adlar). Boş liste = kısıt yok.</summary>
    public IReadOnlyList<string> LisansModulleri { get; init; } = [];
}

public interface ITenantContextAccessor
{
    TenantContext? Current { get; set; }

    /// <summary>Tenant yoksa geçersiz işlem fırlatır.</summary>
    TenantContext Gerekli();
}

public sealed class TenantContextAccessor : ITenantContextAccessor
{
    public TenantContext? Current { get; set; }

    public TenantContext Gerekli() =>
        TenantBaglantiGuvenligi.BaglantiIcinDogrula(Current, kullanici: null);
}
