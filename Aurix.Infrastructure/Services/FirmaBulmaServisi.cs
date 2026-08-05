using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public interface IFirmaBulmaServisi
{
    Task<Firma?> AltAlanAdinaGoreBulAsync(string altAlanAdi);
    Task<bool> LisansGecerliMiAsync(int firmaId);
}

public class FirmaBulmaServisi : IFirmaBulmaServisi
{
    private readonly AurixMerkezDbContext _db;

    public FirmaBulmaServisi(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<Firma?> AltAlanAdinaGoreBulAsync(string altAlanAdi)
    {
        var anahtar = altAlanAdi.Trim().ToLowerInvariant();
        return await _db.Firma
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.AltAlanAdi.ToLower() == anahtar);
    }

    public async Task<bool> LisansGecerliMiAsync(int firmaId)
    {
        var bugun = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        return await _db.Lisans
            .AsNoTracking()
            .AnyAsync(l =>
                l.FirmaId == firmaId &&
                l.AktifMi &&
                l.BaslangicTarihi <= bugun &&
                l.BitisTarihi >= bugun);
    }
}
