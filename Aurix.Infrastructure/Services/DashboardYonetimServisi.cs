using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public class DashboardYonetimServisi : IDashboardYonetimServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly ISistemLogServisi _logServisi;

    public DashboardYonetimServisi(AurixMerkezDbContext db, ISistemLogServisi logServisi)
    {
        _db = db;
        _logServisi = logServisi;
    }

    public async Task<DashboardDto> GetirAsync()
    {
        var bugun = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var bitisSiniri = bugun.AddDays(30);

        var toplamFirma = await _db.Firma.CountAsync();
        var aktifFirma = await _db.Firma.CountAsync(f => f.AktifMi);
        var pasifFirma = await _db.Firma.CountAsync(f => !f.AktifMi);
        var toplamSistemYoneticisi = await _db.SistemYoneticisi.CountAsync();
        var aktifLisans = await _db.Lisans.CountAsync(l => l.AktifMi);

        var yaklasanLisanslar = await _db.Lisans
            .AsNoTracking()
            .Include(l => l.Firma)
            .Include(l => l.LisansPaketi)
            .Where(l => l.BitisTarihi >= bugun && l.BitisTarihi <= bitisSiniri)
            .OrderBy(l => l.BitisTarihi)
            .Select(l => new DashboardYaklasanLisansDto
            {
                FirmaId = l.FirmaId,
                FirmaAdi = l.Firma != null ? l.Firma.FirmaAdi : string.Empty,
                PaketAdi = l.LisansPaketi != null ? l.LisansPaketi.PaketAdi : string.Empty,
                BitisTarihi = l.BitisTarihi,
                AktifMi = l.AktifMi
            })
            .ToListAsync();

        var sonFirmalar = await _db.Firma
            .AsNoTracking()
            .OrderByDescending(f => f.OlusturmaTarihi)
            .Take(5)
            .Select(f => new DashboardSonFirmaDto
            {
                FirmaAdi = f.FirmaAdi,
                AltAlanAdi = f.AltAlanAdi,
                AktifMi = f.AktifMi,
                OlusturmaTarihi = f.OlusturmaTarihi
            })
            .ToListAsync();

        var sonIslemler = await _logServisi.ListeleAsync(10);

        return new DashboardDto
        {
            ToplamFirma = toplamFirma,
            AktifFirma = aktifFirma,
            PasifFirma = pasifFirma,
            ToplamSistemYoneticisi = toplamSistemYoneticisi,
            AktifLisans = aktifLisans,
            YaklasanLisanslar = yaklasanLisanslar,
            SonFirmalar = sonFirmalar,
            SonSistemIslemleri = sonIslemler
        };
    }
}
