using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface ISistemLogRepository
{
    Task<SayfalamaYanit<SistemLogDto>> ListeleSayfaliAsync(SistemLogFiltreDto filtre);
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

    public async Task<SayfalamaYanit<SistemLogDto>> ListeleSayfaliAsync(SistemLogFiltreDto filtre)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        var sorgu = Filtrele(_db.SistemLog.AsNoTracking(), filtre)
            .OrderByDescending(l => l.OlusturmaTarihi)
            .ThenByDescending(l => l.Id);

        var toplam = await sorgu.CountAsync();
        var veriler = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .Select(l => new SistemLogDto
            {
                Id = l.Guid,
                FirmaId = l.FirmaId,
                FirmaAdi = l.Firma != null ? l.Firma.FirmaAdi : null,
                KullaniciId = l.KullaniciId,
                KullaniciAdi = l.KullaniciAdi,
                Islem = l.Islem,
                Modul = l.Modul,
                Aciklama = l.Aciklama,
                IpAdresi = l.IpAdresi,
                TarayiciBilgisi = l.TarayiciBilgisi,
                BasariliMi = l.BasariliMi,
                OlusturmaTarihi = l.OlusturmaTarihi
            })
            .ToListAsync();

        return SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }

    public async Task<List<SistemLog>> ListeleAsync(SistemLogFiltreDto filtre)
    {
        var adet = filtre.Adet < 1 ? 1 : Math.Min(filtre.Adet, SayfalamaYardimcisi.MaksimumSayfaBoyutu);
        return await Filtrele(_db.SistemLog.AsNoTracking(), filtre)
            .OrderByDescending(l => l.OlusturmaTarihi)
            .ThenByDescending(l => l.Id)
            .Take(adet)
            .Select(l => new SistemLog
            {
                Id = l.Id,
                Guid = l.Guid,
                FirmaId = l.FirmaId,
                KullaniciId = l.KullaniciId,
                KullaniciAdi = l.KullaniciAdi,
                Islem = l.Islem,
                Modul = l.Modul,
                Aciklama = l.Aciklama,
                IpAdresi = l.IpAdresi,
                TarayiciBilgisi = l.TarayiciBilgisi,
                BasariliMi = l.BasariliMi,
                OlusturmaTarihi = l.OlusturmaTarihi
            })
            .ToListAsync();
    }

    private static IQueryable<SistemLog> Filtrele(IQueryable<SistemLog> sorgu, SistemLogFiltreDto filtre)
    {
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

        if (filtre.KullaniciIslemleriMi)
        {
            sorgu = sorgu.Where(l => l.Modul != "Hata" && l.KullaniciAdi != "");
        }

        if (filtre.BasariliMi.HasValue)
        {
            sorgu = sorgu.Where(l => l.BasariliMi == filtre.BasariliMi.Value);
        }

        return sorgu;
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
