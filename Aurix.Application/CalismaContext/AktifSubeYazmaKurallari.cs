using System.Security.Claims;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;

namespace Aurix.Application.CalismaContext;

/// <summary>
/// Yazma işlemlerinde aktif şube zorunluluğu.
/// Client SubeId güvenilmez; X-Sube-Id → FirmaCalismaContext.AktifSubeId nihai kaynaktır.
/// </summary>
public static class AktifSubeYazmaKurallari
{
    public const string Mesaj = "Bu şubede işlem yapma yetkiniz bulunmamaktadır.";

    /// <summary>
    /// Kayıt / istek şubesi aktif çalışma şubesi olmalı (+ JWT yetki — defense in depth).
    /// </summary>
    public static void YazmaSubesiniDogrula(
        FirmaCalismaContext ctx,
        ClaimsPrincipal? kullanici,
        int istekVeyaKayitSubeId)
    {
        ArgumentNullException.ThrowIfNull(ctx);

        if (istekVeyaKayitSubeId <= 0 || istekVeyaKayitSubeId != ctx.AktifSubeId)
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, Mesaj, 403);
        }

        if (!KimlikYardimcisi.SubeYetkisiVarMi(kullanici, istekVeyaKayitSubeId))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, Mesaj, 403);
        }
    }

    /// <summary>
    /// Create: client SubeId gönderdiyse aktif ile eşleşmeli; dönen değer her zaman AktifSubeId.
    /// </summary>
    public static int OlusturmaSubeIdCoz(
        FirmaCalismaContext ctx,
        ClaimsPrincipal? kullanici,
        int istekSubeId)
    {
        YazmaSubesiniDogrula(ctx, kullanici, istekSubeId > 0 ? istekSubeId : ctx.AktifSubeId);
        return ctx.AktifSubeId;
    }

    /// <summary>
    /// Transfer kaynağı aktif şube olmalı; hedef yalnızca yetkili şube listesinde olmalı.
    /// </summary>
    public static void TransferKaynakAktifHedefYetkiliOlmali(
        FirmaCalismaContext ctx,
        ClaimsPrincipal? kullanici,
        int kaynakSubeId,
        int hedefSubeId)
    {
        YazmaSubesiniDogrula(ctx, kullanici, kaynakSubeId);

        if (!KimlikYardimcisi.SubeYetkisiVarMi(kullanici, hedefSubeId))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, Mesaj, 403);
        }
    }
}
