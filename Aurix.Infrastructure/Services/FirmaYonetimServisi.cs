using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public class FirmaYonetimServisi : IFirmaYonetimServisi
{
    private readonly IFirmaRepository _firmaRepository;
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaDbMigrasyonServisi _migrasyonServisi;

    public FirmaYonetimServisi(
        IFirmaRepository firmaRepository,
        AurixMerkezDbContext db,
        IFirmaDbMigrasyonServisi migrasyonServisi)
    {
        _firmaRepository = firmaRepository;
        _db = db;
        _migrasyonServisi = migrasyonServisi;
    }

    public async Task<SayfalamaYanit<FirmaDto>> ListeleAsync(
        int sayfa = 1,
        int sayfaBoyutu = 20,
        string? arama = null,
        bool? aktifMi = null)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var sorgu = _db.Firma.AsNoTracking().AsQueryable();

        if (aktifMi.HasValue)
        {
            sorgu = sorgu.Where(f => f.AktifMi == aktifMi.Value);
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var q = arama.Trim().ToLower();
            sorgu = sorgu.Where(f =>
                f.FirmaAdi.ToLower().Contains(q) ||
                f.AltAlanAdi.ToLower().Contains(q) ||
                f.VeritabaniAdi.ToLower().Contains(q));
        }

        sorgu = sorgu.OrderByDescending(f => f.OlusturmaTarihi);
        var toplam = await sorgu.CountAsync();
        var firmalar = await sorgu.Skip((s - 1) * b).Take(b).ToListAsync();
        if (firmalar.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<FirmaDto>(), toplam, s, b);
        }

        var firmaIds = firmalar.Select(f => f.Id).ToList();
        var bugun = DateOnly.FromDateTime(DateTime.UtcNow);

        // Yalnızca sayfadaki firmalar için lisans — N+1 yok, gereksiz Include yok
        var lisansOzet = await _db.Lisans
            .AsNoTracking()
            .Where(l => firmaIds.Contains(l.FirmaId))
            .Select(l => new
            {
                l.FirmaId,
                l.AktifMi,
                l.BaslangicTarihi,
                l.BitisTarihi,
                PaketAdi = l.LisansPaketi != null ? l.LisansPaketi.PaketAdi : null
            })
            .ToListAsync();

        var lisansMap = lisansOzet
            .GroupBy(l => l.FirmaId)
            .ToDictionary(
                g => g.Key,
                g => g
                    .OrderByDescending(l => l.AktifMi && l.BaslangicTarihi <= bugun && l.BitisTarihi >= bugun)
                    .ThenByDescending(l => l.AktifMi)
                    .ThenByDescending(l => l.BitisTarihi)
                    .First());

        var dtolar = firmalar.Select(f =>
        {
            var dto = DtoyaCevir(f);
            if (lisansMap.TryGetValue(f.Id, out var lisans))
            {
                dto.LisansPaketAdi = lisans.PaketAdi;
                dto.LisansBitisTarihi = lisans.BitisTarihi;
                dto.LisansAktifMi = lisans.AktifMi &&
                    lisans.BaslangicTarihi <= bugun &&
                    lisans.BitisTarihi >= bugun;
            }

            return dto;
        }).ToList();

        return SayfalamaYardimcisi.Olustur(dtolar, toplam, s, b);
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
            BaglantiVarMi = !string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi),
            AktifMi = firma.AktifMi,
            OlusturmaTarihi = firma.OlusturmaTarihi,
            Lisanslar = lisanslar,
            Subeler = subeler,
            VeritabaniDurum = await _migrasyonServisi.DurumGetirAsync(id)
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
        // SifreliBaglantiBilgisi istemciden yazılmaz; yalnızca backend yönetir.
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

    public async Task<(bool Basarili, string? Hata)> SilAsync(int id)
    {
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
        if (firma is null)
        {
            return (false, "Firma bulunamadı.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // Merkez bağımlı kayıtlar — PostgreSQL firma DB'sine dokunulmaz.
            await _db.Lisans.Where(l => l.FirmaId == id).ExecuteDeleteAsync();
            await _db.FirmaSube.Where(s => s.FirmaId == id).ExecuteDeleteAsync();
            await _db.DosyaBilgileri.Where(d => d.FirmaId == id).ExecuteDeleteAsync();
            await _db.Bildirimler.Where(b => b.FirmaId == id).ExecuteDeleteAsync();
            await _db.YedeklemeAyarlar.Where(a => a.FirmaId == id).ExecuteDeleteAsync();

            await _db.SistemLog
                .Where(l => l.FirmaId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.FirmaId, (int?)null));
            await _db.HataLoglari
                .Where(h => h.FirmaId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.FirmaId, (int?)null));
            await _db.YedekKayitlari
                .Where(y => y.FirmaId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.FirmaId, (int?)null));

            var silinen = await _db.Firma.Where(f => f.Id == id).ExecuteDeleteAsync();
            if (silinen == 0)
            {
                await tx.RollbackAsync();
                return (false, "Firma kaydı silinemedi.");
            }

            await tx.CommitAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            var detay = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Firma silinemedi: {detay}");
        }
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
            BaglantiVarMi = !string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi),
            AktifMi = firma.AktifMi,
            OlusturmaTarihi = firma.OlusturmaTarihi
        };
    }
}
