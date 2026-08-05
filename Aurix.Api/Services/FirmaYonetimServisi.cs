using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Aurix.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Services;

public class FirmaYonetimServisi : IFirmaYonetimServisi
{
    private readonly IFirmaRepository _firmaRepository;
    private readonly AurixMerkezDbContext _db;

    public FirmaYonetimServisi(IFirmaRepository firmaRepository, AurixMerkezDbContext db)
    {
        _firmaRepository = firmaRepository;
        _db = db;
    }

    public async Task<List<FirmaDto>> ListeleAsync()
    {
        var firmalar = await _firmaRepository.ListeleAsync();
        return firmalar.Select(DtoyaCevir).ToList();
    }

    public async Task<FirmaDto?> GetirAsync(int id)
    {
        var firma = await _firmaRepository.GetirAsync(id);
        return firma is null ? null : DtoyaCevir(firma);
    }

    public async Task<FirmaDetayDto?> GetirDetayAsync(int id)
    {
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
        if (firma is null)
        {
            return null;
        }

        var lisanslar = await _db.Lisans
            .AsNoTracking()
            .Include(l => l.LisansPaketi)
            .Where(l => l.FirmaId == id)
            .OrderByDescending(l => l.BitisTarihi)
            .Select(l => new FirmaLisansOzetDto
            {
                Id = l.Id,
                PaketAdi = l.LisansPaketi != null ? l.LisansPaketi.PaketAdi : string.Empty,
                BaslangicTarihi = l.BaslangicTarihi,
                BitisTarihi = l.BitisTarihi,
                MaxSubeSayisi = l.LisansPaketi != null ? l.LisansPaketi.MaksimumSubeSayisi : 0,
                AktifMi = l.AktifMi
            })
            .ToListAsync();

        var subeler = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == id)
            .OrderBy(s => s.SubeAdi)
            .Select(s => new FirmaSubeDto
            {
                Id = s.Id,
                Guid = s.Guid,
                FirmaId = s.FirmaId,
                SubeAdi = s.SubeAdi,
                SubeKodu = s.SubeKodu,
                YetkiliKisi = s.YetkiliKisi,
                Telefon = s.Telefon,
                Email = s.Email,
                Adres = s.Adres,
                Il = s.Il,
                Ilce = s.Ilce,
                PostaKodu = s.PostaKodu,
                VergiDairesi = s.VergiDairesi,
                VergiNo = s.VergiNo,
                AktifMi = s.AktifMi,
                OlusturmaTarihi = s.OlusturmaTarihi,
                GuncellemeTarihi = s.GuncellemeTarihi
            })
            .ToListAsync();

        return new FirmaDetayDto
        {
            Id = firma.Id,
            Guid = firma.Guid,
            FirmaAdi = firma.FirmaAdi,
            AltAlanAdi = firma.AltAlanAdi,
            VeritabaniAdi = firma.VeritabaniAdi,
            BaglantiBilgisiVarMi = !string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi),
            AktifMi = firma.AktifMi,
            OlusturmaTarihi = firma.OlusturmaTarihi,
            Lisanslar = lisanslar,
            Subeler = subeler
        };
    }

    public async Task<FirmaDto?> GuncelleAsync(int id, FirmaGuncelleDto dto)
    {
        var firma = await _firmaRepository.GetirAsync(id);
        if (firma is null)
        {
            return null;
        }

        firma.FirmaAdi = dto.FirmaAdi.Trim();
        firma.AltAlanAdi = dto.AltAlanAdi.Trim();
        firma.VeritabaniAdi = dto.VeritabaniAdi.Trim();
        if (dto.SifreliBaglantiBilgisi is not null)
        {
            firma.SifreliBaglantiBilgisi = dto.SifreliBaglantiBilgisi;
        }

        firma.AktifMi = dto.AktifMi;

        await _firmaRepository.GuncelleAsync(firma);
        return DtoyaCevir(firma);
    }

    public async Task<FirmaDto?> PasifYapAsync(int id)
    {
        var firma = await _firmaRepository.GetirAsync(id);
        if (firma is null)
        {
            return null;
        }

        firma.AktifMi = false;
        await _firmaRepository.GuncelleAsync(firma);
        return DtoyaCevir(firma);
    }

    public async Task<FirmaDto?> AktifYapAsync(int id)
    {
        var firma = await _firmaRepository.GetirAsync(id);
        if (firma is null)
        {
            return null;
        }

        firma.AktifMi = true;
        await _firmaRepository.GuncelleAsync(firma);
        return DtoyaCevir(firma);
    }

    private static FirmaDto DtoyaCevir(Firma firma)
    {
        return new FirmaDto
        {
            Id = firma.Id,
            Guid = firma.Guid,
            FirmaAdi = firma.FirmaAdi,
            AltAlanAdi = firma.AltAlanAdi,
            VeritabaniAdi = firma.VeritabaniAdi,
            SifreliBaglantiBilgisi = firma.SifreliBaglantiBilgisi,
            AktifMi = firma.AktifMi,
            OlusturmaTarihi = firma.OlusturmaTarihi
        };
    }
}
