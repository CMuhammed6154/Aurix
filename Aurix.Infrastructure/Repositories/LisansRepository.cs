using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Repositories;

public class LisansRepository : ILisansRepository
{
    private readonly AurixMerkezDbContext _db;

    public LisansRepository(AurixMerkezDbContext db)
    {
        _db = db;
    }

    public async Task<SayfalamaYanit<LisansDto>> ListeleSayfaliAsync(int sayfa, int sayfaBoyutu, int? firmaId = null)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var sorgu = _db.Lisans.AsNoTracking().AsQueryable();
        if (firmaId.HasValue)
        {
            sorgu = sorgu.Where(l => l.FirmaId == firmaId.Value);
        }

        sorgu = sorgu.OrderByDescending(l => l.BitisTarihi).ThenByDescending(l => l.Id);
        var toplam = await sorgu.CountAsync();
        var ham = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .Select(l => new
            {
                l.Id,
                l.Guid,
                l.FirmaId,
                FirmaAdi = l.Firma != null ? l.Firma.FirmaAdi : string.Empty,
                l.LisansPaketiId,
                PaketAdi = l.LisansPaketi != null ? l.LisansPaketi.PaketAdi : string.Empty,
                l.BaslangicTarihi,
                l.BitisTarihi,
                MaksimumKullaniciSayisi = l.LisansPaketi != null ? l.LisansPaketi.MaksimumKullaniciSayisi : 0,
                MaxSubeSayisi = l.LisansPaketi != null ? l.LisansPaketi.MaksimumSubeSayisi : 0,
                ModulRaw = l.LisansPaketi != null ? l.LisansPaketi.ModulListesi : null,
                l.AktifMi,
                l.OlusturmaTarihi
            })
            .ToListAsync();

        var veriler = ham.Select(l => new LisansDto
        {
            Id = l.Id,
            Guid = l.Guid,
            FirmaId = l.FirmaId,
            FirmaAdi = l.FirmaAdi,
            LisansPaketiId = l.LisansPaketiId,
            PaketAdi = l.PaketAdi,
            BaslangicTarihi = l.BaslangicTarihi,
            BitisTarihi = l.BitisTarihi,
            MaksimumKullaniciSayisi = l.MaksimumKullaniciSayisi,
            MaxSubeSayisi = l.MaxSubeSayisi,
            ModulListesi = LisansModulYardimcisi.ListeyiCoz(l.ModulRaw),
            AktifMi = l.AktifMi,
            OlusturmaTarihi = l.OlusturmaTarihi
        }).ToList();

        return SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }

    public async Task<Lisans?> GetirAsync(int id)
    {
        return await _db.Lisans
            .Include(l => l.Firma)
            .Include(l => l.LisansPaketi)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> FirmaVarMiAsync(int firmaId)
    {
        return await _db.Firma.AnyAsync(f => f.Id == firmaId);
    }

    public async Task<Lisans> EkleAsync(Lisans lisans)
    {
        _db.Lisans.Add(lisans);
        await _db.SaveChangesAsync();
        return lisans;
    }

    public async Task GuncelleAsync(Lisans lisans)
    {
        _db.Lisans.Update(lisans);
        await _db.SaveChangesAsync();
    }
}
