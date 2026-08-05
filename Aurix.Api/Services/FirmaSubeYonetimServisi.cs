using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Models;
using Aurix.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Services;

public interface IFirmaSubeYonetimServisi
{
    Task<List<FirmaSubeDto>> ListeleAsync(int? firmaId = null);
    Task<FirmaSubeDto?> GetirAsync(int id);
    Task<(FirmaSubeDto? Sube, string? Hata)> OlusturAsync(FirmaSubeOlusturDto dto);
    Task<(FirmaSubeDto? Sube, string? Hata)> GuncelleAsync(int id, FirmaSubeGuncelleDto dto);
    Task<(FirmaSubeDto? Sube, string? Hata)> AktifYapAsync(int id);
    Task<(FirmaSubeDto? Sube, string? Hata)> PasifYapAsync(int id);
}

public class FirmaSubeYonetimServisi : IFirmaSubeYonetimServisi
{
    private readonly IFirmaSubeRepository _repository;
    private readonly AurixMerkezDbContext _db;

    public FirmaSubeYonetimServisi(IFirmaSubeRepository repository, AurixMerkezDbContext db)
    {
        _repository = repository;
        _db = db;
    }

    public async Task<List<FirmaSubeDto>> ListeleAsync(int? firmaId = null)
    {
        var kayitlar = await _repository.ListeleAsync(firmaId);
        return kayitlar.Select(DtoyaCevir).ToList();
    }

    public async Task<FirmaSubeDto?> GetirAsync(int id)
    {
        var sube = await _repository.GetirAsync(id);
        return sube is null ? null : DtoyaCevir(sube);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> OlusturAsync(FirmaSubeOlusturDto dto)
    {
        if (dto.FirmaId <= 0 || !await _db.Firma.AnyAsync(f => f.Id == dto.FirmaId))
        {
            return (null, "Firma bulunamadı.");
        }

        var dogrulama = AlanlariDogrula(dto.SubeAdi, dto.SubeKodu);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var subeKodu = dto.SubeKodu.Trim();
        if (await _repository.SubeKoduVarMiAsync(dto.FirmaId, subeKodu))
        {
            return (null, "Bu şube kodu aynı firma içinde zaten kullanılıyor.");
        }

        if (dto.AktifMi)
        {
            var limitHata = await SubeLimitiKontrolEtAsync(dto.FirmaId);
            if (limitHata is not null)
            {
                return (null, limitHata);
            }
        }

        var sube = new FirmaSube
        {
            Guid = Guid.NewGuid(),
            FirmaId = dto.FirmaId,
            SubeAdi = dto.SubeAdi.Trim(),
            SubeKodu = subeKodu,
            YetkiliKisi = Temizle(dto.YetkiliKisi),
            Telefon = Temizle(dto.Telefon),
            Email = Temizle(dto.Email),
            Adres = Temizle(dto.Adres),
            Il = Temizle(dto.Il),
            Ilce = Temizle(dto.Ilce),
            PostaKodu = Temizle(dto.PostaKodu),
            VergiDairesi = Temizle(dto.VergiDairesi),
            VergiNo = Temizle(dto.VergiNo),
            AktifMi = dto.AktifMi,
            OlusturmaTarihi = DateTime.UtcNow
        };

        await _repository.EkleAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> GuncelleAsync(int id, FirmaSubeGuncelleDto dto)
    {
        var sube = await _repository.GetirAsync(id);
        if (sube is null)
        {
            return (null, null);
        }

        var dogrulama = AlanlariDogrula(dto.SubeAdi, dto.SubeKodu);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var subeKodu = dto.SubeKodu.Trim();
        if (await _repository.SubeKoduVarMiAsync(sube.FirmaId, subeKodu, id))
        {
            return (null, "Bu şube kodu aynı firma içinde zaten kullanılıyor.");
        }

        sube.SubeAdi = dto.SubeAdi.Trim();
        sube.SubeKodu = subeKodu;
        sube.YetkiliKisi = Temizle(dto.YetkiliKisi);
        sube.Telefon = Temizle(dto.Telefon);
        sube.Email = Temizle(dto.Email);
        sube.Adres = Temizle(dto.Adres);
        sube.Il = Temizle(dto.Il);
        sube.Ilce = Temizle(dto.Ilce);
        sube.PostaKodu = Temizle(dto.PostaKodu);
        sube.VergiDairesi = Temizle(dto.VergiDairesi);
        sube.VergiNo = Temizle(dto.VergiNo);
        sube.GuncellemeTarihi = DateTime.UtcNow;

        await _repository.GuncelleAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> AktifYapAsync(int id)
    {
        var sube = await _repository.GetirAsync(id);
        if (sube is null)
        {
            return (null, null);
        }

        if (sube.AktifMi)
        {
            return (DtoyaCevir(sube), null);
        }

        var limitHata = await SubeLimitiKontrolEtAsync(sube.FirmaId);
        if (limitHata is not null)
        {
            return (null, limitHata);
        }

        sube.AktifMi = true;
        sube.GuncellemeTarihi = DateTime.UtcNow;
        await _repository.GuncelleAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> PasifYapAsync(int id)
    {
        var sube = await _repository.GetirAsync(id);
        if (sube is null)
        {
            return (null, null);
        }

        if (!sube.AktifMi)
        {
            return (DtoyaCevir(sube), null);
        }

        sube.AktifMi = false;
        sube.GuncellemeTarihi = DateTime.UtcNow;
        await _repository.GuncelleAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    private async Task<string?> SubeLimitiKontrolEtAsync(int firmaId)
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
            .OrderByDescending(l => l.LisansPaketi!.MaksimumSubeSayisi)
            .FirstOrDefaultAsync();

        var maxSube = lisans?.LisansPaketi?.MaksimumSubeSayisi ?? 1;
        var aktifSayi = await _repository.AktifSubeSayisiAsync(firmaId);
        if (aktifSayi >= maxSube)
        {
            return "Şube limitiniz dolmuştur. Lisansınızı yükseltiniz.";
        }

        return null;
    }

    private static string? AlanlariDogrula(string? subeAdi, string? subeKodu)
    {
        if (string.IsNullOrWhiteSpace(subeAdi))
        {
            return "SubeAdi zorunludur.";
        }

        if (string.IsNullOrWhiteSpace(subeKodu))
        {
            return "SubeKodu zorunludur.";
        }

        return null;
    }

    private static string Temizle(string? deger) => deger?.Trim() ?? string.Empty;

    private static FirmaSubeDto DtoyaCevir(FirmaSube sube)
    {
        return new FirmaSubeDto
        {
            Id = sube.Id,
            Guid = sube.Guid,
            FirmaId = sube.FirmaId,
            SubeAdi = sube.SubeAdi,
            SubeKodu = sube.SubeKodu,
            YetkiliKisi = sube.YetkiliKisi,
            Telefon = sube.Telefon,
            Email = sube.Email,
            Adres = sube.Adres,
            Il = sube.Il,
            Ilce = sube.Ilce,
            PostaKodu = sube.PostaKodu,
            VergiDairesi = sube.VergiDairesi,
            VergiNo = sube.VergiNo,
            AktifMi = sube.AktifMi,
            OlusturmaTarihi = sube.OlusturmaTarihi,
            GuncellemeTarihi = sube.GuncellemeTarihi
        };
    }
}
