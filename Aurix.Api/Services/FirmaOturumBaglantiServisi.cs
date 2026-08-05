using Aurix.Api.Data;
using Aurix.Api.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Api.Services;

public interface IFirmaOturumBaglantiServisi
{
    Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici);
    Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici);
}

public class FirmaOturumBaglantiServisi : IFirmaOturumBaglantiServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;

    public FirmaOturumBaglantiServisi(
        AurixMerkezDbContext db,
        IFirmaDatabaseBaglantiServisi baglantiServisi)
    {
        _db = db;
        _baglantiServisi = baglantiServisi;
    }

    public Task<int> FirmaIdAlAsync(ClaimsPrincipal kullanici)
    {
        var firmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
        if (!firmaId.HasValue)
        {
            throw new UnauthorizedAccessException("Firma oturumu bulunamadı.");
        }

        return Task.FromResult(firmaId.Value);
    }

    public async Task<NpgsqlConnection> AcAsync(ClaimsPrincipal kullanici)
    {
        var firmaId = await FirmaIdAlAsync(kullanici);
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is null || !firma.AktifMi)
        {
            throw new UnauthorizedAccessException("Firma hesabı aktif değil.");
        }

        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            throw new InvalidOperationException("Firma veritabanı bağlantısı bulunamadı.");
        }

        return await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
    }
}
