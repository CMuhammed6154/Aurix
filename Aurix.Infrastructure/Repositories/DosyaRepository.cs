using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IDosyaRepository
{
    Task<DosyaBilgisi?> GetirAsync(Guid id);
    Task<DosyaBilgisi> EkleAsync(DosyaBilgisi kayit);
    Task GuncelleAsync(DosyaBilgisi kayit);
}

public class DosyaRepository : IDosyaRepository
{
    private readonly AurixMerkezDbContext _db;

    public DosyaRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public Task<DosyaBilgisi?> GetirAsync(Guid id)
    {
        return _db.DosyaBilgileri.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<DosyaBilgisi> EkleAsync(DosyaBilgisi kayit)
    {
        _db.DosyaBilgileri.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task GuncelleAsync(DosyaBilgisi kayit)
    {
        _db.DosyaBilgileri.Update(kayit);
        await _db.SaveChangesAsync();
    }
}
