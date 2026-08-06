using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;

namespace Aurix.Application.CalismaContext;

/// <summary>
/// ERP modüllerinin (Cari, Stok, Alış, Satış, Kasa) kullandığı istek çalışma bağlamı.
/// FirmaId → TenantContext; AktifSubeId → SubeContext (X-Sube-Id); KullaniciId → JWT.
/// </summary>
public sealed class FirmaCalismaContext
{
    public required int FirmaId { get; init; }
    public required int AktifSubeId { get; init; }
    public required int KullaniciId { get; init; }

    /// <summary>İsteğe bağlı; header Guid ile eşleşen şube kimliği.</summary>
    public Guid? AktifSubeGuid { get; init; }
}

public interface IFirmaCalismaContextAccessor
{
    FirmaCalismaContext? Current { get; set; }

    /// <summary>Bağlam yoksa AurixSubeException (ERP için şube zorunlu).</summary>
    FirmaCalismaContext Gerekli();
}

public sealed class FirmaCalismaContextAccessor : IFirmaCalismaContextAccessor
{
    public FirmaCalismaContext? Current { get; set; }

    public FirmaCalismaContext Gerekli()
    {
        if (Current is null)
        {
            throw new AurixSubeException(
                HataKodlari.SubeRequired,
                "ERP işlemi için firma çalışma bağlamı zorunludur (tenant + X-Sube-Id).",
                400);
        }

        return Current;
    }
}

/// <summary>Tenant + Sube doğrulanmış değerlerden çalışma bağlamı üretir.</summary>
public static class FirmaCalismaContextKurucu
{
    public static FirmaCalismaContext? Olustur(
        int? tenantFirmaId,
        int? aktifSubeId,
        int? kullaniciId,
        Guid? aktifSubeGuid = null)
    {
        if (tenantFirmaId is null or <= 0 ||
            aktifSubeId is null or <= 0 ||
            kullaniciId is null or <= 0)
        {
            return null;
        }

        if (!Domain.Rules.FirmaCalismaKurallari.CalismaBaglamiGecerliMi(
                tenantFirmaId.Value,
                aktifSubeId.Value,
                kullaniciId.Value))
        {
            return null;
        }

        return new FirmaCalismaContext
        {
            FirmaId = tenantFirmaId.Value,
            AktifSubeId = aktifSubeId.Value,
            KullaniciId = kullaniciId.Value,
            AktifSubeGuid = aktifSubeGuid
        };
    }
}
