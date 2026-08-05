using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Application.Options;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Aurix.Infrastructure.Services;

public interface IDosyaService
{
    Task<(DosyaBilgisiDto? Dosya, string? Hata)> YukleAsync(
        int firmaId,
        int? yukleyenKullaniciId,
        IFormFile dosya,
        string dosyaTuru);

    Task<(DosyaBilgisiDto? Dosya, string? Hata, bool YasakMi)> GetirAsync(Guid id, int firmaId);

    Task<(DosyaBilgisi? Kayit, string TamYol, string? Hata, bool YasakMi)> IndirmeHazirlaAsync(
        Guid id,
        int firmaId);

    Task<(bool Basarili, string? Hata, bool YasakMi, string? OrjinalAd)> SilAsync(Guid id, int firmaId);
}

public class DosyaService : IDosyaService
{
    private static readonly HashSet<string> YasakUzantilar = new(StringComparer.OrdinalIgnoreCase)
    {
        ".svg", ".svgz", ".exe", ".dll", ".bat", ".cmd", ".ps1", ".sh",
        ".js", ".mjs", ".html", ".htm", ".xhtml", ".php", ".asp", ".aspx",
        ".jsp", ".cgi", ".com", ".msi", ".scr", ".vbs", ".wsf"
    };

    private readonly IDosyaRepository _repository;
    private readonly DosyaDepolamaAyarlari _ayarlar;
    private readonly IWebHostEnvironment _ortam;

    public DosyaService(
        IDosyaRepository repository,
        IOptions<DosyaDepolamaAyarlari> ayarlar,
        IWebHostEnvironment ortam)
    {
        _repository = repository;
        _ayarlar = ayarlar.Value;
        _ortam = ortam;
    }

    public async Task<(DosyaBilgisiDto? Dosya, string? Hata)> YukleAsync(
        int firmaId,
        int? yukleyenKullaniciId,
        IFormFile dosya,
        string dosyaTuru)
    {
        if (firmaId <= 0)
        {
            return (null, "Firma bilgisi geçersiz.");
        }

        if (dosya is null || dosya.Length <= 0)
        {
            return (null, "Yüklenecek dosya seçilmedi.");
        }

        var tur = (dosyaTuru ?? string.Empty).Trim().ToLowerInvariant();
        if (!DosyaTurleri.Tum.Contains(tur))
        {
            return (null, "Geçersiz dosya türü. İzin verilen: logo, dokuman, resim.");
        }

        if (tur == DosyaTurleri.Yedek)
        {
            return (null, "Yedek dosyaları bu uç nokta üzerinden yüklenemez.");
        }

        var maksimumMb = tur == DosyaTurleri.Logo
            ? Math.Max(1, _ayarlar.LogoMaksimumBoyutMb)
            : Math.Max(1, _ayarlar.DokumanMaksimumBoyutMb);
        var maksimumBayt = maksimumMb * 1024L * 1024L;
        if (dosya.Length > maksimumBayt)
        {
            return (null, $"Dosya boyutu en fazla {maksimumMb} MB olabilir.");
        }

        var orijinalAd = Path.GetFileName(dosya.FileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(orijinalAd) ||
            orijinalAd.Contains('\0') ||
            orijinalAd.Contains("..", StringComparison.Ordinal))
        {
            return (null, "Dosya adı geçersiz.");
        }

        var uzanti = Path.GetExtension(orijinalAd).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(uzanti) || YasakUzantilar.Contains(uzanti))
        {
            return (null, $"İzin verilmeyen dosya uzantısı: {uzanti}");
        }

        if (!_ayarlar.IzinliUzantilar.Any(u => string.Equals(u, uzanti, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, $"İzin verilmeyen dosya uzantısı: {uzanti}. İzin verilenler: jpg, jpeg, png, webp, pdf.");
        }

        if ((tur == DosyaTurleri.Logo || tur == DosyaTurleri.Resim) &&
            !_ayarlar.LogoUzantilari.Any(u => string.Equals(u, uzanti, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, "Görsel için yalnızca jpg, jpeg, png veya webp yüklenebilir.");
        }

        var guvenliAd = GuvenliDosyaAdiOlustur(uzanti);
        var goreliKlasor = Path.Combine("firmalar", firmaId.ToString(), tur)
            .Replace('\\', '/');

        var kok = KokDizinCozumle();
        var hedefKlasor = GuvenliKlasorYolu(kok, goreliKlasor);
        if (hedefKlasor is null)
        {
            return (null, "Dosya yolu güvenlik kontrolünden geçemedi.");
        }

        Directory.CreateDirectory(hedefKlasor);
        var tamYol = Path.Combine(hedefKlasor, guvenliAd);
        if (!KokAltindaMi(kok, tamYol))
        {
            return (null, "Dosya yolu güvenlik kontrolünden geçemedi.");
        }

        try
        {
            await using (var akis = new FileStream(tamYol, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await dosya.CopyToAsync(akis);
            }
        }
        catch (Exception)
        {
            return (null, "Dosya diske yazılamadı.");
        }

        var kayit = new DosyaBilgisi
        {
            Id = Guid.NewGuid(),
            FirmaId = firmaId,
            DosyaAdi = guvenliAd,
            OrjinalDosyaAdi = orijinalAd,
            DosyaYolu = $"uploads/{goreliKlasor}/{guvenliAd}".Replace('\\', '/'),
            DosyaUzantisi = uzanti,
            DosyaBoyutu = dosya.Length,
            DosyaTuru = tur,
            MimeType = MimeTipi(uzanti),
            YukleyenKullaniciId = yukleyenKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow,
            AktifMi = true
        };

        await _repository.EkleAsync(kayit);
        return (DtoCevir(kayit), null);
    }

    public async Task<(DosyaBilgisiDto? Dosya, string? Hata, bool YasakMi)> GetirAsync(Guid id, int firmaId)
    {
        var (kayit, hata, yasak) = await ErisimKontrolAsync(id, firmaId);
        if (kayit is null)
        {
            return (null, hata, yasak);
        }

        return (DtoCevir(kayit), null, false);
    }

    public async Task<(DosyaBilgisi? Kayit, string TamYol, string? Hata, bool YasakMi)> IndirmeHazirlaAsync(
        Guid id,
        int firmaId)
    {
        var (kayit, hata, yasak) = await ErisimKontrolAsync(id, firmaId);
        if (kayit is null)
        {
            return (null, string.Empty, hata, yasak);
        }

        var tamYol = FizikselYolCozumle(kayit.DosyaYolu);
        if (tamYol is null || !File.Exists(tamYol))
        {
            return (null, string.Empty, "Dosya diskte bulunamadı.", false);
        }

        return (kayit, tamYol, null, false);
    }

    public async Task<(bool Basarili, string? Hata, bool YasakMi, string? OrjinalAd)> SilAsync(
        Guid id,
        int firmaId)
    {
        var (kayit, hata, yasak) = await ErisimKontrolAsync(id, firmaId);
        if (kayit is null)
        {
            return (false, hata, yasak, null);
        }

        var orjinalAd = kayit.OrjinalDosyaAdi;
        kayit.AktifMi = false;
        await _repository.GuncelleAsync(kayit);

        var tamYol = FizikselYolCozumle(kayit.DosyaYolu);
        if (tamYol is not null && File.Exists(tamYol))
        {
            try
            {
                File.Delete(tamYol);
            }
            catch
            {
                /* metadata pasif; disk silinemese de işlem tamamlanır */
            }
        }

        return (true, null, false, orjinalAd);
    }

    private async Task<(DosyaBilgisi? Kayit, string? Hata, bool YasakMi)> ErisimKontrolAsync(
        Guid id,
        int firmaId)
    {
        if (firmaId <= 0)
        {
            return (null, "Firma bilgisi geçersiz.", true);
        }

        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (null, "Dosya bulunamadı.", false);
        }

        if (kayit.FirmaId != firmaId)
        {
            return (null, "Bu dosyaya erişim yetkiniz yok.", true);
        }

        return (kayit, null, false);
    }

    private DosyaBilgisiDto DtoCevir(DosyaBilgisi kayit)
    {
        return new DosyaBilgisiDto
        {
            Id = kayit.Id,
            FirmaId = kayit.FirmaId,
            DosyaAdi = kayit.DosyaAdi,
            OrjinalDosyaAdi = kayit.OrjinalDosyaAdi,
            DosyaYolu = kayit.DosyaYolu,
            DosyaUzantisi = kayit.DosyaUzantisi,
            DosyaBoyutu = kayit.DosyaBoyutu,
            DosyaTuru = kayit.DosyaTuru,
            MimeType = kayit.MimeType,
            YukleyenKullaniciId = kayit.YukleyenKullaniciId,
            OlusturmaTarihi = kayit.OlusturmaTarihi,
            AktifMi = kayit.AktifMi,
            // Public static yok; erişim yalnızca yetkili API indirme ile
            ErisimUrl = $"/api/dosyalar/{kayit.Id}/indir"
        };
    }

    private string KokDizinCozumle()
    {
        var kok = _ayarlar.KokDizin;
        if (Path.IsPathRooted(kok))
        {
            return Path.GetFullPath(kok);
        }

        var icerikKoku = string.IsNullOrWhiteSpace(_ortam.ContentRootPath)
            ? Directory.GetCurrentDirectory()
            : _ortam.ContentRootPath;

        return Path.GetFullPath(Path.Combine(icerikKoku, kok));
    }

    private static string? GuvenliKlasorYolu(string kok, string goreliKlasor)
    {
        if (string.IsNullOrWhiteSpace(goreliKlasor) ||
            goreliKlasor.Contains("..", StringComparison.Ordinal) ||
            Path.IsPathRooted(goreliKlasor))
        {
            return null;
        }

        var birlesik = Path.GetFullPath(
            Path.Combine(kok, goreliKlasor.Replace('/', Path.DirectorySeparatorChar)));
        return KokAltindaMi(kok, birlesik) ? birlesik : null;
    }

    private string? FizikselYolCozumle(string goreliYol)
    {
        if (string.IsNullOrWhiteSpace(goreliYol) ||
            goreliYol.Contains("..", StringComparison.Ordinal) ||
            Path.IsPathRooted(goreliYol))
        {
            return null;
        }

        var normalize = goreliYol.Replace('\\', '/').TrimStart('/');
        if (normalize.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
        {
            normalize = normalize["uploads/".Length..];
        }

        if (normalize.Contains("..", StringComparison.Ordinal))
        {
            return null;
        }

        var kok = KokDizinCozumle();
        var tam = Path.GetFullPath(
            Path.Combine(kok, normalize.Replace('/', Path.DirectorySeparatorChar)));
        return KokAltindaMi(kok, tam) ? tam : null;
    }

    private static bool KokAltindaMi(string kok, string aday)
    {
        var kokTam = Path.GetFullPath(kok)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        var adayTam = Path.GetFullPath(aday);
        return adayTam.StartsWith(kokTam, StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                Path.GetFullPath(kok).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                adayTam.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase);
    }

    private static string GuvenliDosyaAdiOlustur(string uzanti) =>
        $"{Guid.NewGuid():N}{uzanti.ToLowerInvariant()}";

    private static string MimeTipi(string uzanti) => uzanti.ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".pdf" => "application/pdf",
        _ => "application/octet-stream"
    };
}
