using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface IBildirimRepository
{
    Task<List<Bildirim>> ListeleAsync(int? firmaId, int? kullaniciId, int limit = 50);
    Task<List<Bildirim>> YonetimListeleAsync(int limit = 50);
    Task<int> OkunmamisSayisiAsync(int? firmaId, int? kullaniciId);
    Task<Bildirim?> GetirAsync(Guid id);
    Task<Bildirim> EkleAsync(Bildirim kayit);
    Task EkleCokluAsync(IEnumerable<Bildirim> kayitlar);
    Task GuncelleAsync(Bildirim kayit);
    Task<int> TumuOkunduYapAsync(int? firmaId, int? kullaniciId);
}

public class BildirimRepository : IBildirimRepository
{
    private readonly AurixMerkezDbContext _db;

    public BildirimRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<List<Bildirim>> ListeleAsync(int? firmaId, int? kullaniciId, int limit = 50)
    {
        var adet = Math.Clamp(limit, 1, 100);
        return await HedefSorgu(firmaId, kullaniciId)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    public async Task<List<Bildirim>> YonetimListeleAsync(int limit = 50)
    {
        var adet = Math.Clamp(limit, 1, 100);
        // Yalnızca Admin panelinden gönderilenler (firma içi duyurular gizlenir)
        return await _db.Bildirimler
            .AsNoTracking()
            .Where(b => b.AktifMi && b.AdminKaynakliMi && b.DuyuruMu)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    public Task<int> OkunmamisSayisiAsync(int? firmaId, int? kullaniciId)
    {
        return HedefSorgu(firmaId, kullaniciId)
            .CountAsync(b => !b.OkunduMu);
    }

    public Task<Bildirim?> GetirAsync(Guid id)
    {
        return _db.Bildirimler.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Bildirim> EkleAsync(Bildirim kayit)
    {
        _db.Bildirimler.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task EkleCokluAsync(IEnumerable<Bildirim> kayitlar)
    {
        _db.Bildirimler.AddRange(kayitlar);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Bildirim kayit)
    {
        _db.Bildirimler.Update(kayit);
        await _db.SaveChangesAsync();
    }

    public async Task<int> TumuOkunduYapAsync(int? firmaId, int? kullaniciId)
    {
        var liste = await HedefSorgu(firmaId, kullaniciId)
            .Where(b => !b.OkunduMu)
            .ToListAsync();

        if (liste.Count == 0)
        {
            return 0;
        }

        var simdi = DateTime.UtcNow;
        foreach (var b in liste)
        {
            b.OkunduMu = true;
            b.OkunmaTarihi = simdi;
        }

        await _db.SaveChangesAsync();
        return liste.Count;
    }

    private IQueryable<Bildirim> HedefSorgu(int? firmaId, int? kullaniciId)
    {
        // Yalnızca duyuru formu / admin duyuru ile kaydedilenler
        var sorgu = _db.Bildirimler.AsQueryable()
            .Where(b => b.AktifMi && b.DuyuruMu);

        if (firmaId.HasValue)
        {
            sorgu = sorgu.Where(b =>
                b.FirmaId == firmaId.Value &&
                (b.KullaniciId == null || b.KullaniciId == kullaniciId));
        }
        else
        {
            sorgu = sorgu.Where(b =>
                b.FirmaId == null &&
                (b.KullaniciId == null || b.KullaniciId == kullaniciId));
        }

        return sorgu;
    }
}
