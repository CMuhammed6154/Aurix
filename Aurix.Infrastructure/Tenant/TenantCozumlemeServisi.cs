using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;

namespace Aurix.Infrastructure.Tenant;

/// <summary>Tenant çözümleme sonucu (middleware için).</summary>
public sealed class TenantCozumlemeSonucu
{
    public bool AltAlanVarMi { get; init; }
    public bool Basarili { get; init; }
    public TenantContext? Context { get; init; }
    public string? HataKodu { get; init; }
    public string? Mesaj { get; init; }
    public int StatusCode { get; init; }

    public static TenantCozumlemeSonucu Atla() => new()
    {
        AltAlanVarMi = false,
        Basarili = true
    };

    public static TenantCozumlemeSonucu Ok(TenantContext context) => new()
    {
        AltAlanVarMi = true,
        Basarili = true,
        Context = context
    };

    public static TenantCozumlemeSonucu Hata(
        string kod,
        string mesaj,
        int statusCode) => new()
    {
        AltAlanVarMi = true,
        Basarili = false,
        HataKodu = kod,
        Mesaj = mesaj,
        StatusCode = statusCode
    };
}

public interface ITenantCozumlemeServisi
{
    /// <summary>
    /// HTTP isteğinden alt alan adını alır, Merkez DB'den firmayı bulur,
    /// TenantContext doldurur. Alt alan yoksa (Admin vb.) atlar.
    /// </summary>
    Task<TenantCozumlemeSonucu> CozumleAsync(
        HttpContext httpContext,
        CancellationToken iptalToken = default);
}

/// <summary>
/// Subdomain / X-AltAlanAdi → Merkez DB Firma → TenantContext.
/// (TenantResolverService karşılığı — Türkçe isimlendirme.)
/// </summary>
public sealed class TenantCozumlemeServisi : ITenantCozumlemeServisi
{
    public const string HeaderAdi = "X-AltAlanAdi";

    private static readonly HashSet<string> RezerveHostOnEkleri = new(StringComparer.OrdinalIgnoreCase)
    {
        "www", "api", "admin", "yonetim", "app", "portal", "localhost"
    };

    private readonly IFirmaBulmaServisi _firmaBulmaServisi;
    private readonly ILogger<TenantCozumlemeServisi> _logger;

    public TenantCozumlemeServisi(
        IFirmaBulmaServisi firmaBulmaServisi,
        ILogger<TenantCozumlemeServisi> logger)
    {
        _firmaBulmaServisi = firmaBulmaServisi;
        _logger = logger;
    }

    public async Task<TenantCozumlemeSonucu> CozumleAsync(
        HttpContext httpContext,
        CancellationToken iptalToken = default)
    {
        var altAlanAdi = AltAlanAdiAyikla(httpContext);
        if (string.IsNullOrWhiteSpace(altAlanAdi))
        {
            return TenantCozumlemeSonucu.Atla();
        }

        var firma = await _firmaBulmaServisi.AltAlanAdinaGoreBulAsync(altAlanAdi);
        if (firma is null)
        {
            _logger.LogWarning("Tenant bulunamadı. AltAlanAdi={AltAlanAdi}", altAlanAdi);
            return TenantCozumlemeSonucu.Hata(
                HataKodlari.TenantNotFound,
                "Firma bulunamadı.",
                StatusCodes.Status404NotFound);
        }

        if (!firma.AktifMi)
        {
            return TenantCozumlemeSonucu.Hata(
                HataKodlari.TenantPasif,
                "Firma hesabı aktif değil.",
                StatusCodes.Status403Forbidden);
        }

        var lisansDurumu = await _firmaBulmaServisi.LisansDurumuAsync(firma.Id);
        if (!lisansDurumu.GecerliMi)
        {
            _logger.LogWarning("Tenant reddedildi: lisans geçersiz/süresi dolmuş. FirmaId={FirmaId}", firma.Id);
            return TenantCozumlemeSonucu.Hata(
                HataKodlari.LisansGecersiz,
                "Firma lisansı bulunamadı, süresi dolmuş veya pasif.",
                StatusCodes.Status403Forbidden);
        }

        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return TenantCozumlemeSonucu.Hata(
                HataKodlari.TenantBaglanti,
                "Firma veritabanı bağlantısı tanımlı değil.",
                StatusCodes.Status503ServiceUnavailable);
        }

        string baglantiDizesi;
        try
        {
            baglantiDizesi = BaglantiSifrelemeYardimcisi.Coz(firma.SifreliBaglantiBilgisi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tenant bağlantı çözülemedi. FirmaId={FirmaId}", firma.Id);
            return TenantCozumlemeSonucu.Hata(
                HataKodlari.TenantBaglanti,
                "Firma veritabanı bağlantısı okunamadı.",
                StatusCodes.Status503ServiceUnavailable);
        }

        return TenantCozumlemeSonucu.Ok(new TenantContext
        {
            FirmaId = firma.Id,
            FirmaGuid = firma.Guid,
            FirmaAdi = firma.FirmaAdi,
            AltAlanAdi = firma.AltAlanAdi,
            VeritabaniAdi = firma.VeritabaniAdi,
            ConnectionString = baglantiDizesi,
            AktifMi = firma.AktifMi,
            LisansGecerliMi = lisansDurumu.GecerliMi,
            LisansModulleri = lisansDurumu.Moduller
        });
    }

    /// <summary>
    /// Öncelik: X-AltAlanAdi header → Host subdomain (firmaadi.aurix.com).
    /// localhost / ip / rezerv ön ekler tenant sayılmaz.
    /// </summary>
    public static string? AltAlanAdiAyikla(HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderAdi, out var headerDegerleri))
        {
            var header = headerDegerleri.FirstOrDefault()?.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(header) && AltAlanGecerliMi(header))
            {
                return header;
            }
        }

        var host = httpContext.Request.Host.Host?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(host) ||
            host is "localhost" or "127.0.0.1" ||
            host.EndsWith(".localhost", StringComparison.Ordinal))
        {
            return null;
        }

        // firmaadi.aurix.com → firmaadi | firmaadi.aurix.local → firmaadi
        var parcalar = host.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length < 2)
        {
            return null;
        }

        var onEk = parcalar[0];
        if (RezerveHostOnEkleri.Contains(onEk) || !AltAlanGecerliMi(onEk))
        {
            return null;
        }

        return onEk;
    }

    private static bool AltAlanGecerliMi(string deger)
    {
        if (deger.Length is < 2 or > 100)
        {
            return false;
        }

        foreach (var c in deger)
        {
            if (char.IsAsciiLetterOrDigit(c) || c is '_' or '-')
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
