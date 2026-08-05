using Aurix.Infrastructure.Data;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public interface ISistemAyarRepository
{
    Task<SistemAyar> GetirVeyaOlusturAsync();
    Task GuncelleAsync(SistemAyar ayar);
}

public class SistemAyarRepository : ISistemAyarRepository
{
    private readonly AurixMerkezDbContext _db;

    public SistemAyarRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<SistemAyar> GetirVeyaOlusturAsync()
    {
        var ayar = await _db.SistemAyar.OrderBy(a => a.Id).FirstOrDefaultAsync();
        if (ayar is not null)
        {
            return ayar;
        }

        ayar = new SistemAyar
        {
            SistemAdi = "Aurix",
            Logo = string.Empty,
            VarsayilanLisansSuresi = 365
        };
        _db.SistemAyar.Add(ayar);
        await _db.SaveChangesAsync();
        return ayar;
    }

    public async Task GuncelleAsync(SistemAyar ayar)
    {
        _db.SistemAyar.Update(ayar);
        await _db.SaveChangesAsync();
    }
}
