using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IHataLogRepository
{
    Task<SayfalamaYanit<HataLogDto>> ListeleSayfaliAsync(HataLogFiltreDto filtre);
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

    public async Task<SayfalamaYanit<HataLogDto>> ListeleSayfaliAsync(HataLogFiltreDto filtre)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        var sorgu = Filtrele(_db.HataLoglari.AsNoTracking(), filtre)
            .OrderByDescending(h => h.OlusturmaTarihi);

        var toplam = await sorgu.CountAsync();
        var veriler = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .Select(h => new HataLogDto
            {
                Id = h.Id,
                FirmaId = h.FirmaId,
                FirmaAdi = h.Firma != null ? h.Firma.FirmaAdi : null,
                KullaniciId = h.KullaniciId,
                HataKodu = h.HataKodu,
                HataMesaji = h.HataMesaji,
                StackTrace = null,
                RequestUrl = h.RequestUrl,
                HttpMethod = h.HttpMethod,
                IpAdresi = h.IpAdresi,
                OlusturmaTarihi = h.OlusturmaTarihi,
                Durum = h.Durum
            })
            .ToListAsync();

        return SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }

    public async Task<List<HataLog>> ListeleAsync(HataLogFiltreDto filtre)
    {
        var adet = Math.Clamp(filtre.Adet <= 0 ? 20 : filtre.Adet, 1, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        return await Filtrele(_db.HataLoglari.AsNoTracking(), filtre)
            .OrderByDescending(h => h.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    private static IQueryable<HataLog> Filtrele(IQueryable<HataLog> sorgu, HataLogFiltreDto filtre)
    {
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

        return sorgu;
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
