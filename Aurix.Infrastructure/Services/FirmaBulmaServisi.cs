using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

/// <summary>Firmanın anlık (geçerli) lisans durumu — lisans yoksa/süresi dolmuşsa GecerliMi=false, Moduller boş.</summary>
public sealed class LisansDurumuSonucu
{
    public bool GecerliMi { get; init; }
    public IReadOnlyList<string> Moduller { get; init; } = [];
}

public interface IFirmaBulmaServisi
{
    Task<Firma?> AltAlanAdinaGoreBulAsync(string altAlanAdi);
    Task<bool> LisansGecerliMiAsync(int firmaId);

    /// <summary>
    /// Geçerli (aktif + tarih aralığında) lisansı ve paketin modül listesini birlikte döner.
    /// Modül bazlı erişim kısıtlaması (C-14) bu sonucu kullanır.
    /// </summary>
    Task<LisansDurumuSonucu> LisansDurumuAsync(int firmaId);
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

    public async Task<LisansDurumuSonucu> LisansDurumuAsync(int firmaId)
    {
        var bugun = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var lisans = await _db.Lisans
            .AsNoTracking()
            .Include(l => l.LisansPaketi)
            .Where(l =>
                l.FirmaId == firmaId &&
                l.AktifMi &&
                l.BaslangicTarihi <= bugun &&
                l.BitisTarihi >= bugun)
            .OrderByDescending(l => l.BitisTarihi)
            .FirstOrDefaultAsync();

        if (lisans is null)
        {
            return new LisansDurumuSonucu { GecerliMi = false, Moduller = [] };
        }

        var moduller = LisansModulYardimcisi.ListeyiCoz(lisans.LisansPaketi?.ModulListesi);
        return new LisansDurumuSonucu { GecerliMi = true, Moduller = moduller };
    }
}
