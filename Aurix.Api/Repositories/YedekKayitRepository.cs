using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Repositories;

public interface IYedekKayitRepository
{
    Task<List<YedekKayit>> ListeleAsync(YedekFiltreDto filtre);
    Task<YedekKayit?> GetirAsync(Guid id);
    Task<YedekKayit> EkleAsync(YedekKayit kayit);
    Task GuncelleAsync(YedekKayit kayit);
    Task SilAsync(YedekKayit kayit);
}

public class YedekKayitRepository : IYedekKayitRepository
{
    private readonly AurixMerkezDbContext _db;

    public YedekKayitRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<YedekKayit>> ListeleAsync(YedekFiltreDto filtre)
    {
        var adet = Math.Clamp(filtre.Adet <= 0 ? 100 : filtre.Adet, 1, 500);
        var sorgu = _db.YedekKayitlari
            .AsNoTracking()
            .Include(y => y.Firma)
            .AsQueryable();

        if (filtre.MerkezYedekleriMi)
        {
            sorgu = sorgu.Where(y => y.FirmaId == null);
        }
        else if (filtre.FirmaId.HasValue)
        {
            sorgu = sorgu.Where(y => y.FirmaId == filtre.FirmaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Durum))
        {
            var durum = filtre.Durum.Trim();
            sorgu = sorgu.Where(y => y.Durum == durum);
        }

        return await sorgu
            .OrderByDescending(y => y.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    public Task<YedekKayit?> GetirAsync(Guid id) =>
        _db.YedekKayitlari
            .Include(y => y.Firma)
            .FirstOrDefaultAsync(y => y.Id == id);

    public async Task<YedekKayit> EkleAsync(YedekKayit kayit)
    {
        _db.YedekKayitlari.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task GuncelleAsync(YedekKayit kayit)
    {
        _db.YedekKayitlari.Update(kayit);
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(YedekKayit kayit)
    {
        _db.YedekKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
    }
}
