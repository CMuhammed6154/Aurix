namespace Aurix.Api.SubeContext;

/// <summary>Doğrulama için şube özeti (merkez veya tenant).</summary>
public sealed class SubeKayitOzeti
{
    public int Id { get; init; }
    public Guid Guid { get; init; }
    public int FirmaId { get; init; }
    public bool AktifMi { get; init; }
}

public sealed class SubeContextDogrulamaSonucu
{
    public bool Basarili { get; init; }
    public SubeContext? Context { get; init; }
    public string? HataKodu { get; init; }
    public string? Mesaj { get; init; }
    public int StatusCode { get; init; } = StatusCodes.Status403Forbidden;

    public static SubeContextDogrulamaSonucu Ok(SubeContext context) => new()
    {
        Basarili = true,
        Context = context
    };

    public static SubeContextDogrulamaSonucu Hata(string kod, string mesaj, int statusCode) => new()
    {
        Basarili = false,
        HataKodu = kod,
        Mesaj = mesaj,
        StatusCode = statusCode
    };
}

/// <summary>Saf doğrulama kuralları — birim test edilebilir.</summary>
public static class SubeContextKurucu
{
    public const string HeaderAdi = "X-Sube-Id";

    public static bool HeaderGuidParseEt(string? ham, out Guid subeGuid)
    {
        subeGuid = Guid.Empty;
        if (string.IsNullOrWhiteSpace(ham))
        {
            return false;
        }

        return Guid.TryParse(ham.Trim(), out subeGuid) && subeGuid != Guid.Empty;
    }

    /// <summary>
    /// Header Guid verilmişse şube kaydı + JWT claim yetkisi ile SubeContext üretir.
    /// Header yoksa başarısız (Required) döner — çağıran opsiyonel akışta bunu atlar.
    /// </summary>
    public static SubeContextDogrulamaSonucu Kur(
        int firmaId,
        int kullaniciId,
        IReadOnlyCollection<int> yetkiliSubeIdleri,
        Guid headerGuid,
        SubeKayitOzeti? kayit)
    {
        if (firmaId <= 0 || kullaniciId <= 0)
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.Unauthorized,
                "Firma oturumu gerekli.",
                StatusCodes.Status401Unauthorized);
        }

        if (kayit is null)
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.SubeYetki,
                "Şube bulunamadı veya bu firma için geçerli değil.",
                StatusCodes.Status403Forbidden);
        }

        if (kayit.FirmaId != firmaId || kayit.Guid != headerGuid)
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.SubeYetki,
                "Bu şubeye erişim yetkiniz yok.",
                StatusCodes.Status403Forbidden);
        }

        if (!kayit.AktifMi)
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.SubePasif,
                "Seçilen şube pasif durumda.",
                StatusCodes.Status403Forbidden);
        }

        if (!yetkiliSubeIdleri.Contains(kayit.Id))
        {
            return SubeContextDogrulamaSonucu.Hata(
                DTOs.HataKodlari.SubeYetki,
                "Bu şubeye erişim yetkiniz yok.",
                StatusCodes.Status403Forbidden);
        }

        return SubeContextDogrulamaSonucu.Ok(new SubeContext
        {
            FirmaId = firmaId,
            KullaniciId = kullaniciId,
            SubeId = kayit.Id,
            SubeGuid = kayit.Guid
        });
    }
}
