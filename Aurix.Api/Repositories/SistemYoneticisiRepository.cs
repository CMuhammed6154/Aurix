using Aurix.Api.Data;
using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Repositories;

public class SistemYoneticisiRepository : ISistemYoneticisiRepository
{
    private readonly AurixMerkezDbContext _db;

    public SistemYoneticisiRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<SistemYoneticisi>> ListeleAsync()
    {
        return await _db.SistemYoneticisi
            .AsNoTracking()
            .OrderByDescending(y => y.OlusturmaTarihi)
            .ToListAsync();
    }

    public async Task<SistemYoneticisi?> GetirAsync(int id)
    {
        return await _db.SistemYoneticisi.FirstOrDefaultAsync(y => y.Id == id);
    }

    public async Task<bool> EmailKullaniliyorMuAsync(string email, int? haricId = null)
    {
        var sorgu = _db.SistemYoneticisi.AsQueryable()
            .Where(y => y.Email.ToLower() == email.ToLower());

        if (haricId.HasValue)
        {
            sorgu = sorgu.Where(y => y.Id != haricId.Value);
        }

        return await sorgu.AnyAsync();
    }

    public async Task<SistemYoneticisi> EkleAsync(SistemYoneticisi yonetici)
    {
        _db.SistemYoneticisi.Add(yonetici);
        await _db.SaveChangesAsync();
        return yonetici;
    }

    public async Task GuncelleAsync(SistemYoneticisi yonetici)
    {
        _db.SistemYoneticisi.Update(yonetici);
        await _db.SaveChangesAsync();
    }
}
