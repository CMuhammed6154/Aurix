using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IGuncellemeRepository
{
    Task<SayfalamaYanit<Guncelleme>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu);
    Task<Guncelleme?> GetirAsync(int id);
    Task<Guncelleme> EkleAsync(Guncelleme kayit);
    Task GuncelleAsync(Guncelleme kayit);
}

public class GuncellemeRepository : IGuncellemeRepository
{
    private readonly AurixMerkezDbContext _db;

    public GuncellemeRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<SayfalamaYanit<Guncelleme>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu)
    {
        var sorgu = _db.Guncelleme
            .AsNoTracking()
            .OrderByDescending(g => g.YayinTarihi)
            .ThenByDescending(g => g.Id);
        return await SayfalamaEfYardimcisi.SorgulaAsync(sorgu, sayfa, sayfaBoyutu);
    }

    public async Task<Guncelleme?> GetirAsync(int id)
    {
        return await _db.Guncelleme.FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Guncelleme> EkleAsync(Guncelleme kayit)
    {
        _db.Guncelleme.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task GuncelleAsync(Guncelleme kayit)
    {
        _db.Guncelleme.Update(kayit);
        await _db.SaveChangesAsync();
    }
}
