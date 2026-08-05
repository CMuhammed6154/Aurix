using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IFirmaSubeRepository
{
    Task<SayfalamaYanit<FirmaSube>> ListeleSayfaliAsync(int? firmaId, int sayfa, int sayfaBoyutu);
    Task<List<FirmaSube>> ListeleAsync(int? firmaId = null);
    Task<List<FirmaSube>> FirmaSubeleriniListeleAsync(int firmaId);
    Task<FirmaSube?> GetirAsync(int id);
    Task<int> AktifSubeSayisiAsync(int firmaId);
    Task<bool> SubeKoduVarMiAsync(int firmaId, string subeKodu, int? haricId = null);
    Task<FirmaSube> EkleAsync(FirmaSube sube);
    Task GuncelleAsync(FirmaSube sube);
}

public class FirmaSubeRepository : IFirmaSubeRepository
{
    private readonly AurixMerkezDbContext _db;

    public FirmaSubeRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<SayfalamaYanit<FirmaSube>> ListeleSayfaliAsync(int? firmaId, int sayfa, int sayfaBoyutu)
    {
        var sorgu = _db.FirmaSube.AsNoTracking().AsQueryable();
        if (firmaId.HasValue)
        {
            sorgu = sorgu.Where(s => s.FirmaId == firmaId.Value);
        }

        sorgu = sorgu.OrderBy(s => s.FirmaId).ThenBy(s => s.SubeAdi);
        return await SayfalamaEfYardimcisi.SorgulaAsync(sorgu, sayfa, sayfaBoyutu);
    }

    /// <summary>İç senkron / iş kuralları için; HTTP listeleri ListeleSayfaliAsync kullanır.</summary>
    public async Task<List<FirmaSube>> ListeleAsync(int? firmaId = null)
    {
        var sorgu = _db.FirmaSube.AsNoTracking().AsQueryable();
        if (firmaId.HasValue)
        {
            sorgu = sorgu.Where(s => s.FirmaId == firmaId.Value);
        }

        return await sorgu
            .OrderBy(s => s.FirmaId)
            .ThenBy(s => s.SubeAdi)
            .ToListAsync();
    }

    public async Task<List<FirmaSube>> FirmaSubeleriniListeleAsync(int firmaId)
    {
        return await ListeleAsync(firmaId);
    }

    public async Task<FirmaSube?> GetirAsync(int id)
    {
        return await _db.FirmaSube.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> AktifSubeSayisiAsync(int firmaId)
    {
        return await _db.FirmaSube.CountAsync(s => s.FirmaId == firmaId && s.AktifMi);
    }

    public async Task<bool> SubeKoduVarMiAsync(int firmaId, string subeKodu, int? haricId = null)
    {
        var kod = subeKodu.Trim().ToLowerInvariant();
        var sorgu = _db.FirmaSube.AsNoTracking()
            .Where(s => s.FirmaId == firmaId && s.SubeKodu.ToLower() == kod);

        if (haricId.HasValue)
        {
            sorgu = sorgu.Where(s => s.Id != haricId.Value);
        }

        return await sorgu.AnyAsync();
    }

    public async Task<FirmaSube> EkleAsync(FirmaSube sube)
    {
        _db.FirmaSube.Add(sube);
        await _db.SaveChangesAsync();
        return sube;
    }

    public async Task GuncelleAsync(FirmaSube sube)
    {
        _db.FirmaSube.Update(sube);
        await _db.SaveChangesAsync();
    }
}
