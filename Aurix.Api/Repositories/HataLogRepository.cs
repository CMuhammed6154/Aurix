using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Repositories;

public interface IHataLogRepository
{
    Task<List<HataLog>> ListeleAsync(HataLogFiltreDto filtre);
    Task<HataLog?> GetirAsync(Guid id);
    Task<HataLog> EkleAsync(HataLog kayit);
    Task GuncelleAsync(HataLog kayit);
}

public class HataLogRepository : IHataLogRepository
{
    private readonly AurixMerkezDbContext _db;

    public HataLogRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<HataLog>> ListeleAsync(HataLogFiltreDto filtre)
    {
        var adet = Math.Clamp(filtre.Adet <= 0 ? 100 : filtre.Adet, 1, 500);
        var sorgu = _db.HataLoglari
            .AsNoTracking()
            .Include(h => h.Firma)
            .AsQueryable();

        if (filtre.BaslangicTarihi.HasValue)
        {
            sorgu = sorgu.Where(h => h.OlusturmaTarihi >= filtre.BaslangicTarihi.Value);
        }

        if (filtre.BitisTarihi.HasValue)
        {
            var bitis = filtre.BitisTarihi.Value.Date.AddDays(1);
            sorgu = sorgu.Where(h => h.OlusturmaTarihi < bitis);
        }

        if (filtre.FirmaId.HasValue)
        {
            sorgu = sorgu.Where(h => h.FirmaId == filtre.FirmaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtre.HataKodu))
        {
            var kod = filtre.HataKodu.Trim();
            sorgu = sorgu.Where(h => h.HataKodu == kod);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Durum))
        {
            var durum = filtre.Durum.Trim();
            sorgu = sorgu.Where(h => h.Durum == durum);
        }

        return await sorgu
            .OrderByDescending(h => h.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    public Task<HataLog?> GetirAsync(Guid id)
    {
        return _db.HataLoglari
            .Include(h => h.Firma)
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<HataLog> EkleAsync(HataLog kayit)
    {
        _db.HataLoglari.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task GuncelleAsync(HataLog kayit)
    {
        _db.HataLoglari.Update(kayit);
        await _db.SaveChangesAsync();
    }
}
