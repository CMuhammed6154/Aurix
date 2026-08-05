using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IYedeklemeAyarRepository
{
    Task<List<YedeklemeAyar>> ListeleAsync();
    Task<YedeklemeAyar?> GetirAsync(Guid id);
    Task<YedeklemeAyar?> GetirFirmaIcinAsync(int? firmaId);
    Task<List<YedeklemeAyar>> ZamaniGelenleriGetirAsync(DateTime utcSimdi);
    Task<YedeklemeAyar> EkleAsync(YedeklemeAyar kayit);
    Task GuncelleAsync(YedeklemeAyar kayit);
    Task SilAsync(YedeklemeAyar kayit);
}

public class YedeklemeAyarRepository : IYedeklemeAyarRepository
{
    private readonly AurixMerkezDbContext _db;

    public YedeklemeAyarRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public Task<List<YedeklemeAyar>> ListeleAsync() =>
        _db.YedeklemeAyarlar
            .AsNoTracking()
            .Include(a => a.Firma)
            .OrderBy(a => a.FirmaId == null ? 0 : 1)
            .ThenBy(a => a.Firma != null ? a.Firma.FirmaAdi : "")
            .ToListAsync();

    public Task<YedeklemeAyar?> GetirAsync(Guid id) =>
        _db.YedeklemeAyarlar
            .Include(a => a.Firma)
            .FirstOrDefaultAsync(a => a.Id == id);

    public Task<YedeklemeAyar?> GetirFirmaIcinAsync(int? firmaId)
    {
        if (firmaId is null || firmaId <= 0)
        {
            return _db.YedeklemeAyarlar
                .Include(a => a.Firma)
                .FirstOrDefaultAsync(a => a.FirmaId == null);
        }

        return _db.YedeklemeAyarlar
            .Include(a => a.Firma)
            .FirstOrDefaultAsync(a => a.FirmaId == firmaId.Value);
    }

    public Task<List<YedeklemeAyar>> ZamaniGelenleriGetirAsync(DateTime utcSimdi) =>
        _db.YedeklemeAyarlar
            .Include(a => a.Firma)
            .Where(a => a.AktifMi &&
                        a.SonrakiCalismaTarihi != null &&
                        a.SonrakiCalismaTarihi <= utcSimdi)
            .OrderBy(a => a.SonrakiCalismaTarihi)
            .ToListAsync();

    public async Task<YedeklemeAyar> EkleAsync(YedeklemeAyar kayit)
    {
        _db.YedeklemeAyarlar.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task GuncelleAsync(YedeklemeAyar kayit)
    {
        _db.YedeklemeAyarlar.Update(kayit);
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(YedeklemeAyar kayit)
    {
        _db.YedeklemeAyarlar.Remove(kayit);
        await _db.SaveChangesAsync();
    }
}
