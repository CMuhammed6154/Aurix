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

    public TenantContext Gerekli()
    {
        if (Current is null)
        {
            throw new InvalidOperationException(
                "Tenant bağlamı yok. İstek subdomain veya X-AltAlanAdi ile firmaya çözümlenemedi.");
        }

        return Current;
    }
}
