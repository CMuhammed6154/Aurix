using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>
/// ERP kayıtlarının firma / şube / kullanıcı çalışma bağlamı ile uyum kuralları.
/// Modül entity'leri (Cari, Stok, …) bu kuralları kullanır; modül tablosu oluşturmaz.
/// </summary>
public static class ErpKayitKurallari
{
    public static bool FirmaUyumuVarMi(int kayitFirmaId, int calismaFirmaId) =>
        kayitFirmaId > 0 && calismaFirmaId > 0 && kayitFirmaId == calismaFirmaId;

    public static bool SubeUyumuVarMi(int kayitSubeId, int calismaSubeId) =>
        kayitSubeId > 0 && calismaSubeId > 0 && kayitSubeId == calismaSubeId;

    public static void FirmaUyumuDogrula(int kayitFirmaId, int calismaFirmaId)
    {
        if (FirmaUyumuVarMi(kayitFirmaId, calismaFirmaId))
        {
            return;
        }

        throw new DomainKuralIhlaliException(
            "Kayıt, çalışma bağlamındaki firmaya ait değil.",
            DomainHataKodlari.FirmaUyumsuz);
    }

    public static void FirmaUyumuDogrula(IFirmaBaglamli kayit, int calismaFirmaId)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaUyumuDogrula(kayit.FirmaId, calismaFirmaId);
    }

    public static void SubeUyumuDogrula(int kayitSubeId, int calismaSubeId)
    {
        if (SubeUyumuVarMi(kayitSubeId, calismaSubeId))
        {
            return;
        }

        throw new DomainKuralIhlaliException(
            "Kayıt, çalışma bağlamındaki şubeye ait değil.",
            DomainHataKodlari.SubeUyumsuz);
    }

    public static void SubeUyumuDogrula(ISubeBaglamli kayit, int calismaSubeId)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        SubeUyumuDogrula(kayit.SubeId, calismaSubeId);
    }

    /// <summary>Şube kayıtlarında hem firma hem şube çalışma bağlamıyla uyumlu olmalıdır.</summary>
    public static void CalismaBaglamiUyumuDogrula(
        ISubeBaglamli kayit,
        int calismaFirmaId,
        int calismaSubeId)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        FirmaUyumuDogrula(kayit.FirmaId, calismaFirmaId);
        SubeUyumuDogrula(kayit.SubeId, calismaSubeId);
    }

    /// <summary>
    /// Yeni şube kayıtları için bağlamdan FirmaId / SubeId atar;
    /// oluşturan kullanıcı denetim alanını doldurur.
    /// </summary>
    public static void YeniSubeKaydiHazirla(
        SubeErpVarlikTemeli kayit,
        int firmaId,
        int subeId,
        int kullaniciId)
    {
        ArgumentNullException.ThrowIfNull(kayit);

        if (!FirmaCalismaKurallari.CalismaBaglamiGecerliMi(firmaId, subeId, kullaniciId))
        {
            throw new DomainKuralIhlaliException(
                "ERP kaydı için geçerli firma, şube ve kullanıcı bağlamı gerekir.",
                DomainHataKodlari.CalismaBaglami);
        }

        kayit.SubeBaglamiAta(firmaId, subeId);
        kayit.OlusturmaBilgisiAta(kullaniciId);
        kayit.AktifMi = true;
        if (kayit.Guid == Guid.Empty)
        {
            kayit.Guid = Guid.NewGuid();
        }
    }

    /// <summary>Güncelleme öncesi: bağlam uyumu + aktiflik + denetim.</summary>
    public static void GuncellemeIcinDogrula(
        SubeErpVarlikTemeli kayit,
        int calismaFirmaId,
        int calismaSubeId,
        int kullaniciId,
        string? kayitAdi = null)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        CalismaBaglamiUyumuDogrula(kayit, calismaFirmaId, calismaSubeId);
        AktiflikKurallari.IslemIcinAktifOlmali(kayit, kayitAdi);
        kayit.GuncellemeBilgisiAta(kullaniciId);
    }
}
