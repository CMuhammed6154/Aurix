using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Api.Services;

public interface IFirmaYetkiYonetimServisi
{
    Task<List<FirmaYetkiDto>> ListeleAsync(ClaimsPrincipal kullanici);
}

public interface IFirmaOturumSubeServisi
{
    Task<List<FirmaOturumSubeDto>> AktifSubeleriListeleAsync(ClaimsPrincipal kullanici);
}

public class FirmaYetkiYonetimServisi : IFirmaYetkiYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;

    public FirmaYetkiYonetimServisi(IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _oturumBaglanti = oturumBaglanti;
    }

    public async Task<List<FirmaYetkiDto>> ListeleAsync(ClaimsPrincipal kullanici)
    {
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var liste = new List<FirmaYetkiDto>();

        await using var komut = new NpgsqlCommand(
            """
            SELECT "Id", "SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi"
            FROM "Sayfa"
            WHERE "AktifMi" = TRUE
            ORDER BY "SiraNo", "SayfaAdi"
            """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add(new FirmaYetkiDto
            {
                Id = okuyucu.GetInt32(0),
                SayfaKodu = okuyucu.GetString(1),
                SayfaAdi = okuyucu.GetString(2),
                SiraNo = okuyucu.GetInt32(3),
                AktifMi = okuyucu.GetBoolean(4)
            });
        }

        return liste;
    }
}

public class FirmaOturumSubeServisi : IFirmaOturumSubeServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly AurixMerkezDbContext _db;

    public FirmaOturumSubeServisi(
        IFirmaOturumBaglantiServisi oturumBaglanti,
        AurixMerkezDbContext db)
    {
        _oturumBaglanti = oturumBaglanti;
        _db = db;
    }

    public async Task<List<FirmaOturumSubeDto>> AktifSubeleriListeleAsync(ClaimsPrincipal kullanici)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        return await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && s.AktifMi)
            .OrderBy(s => s.SubeAdi)
            .Select(s => new FirmaOturumSubeDto
            {
                SubeId = s.Id,
                SubeAdi = s.SubeAdi,
                AktifMi = s.AktifMi
            })
            .ToListAsync();
    }
}
