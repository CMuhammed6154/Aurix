using Aurix.Api.Data;
using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Repositories;

public class LisansRepository : ILisansRepository
{
    private readonly AurixMerkezDbContext _db;

    public LisansRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<Lisans>> ListeleAsync()
    {
        return await _db.Lisans
            .AsNoTracking()
            .Include(l => l.Firma)
            .Include(l => l.LisansPaketi)
            .OrderByDescending(l => l.BitisTarihi)
            .ToListAsync();
    }

    public async Task<Lisans?> GetirAsync(int id)
    {
        return await _db.Lisans
            .Include(l => l.Firma)
            .Include(l => l.LisansPaketi)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> FirmaVarMiAsync(int firmaId)
    {
        return await _db.Firma.AnyAsync(f => f.Id == firmaId);
    }

    public async Task<Lisans> EkleAsync(Lisans lisans)
    {
        _db.Lisans.Add(lisans);
        await _db.SaveChangesAsync();
        return lisans;
    }

    public async Task GuncelleAsync(Lisans lisans)
    {
        _db.Lisans.Update(lisans);
        await _db.SaveChangesAsync();
    }
}
