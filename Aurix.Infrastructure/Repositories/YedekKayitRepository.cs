using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IYedekKayitRepository
{
    Task<SayfalamaYanit<YedekKayit>> ListeleSayfaliAsync(YedekFiltreDto filtre);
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

    public async Task<SayfalamaYanit<YedekKayit>> ListeleSayfaliAsync(YedekFiltreDto filtre)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        var sorgu = Filtrele(_db.YedekKayitlari.AsNoTracking().Include(y => y.Firma), filtre)
            .OrderByDescending(y => y.OlusturmaTarihi);

        var toplam = await sorgu.CountAsync();
        var veriler = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .ToListAsync();

        return SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }

    public async Task<List<YedekKayit>> ListeleAsync(YedekFiltreDto filtre)
    {
        var adet = Math.Clamp(filtre.Adet <= 0 ? 20 : filtre.Adet, 1, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        return await Filtrele(_db.YedekKayitlari.AsNoTracking(), filtre)
            .Include(y => y.Firma)
            .OrderByDescending(y => y.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    private static IQueryable<YedekKayit> Filtrele(IQueryable<YedekKayit> sorgu, YedekFiltreDto filtre)
    {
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

        return sorgu;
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
