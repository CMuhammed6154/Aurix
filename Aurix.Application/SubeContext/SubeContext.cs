using Aurix.Application.DTOs;
namespace Aurix.Application.SubeContext;

/// <summary>
/// İstek bazlı aktif şube bağlamı.
/// Servisler HttpContext yerine bu nesneyi kullanır.
/// </summary>
public sealed class SubeContext
{
    public required int FirmaId { get; init; }
    public required int KullaniciId { get; init; }
    /// <summary>Operasyonel PK (Subeler.Id / FirmaSube.Id) — ERP FK'leri için.</summary>
    public required int SubeId { get; init; }
    /// <summary>Header X-Sube-Id ile gelen Guid (Subeler.Guid).</summary>
    public required Guid SubeGuid { get; init; }
}

public interface ISubeContextAccessor
{
    SubeContext? Current { get; set; }

    /// <summary>Bağlam yoksa AurixSubeException (ERR_SUBE_REQUIRED) fırlatır.</summary>
    SubeContext Gerekli();
}

public sealed class SubeContextAccessor : ISubeContextAccessor
{
    public SubeContext? Current { get; set; }

    public SubeContext Gerekli()
    {
        if (Current is null)
        {
            throw new Exceptions.AurixSubeException(
                HataKodlari.SubeRequired,
                "Aktif şube bilgisi zorunludur. X-Sube-Id header gönderin.",
                400);
        }

        return Current;
    }
}
