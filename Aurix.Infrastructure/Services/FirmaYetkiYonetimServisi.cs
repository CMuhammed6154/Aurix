using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Helpers;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaYetkiYonetimServisi
{
    /// <summary>
    /// Oturum açmış kullanıcının DB'den anlık hesaplanan GERÇEK yetki kodlarını döner
    /// (Rol → RolSayfaYetki). Giriş akışıyla aynı kaynağı kullanır; frontend bunu çağırarak
    /// yetkilerini yeniden giriş yapmadan güncelleyebilir.
    /// </summary>
    Task<List<string>> ListeleAsync(ClaimsPrincipal kullanici);
}

public interface IFirmaOturumSubeServisi
{
    Task<List<FirmaOturumSubeDto>> AktifSubeleriListeleAsync(ClaimsPrincipal kullanici);
    Task<List<FirmaOturumSubeDto>> TumSubeleriListeleAsync(ClaimsPrincipal kullanici);
    Task<(FirmaSubeDto? Sube, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int subeId,
        FirmaSubeFirmaGuncelleDto dto);
}

public class FirmaYetkiYonetimServisi : IFirmaYetkiYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;

    public FirmaYetkiYonetimServisi(IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _oturumBaglanti = oturumBaglanti;
    }

    public async Task<List<string>> ListeleAsync(ClaimsPrincipal kullanici)
    {
        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici)
            ?? throw new AurixAuthorizationException(yetkisizMi: true);

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        return await FirmaYetkiHesaplayici.YetkileriGetirAsync(baglanti, kullaniciId);
    }
}

public class FirmaOturumSubeServisi : IFirmaOturumSubeServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IFirmaSubeYonetimServisi _subeYonetim;
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaSubeSenkronServisi _senkron;

    public FirmaOturumSubeServisi(
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IFirmaSubeYonetimServisi subeYonetim,
        AurixMerkezDbContext db,
        IFirmaSubeSenkronServisi senkron)
    {
        _oturumBaglanti = oturumBaglanti;
        _subeYonetim = subeYonetim;
        _db = db;
        _senkron = senkron;
    }

    public async Task<List<FirmaOturumSubeDto>> AktifSubeleriListeleAsync(ClaimsPrincipal kullanici)
    {
        return await SubeleriOkuAsync(kullanici, sadeceAktif: true);
    }

    public async Task<List<FirmaOturumSubeDto>> TumSubeleriListeleAsync(ClaimsPrincipal kullanici)
    {
        return await SubeleriOkuAsync(kullanici, sadeceAktif: false);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int subeId,
        FirmaSubeFirmaGuncelleDto dto)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        return await _subeYonetim.FirmaTarafindanGuncelleAsync(firmaId, subeId, dto);
    }

    private async Task<List<FirmaOturumSubeDto>> SubeleriOkuAsync(ClaimsPrincipal kullanici, bool sadeceAktif)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);

        // Operasyonel kaynak: firma DB Subeler (tenant izolasyonu bağlantı ile garanti)
        try
        {
            var liste = await SubelerdenOkuAsync(baglanti, sadeceAktif);
            if (liste.Count > 0)
            {
                return liste;
            }
        }
        catch (PostgresException)
        {
            // Subeler yoksa merkez mirror'dan doldurup senkron dene
        }

        var merkez = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && (!sadeceAktif || s.AktifMi))
            .OrderBy(s => s.SubeAdi)
            .ToListAsync();

        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is not null && merkez.Count > 0)
        {
            await _senkron.FirmaTumunuSenkronizeEtAsync(firma, merkez);
            try
            {
                return await SubelerdenOkuAsync(baglanti, sadeceAktif);
            }
            catch (PostgresException)
            {
                // fallback aşağıda
            }
        }

        return merkez.Select(s => new FirmaOturumSubeDto
        {
            SubeId = s.Id,
            SubeGuid = s.Guid,
            SubeAdi = s.SubeAdi,
            SubeKodu = s.SubeKodu,
            YetkiliKisi = s.YetkiliKisi,
            Telefon = s.Telefon,
            Email = s.Email,
            Adres = s.Adres,
            Il = s.Il,
            Ilce = s.Ilce,
            PostaKodu = s.PostaKodu,
            VergiDairesi = s.VergiDairesi,
            VergiNo = s.VergiNo,
            AktifMi = s.AktifMi
        }).ToList();
    }

    private static async Task<List<FirmaOturumSubeDto>> SubelerdenOkuAsync(
        NpgsqlConnection baglanti,
        bool sadeceAktif)
    {
        var sql = """
            SELECT "Id", "Guid", "SubeAdi", "SubeKodu", "YetkiliKisi", "Telefon", "Email",
                   "Adres", "Il", "Ilce", "PostaKodu", "VergiDairesi", "VergiNo", "AktifMi"
            FROM "Subeler"
            """;
        if (sadeceAktif)
        {
            sql += """ WHERE "AktifMi" = TRUE """;
        }

        sql += """ ORDER BY "SubeAdi" """;

        var liste = new List<FirmaOturumSubeDto>();
        await using var komut = new NpgsqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add(new FirmaOturumSubeDto
            {
                SubeId = okuyucu.GetInt32(0),
                SubeGuid = okuyucu.GetGuid(1),
                SubeAdi = okuyucu.GetString(2),
                SubeKodu = okuyucu.IsDBNull(3) ? string.Empty : okuyucu.GetString(3),
                YetkiliKisi = okuyucu.IsDBNull(4) ? string.Empty : okuyucu.GetString(4),
                Telefon = okuyucu.IsDBNull(5) ? string.Empty : okuyucu.GetString(5),
                Email = okuyucu.IsDBNull(6) ? string.Empty : okuyucu.GetString(6),
                Adres = okuyucu.IsDBNull(7) ? string.Empty : okuyucu.GetString(7),
                Il = okuyucu.IsDBNull(8) ? string.Empty : okuyucu.GetString(8),
                Ilce = okuyucu.IsDBNull(9) ? string.Empty : okuyucu.GetString(9),
                PostaKodu = okuyucu.IsDBNull(10) ? string.Empty : okuyucu.GetString(10),
                VergiDairesi = okuyucu.IsDBNull(11) ? string.Empty : okuyucu.GetString(11),
                VergiNo = okuyucu.IsDBNull(12) ? string.Empty : okuyucu.GetString(12),
                AktifMi = okuyucu.GetBoolean(13)
            });
        }

        return liste;
    }
}
