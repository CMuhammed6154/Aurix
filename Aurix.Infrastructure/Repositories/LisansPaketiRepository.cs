using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface ILisansPaketiRepository
{
    Task<SayfalamaYanit<LisansPaketi>> ListeleSayfaliAsync(bool sadeceAktif, int sayfa, int sayfaBoyutu);
    Task<List<LisansPaketi>> ListeleAsync(bool sadeceAktif = false);
    Task<LisansPaketi?> GetirAsync(Guid id);
    Task<bool> PaketAdiVarMiAsync(string paketAdi, Guid? haricId = null);
    Task<LisansPaketi> EkleAsync(LisansPaketi paket);
    Task GuncelleAsync(LisansPaketi paket);
    Task<int> LisansSayisiAsync(Guid paketId);
    Task SilAsync(LisansPaketi paket);
}

public class LisansPaketiRepository : ILisansPaketiRepository
{
    private readonly AurixMerkezDbContext _db;

    public LisansPaketiRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<SayfalamaYanit<LisansPaketi>> ListeleSayfaliAsync(bool sadeceAktif, int sayfa, int sayfaBoyutu)
    {
        var sorgu = _db.LisansPaketi.AsNoTracking().AsQueryable();
        if (sadeceAktif)
        {
            sorgu = sorgu.Where(p => p.AktifMi);
        }

        return await SayfalamaEfYardimcisi.SorgulaAsync(sorgu.OrderBy(p => p.PaketAdi), sayfa, sayfaBoyutu);
    }

    /// <summary>İç kullanım (firma oluşturma vb.); HTTP listeleri ListeleSayfaliAsync kullanır.</summary>
    public async Task<List<LisansPaketi>> ListeleAsync(bool sadeceAktif = false)
    {
        var sorgu = _db.LisansPaketi.AsNoTracking().AsQueryable();
        if (sadeceAktif)
        {
            sorgu = sorgu.Where(p => p.AktifMi);
        }

        return await sorgu.OrderBy(p => p.PaketAdi).ToListAsync();
    }

    public async Task<LisansPaketi?> GetirAsync(Guid id)
    {
        return await _db.LisansPaketi.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> PaketAdiVarMiAsync(string paketAdi, Guid? haricId = null)
    {
        var sorgu = _db.LisansPaketi.Where(p => p.PaketAdi.ToLower() == paketAdi.ToLower());
        if (haricId.HasValue)
        {
            sorgu = sorgu.Where(p => p.Id != haricId.Value);
        }

        return await sorgu.AnyAsync();
    }

    public async Task<LisansPaketi> EkleAsync(LisansPaketi paket)
    {
        _db.LisansPaketi.Add(paket);
        await _db.SaveChangesAsync();
        return paket;
    }

    public async Task GuncelleAsync(LisansPaketi paket)
    {
        _db.LisansPaketi.Update(paket);
        await _db.SaveChangesAsync();
    }

    public async Task<int> LisansSayisiAsync(Guid paketId)
    {
        return await _db.Lisans.CountAsync(l => l.LisansPaketiId == paketId);
    }

    public async Task SilAsync(LisansPaketi paket)
    {
        _db.LisansPaketi.Remove(paket);
        await _db.SaveChangesAsync();
    }
}
