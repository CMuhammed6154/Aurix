using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>
/// ERP çalışma bağlamı iş kuralları (Firma / Şube / Kullanıcı).
/// Cari, Stok, Alış, Satış, Kasa modülleri bu kurallara uyar.
/// </summary>
public static class FirmaCalismaKurallari
{
    /// <summary>Tenant firması ile şube kaydının firması aynı olmalıdır.</summary>
    public static bool FirmaSubeUyumuVarMi(int tenantFirmaId, int subeFirmaId) =>
        tenantFirmaId > 0 && subeFirmaId > 0 && tenantFirmaId == subeFirmaId;

    /// <summary>Şube aktif ve kullanıcının yetkili şube listesinde olmalıdır.</summary>
    public static bool AktifSubedeIslemYapabilirMi(
        bool subeAktifMi,
        int subeId,
        IReadOnlyCollection<int> yetkiliSubeIdleri)
    {
        if (!subeAktifMi || subeId <= 0 || yetkiliSubeIdleri is null || yetkiliSubeIdleri.Count == 0)
        {
            return false;
        }

        return yetkiliSubeIdleri.Contains(subeId);
    }

    /// <summary>ERP işlemleri için üçlü kimlik (firma, şube, kullanıcı) dolu olmalıdır.</summary>
    public static bool CalismaBaglamiGecerliMi(int firmaId, int aktifSubeId, int kullaniciId) =>
        firmaId > 0 && aktifSubeId > 0 && kullaniciId > 0;

    /// <summary>Geçersiz çalışma bağlamında DomainKuralIhlaliException fırlatır.</summary>
    public static void CalismaBaglamiDogrula(int firmaId, int aktifSubeId, int kullaniciId)
    {
        if (CalismaBaglamiGecerliMi(firmaId, aktifSubeId, kullaniciId))
        {
            return;
        }

        throw new DomainKuralIhlaliException(
            "ERP işlemi için geçerli firma, şube ve kullanıcı kimliği gerekir.",
            DomainHataKodlari.CalismaBaglami);
    }
}
