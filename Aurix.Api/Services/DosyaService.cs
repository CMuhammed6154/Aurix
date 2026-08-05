using System.Text.RegularExpressions;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Aurix.Api.Options;
using Aurix.Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Aurix.Api.Services;

public interface IDosyaService
{
    Task<(DosyaBilgisiDto? Dosya, string? Hata)> YukleAsync(
        int firmaId,
        int? yukleyenKullaniciId,
        IFormFile dosya,
        string dosyaTuru);

    Task<(DosyaBilgisiDto? Dosya, string? Hata)> GetirAsync(Guid id, int? firmaId);

    Task<(DosyaBilgisi? Kayit, string TamYol, string? Hata)> IndirmeHazirlaAsync(Guid id, int? firmaId);

    Task<(bool Basarili, string? Hata)> SilAsync(Guid id, int? firmaId);
}

public class DosyaService : IDosyaService
{
    private static readonly Regex GuvenliAdDeseni = new(@"[^a-zA-Z0-9._-]", RegexOptions.Compiled);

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
            return (null, "Geçersiz dosya türü. İzin verilen: logo, dokuman, resim, yedek.");
        }

        var maksimumBayt = _ayarlar.MaksimumBoyutMb * 1024L * 1024L;
        if (dosya.Length > maksimumBayt)
        {
            return (null, $"Dosya boyutu en fazla {_ayarlar.MaksimumBoyutMb} MB olabilir.");
        }

        var orijinalAd = Path.GetFileName(dosya.FileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(orijinalAd))
        {
            return (null, "Dosya adı geçersiz.");
        }

        var uzanti = Path.GetExtension(orijinalAd).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(uzanti) ||
            !_ayarlar.IzinliUzantilar.Any(u => string.Equals(u, uzanti, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, $"İzin verilmeyen dosya uzantısı: {uzanti}");
        }

        if (tur == DosyaTurleri.Logo && !LogoUzantisiMi(uzanti))
        {
            return (null, "Logo için yalnızca görsel dosyaları yüklenebilir (png, jpg, jpeg, gif, webp, svg).");
        }

        var guvenliAd = GuvenliDosyaAdiOlustur(uzanti);
        var goreliKlasor = Path.Combine("firmalar", firmaId.ToString(), tur)
            .Replace('\\', '/');
        var goreliYol = $"{goreliKlasor}/{guvenliAd}";

        var kok = KokDizinCozumle();
        var hedefKlasor = GuvenliKlasorYolu(kok, goreliKlasor);
        if (hedefKlasor is null)
        {
            return (null, "Dosya yolu güvenlik kontrolünden geçemedi.");
        }

        Directory.CreateDirectory(hedefKlasor);
        var tamYol = Path.Combine(hedefKlasor, guvenliAd);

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
            DosyaYolu = $"uploads/{goreliYol}".Replace('\\', '/'),
            DosyaUzantisi = uzanti,
            DosyaBoyutu = dosya.Length,
            DosyaTuru = tur,
            MimeType = string.IsNullOrWhiteSpace(dosya.ContentType)
                ? "application/octet-stream"
                : dosya.ContentType,
            YukleyenKullaniciId = yukleyenKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow,
            AktifMi = true
        };

        await _repository.EkleAsync(kayit);
        return (DtoCevir(kayit), null);
    }

    public async Task<(DosyaBilgisiDto? Dosya, string? Hata)> GetirAsync(Guid id, int? firmaId)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (null, "Dosya bulunamadı.");
        }

        if (firmaId.HasValue && kayit.FirmaId != firmaId.Value)
        {
            return (null, "Bu dosyaya erişim yetkiniz yok.");
        }

        return (DtoCevir(kayit), null);
    }

    public async Task<(DosyaBilgisi? Kayit, string TamYol, string? Hata)> IndirmeHazirlaAsync(
        Guid id,
        int? firmaId)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (null, string.Empty, "Dosya bulunamadı.");
        }

        if (firmaId.HasValue && kayit.FirmaId != firmaId.Value)
        {
            return (null, string.Empty, "Bu dosyaya erişim yetkiniz yok.");
        }

        var tamYol = FizikselYolCozumle(kayit.DosyaYolu);
        if (tamYol is null || !File.Exists(tamYol))
        {
            return (null, string.Empty, "Dosya diskte bulunamadı.");
        }

        return (kayit, tamYol, null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(Guid id, int? firmaId)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (false, "Dosya bulunamadı.");
        }

        if (firmaId.HasValue && kayit.FirmaId != firmaId.Value)
        {
            return (false, "Bu dosyaya erişim yetkiniz yok.");
        }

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

        return (true, null);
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
            ErisimUrl = "/" + kayit.DosyaYolu.TrimStart('/').Replace('\\', '/')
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

    private string? GuvenliKlasorYolu(string kok, string goreliKlasor)
    {
        var birlesik = Path.GetFullPath(Path.Combine(kok, goreliKlasor.Replace('/', Path.DirectorySeparatorChar)));
        var kokTam = Path.GetFullPath(kok);
        if (!birlesik.StartsWith(kokTam, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return birlesik;
    }

    private string? FizikselYolCozumle(string goreliYol)
    {
        if (string.IsNullOrWhiteSpace(goreliYol))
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
        var tam = Path.GetFullPath(Path.Combine(kok, normalize.Replace('/', Path.DirectorySeparatorChar)));
        if (!tam.StartsWith(kok, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return tam;
    }

    private static string GuvenliDosyaAdiOlustur(string uzanti)
    {
        var ad = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{uzanti.ToLowerInvariant()}";
        return GuvenliAdDeseni.Replace(ad, "_");
    }

    private static bool LogoUzantisiMi(string uzanti)
    {
        return uzanti is ".png" or ".jpg" or ".jpeg" or ".gif" or ".webp" or ".svg";
    }
}
