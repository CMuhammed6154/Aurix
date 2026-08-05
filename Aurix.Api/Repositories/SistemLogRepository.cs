using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Repositories;

public interface ISistemLogRepository
{
    Task<List<SistemLog>> ListeleAsync(SistemLogFiltreDto filtre);
    Task<SistemLog?> GetirByGuidAsync(Guid guid);
    Task EkleAsync(SistemLog kayit);
}

public class SistemLogRepository : ISistemLogRepository
{
    private readonly AurixMerkezDbContext _db;

    public SistemLogRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<SistemLog>> ListeleAsync(SistemLogFiltreDto filtre)
    {
        var adet = filtre.Adet < 1 ? 1 : Math.Min(filtre.Adet, 500);
        var sorgu = _db.SistemLog.AsNoTracking().Include(l => l.Firma).AsQueryable();

        if (filtre.BaslangicTarihi.HasValue)
        {
            sorgu = sorgu.Where(l => l.OlusturmaTarihi >= filtre.BaslangicTarihi.Value);
        }

        if (filtre.BitisTarihi.HasValue)
        {
            var bitis = filtre.BitisTarihi.Value.Date.AddDays(1);
            sorgu = sorgu.Where(l => l.OlusturmaTarihi < bitis);
        }

        if (filtre.FirmaId.HasValue)
        {
            sorgu = sorgu.Where(l => l.FirmaId == filtre.FirmaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Modul))
        {
            var modul = filtre.Modul.Trim();
            sorgu = sorgu.Where(l => l.Modul == modul);
        }

        if (filtre.KullaniciId.HasValue)
        {
            sorgu = sorgu.Where(l => l.KullaniciId == filtre.KullaniciId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtre.KullaniciAdi))
        {
            var ad = filtre.KullaniciAdi.Trim().ToLower();
            sorgu = sorgu.Where(l => l.KullaniciAdi.ToLower().Contains(ad));
        }

        if (filtre.BasariliMi.HasValue)
        {
            sorgu = sorgu.Where(l => l.BasariliMi == filtre.BasariliMi.Value);
        }

        return await sorgu
            .OrderByDescending(l => l.OlusturmaTarihi)
            .ThenByDescending(l => l.Id)
            .Take(adet)
            .ToListAsync();
    }

    public async Task<SistemLog?> GetirByGuidAsync(Guid guid)
    {
        return await _db.SistemLog
            .AsNoTracking()
            .Include(l => l.Firma)
            .FirstOrDefaultAsync(l => l.Guid == guid);
    }

    public async Task EkleAsync(SistemLog kayit)
    {
        _db.SistemLog.Add(kayit);
        await _db.SaveChangesAsync();
    }
}
