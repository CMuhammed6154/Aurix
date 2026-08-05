using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public class FirmaRepository : IFirmaRepository
{
    private readonly AurixMerkezDbContext _db;

    public FirmaRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<Firma>> ListeleAsync()
    {
        return await _db.Firma
            .AsNoTracking()
            .OrderByDescending(f => f.OlusturmaTarihi)
            .ToListAsync();
    }

    public async Task<Firma?> GetirAsync(int id)
    {
        return await _db.Firma.FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<Firma> EkleAsync(Firma firma)
    {
        _db.Firma.Add(firma);
        await _db.SaveChangesAsync();
        return firma;
    }

    public async Task GuncelleAsync(Firma firma)
    {
        _db.Firma.Update(firma);
        await _db.SaveChangesAsync();
    }

    public async Task KaydetAsync()
    {
        await _db.SaveChangesAsync();
    }
}
