using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public interface IFirmaSubeYonetimServisi
{
    Task<SayfalamaYanit<FirmaSubeDto>> ListeleAsync(int? firmaId = null, int sayfa = 1, int sayfaBoyutu = 20);
    Task<FirmaSubeDto?> GetirAsync(int id);
    Task<FirmaSubeLisansLimitDto> LisansLimitGetirAsync(int firmaId);
    Task<(FirmaSubeDto? Sube, string? Hata)> OlusturAsync(FirmaSubeOlusturDto dto);
    Task<(FirmaSubeDto? Sube, string? Hata)> GuncelleAsync(int id, FirmaSubeGuncelleDto dto);
    Task<(FirmaSubeDto? Sube, string? Hata)> FirmaTarafindanGuncelleAsync(
        int firmaId,
        int subeId,
        FirmaSubeFirmaGuncelleDto dto);
    Task<(FirmaSubeDto? Sube, string? Hata)> AktifYapAsync(int id);
    Task<(FirmaSubeDto? Sube, string? Hata)> PasifYapAsync(int id);
}

public class FirmaSubeYonetimServisi : IFirmaSubeYonetimServisi
{
    private readonly IFirmaSubeRepository _repository;
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaSubeSenkronServisi _senkron;

    public FirmaSubeYonetimServisi(
        IFirmaSubeRepository repository,
        AurixMerkezDbContext db,
        IFirmaSubeSenkronServisi senkron)
    {
        _repository = repository;
        _db = db;
        _senkron = senkron;
    }

    public async Task<SayfalamaYanit<FirmaSubeDto>> ListeleAsync(
        int? firmaId = null,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        if (firmaId.HasValue && firmaId.Value > 0)
        {
            var senkronKayitlar = await _repository.ListeleAsync(firmaId);
            await FirmaDbSenkronizeEtAsync(firmaId.Value, senkronKayitlar);
        }

        var sayfaSonuc = await _repository.ListeleSayfaliAsync(firmaId, sayfa, sayfaBoyutu);
        return new SayfalamaYanit<FirmaSubeDto>
        {
            ToplamKayit = sayfaSonuc.ToplamKayit,
            Sayfa = sayfaSonuc.Sayfa,
            SayfaBoyutu = sayfaSonuc.SayfaBoyutu,
            ToplamSayfa = sayfaSonuc.ToplamSayfa,
            Veriler = sayfaSonuc.Veriler.Select(DtoyaCevir).ToList()
        };
    }

    public async Task<FirmaSubeDto?> GetirAsync(int id)
    {
        var sube = await _repository.GetirAsync(id);
        return sube is null ? null : DtoyaCevir(sube);
    }

    public async Task<FirmaSubeLisansLimitDto> LisansLimitGetirAsync(int firmaId)
    {
        var maxSube = await MaksimumSubeSayisiAlAsync(firmaId);
        var aktifSayi = await _repository.AktifSubeSayisiAsync(firmaId);
        var kalan = Math.Max(0, maxSube - aktifSayi);
        return new FirmaSubeLisansLimitDto
        {
            FirmaId = firmaId,
            AktifSubeSayisi = aktifSayi,
            MaksimumSubeSayisi = maxSube,
            KalanSubeHakki = kalan,
            YeniSubeAcilabilirMi = kalan > 0
        };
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

        // Aktif şube oluşturulacaksa lisans MaxSubeSayisi kontrolü zorunlu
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
        await FirmaDbYazAsync(sube);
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
        await FirmaDbYazAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    public async Task<(FirmaSubeDto? Sube, string? Hata)> FirmaTarafindanGuncelleAsync(
        int firmaId,
        int subeId,
        FirmaSubeFirmaGuncelleDto dto)
    {
        var sube = await _repository.GetirAsync(subeId);
        if (sube is null || sube.FirmaId != firmaId)
        {
            return (null, null);
        }

        // Firma: oluşturamaz / pasif-aktif yapamaz / kod değiştiremez — yalnızca iletişim alanları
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
        await FirmaDbYazAsync(sube);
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
        await FirmaDbYazAsync(sube);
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
        await FirmaDbYazAsync(sube);
        return (DtoyaCevir(sube), null);
    }

    private async Task FirmaDbYazAsync(FirmaSube sube)
    {
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == sube.FirmaId);
        if (firma is null)
        {
            return;
        }

        await _senkron.FirmaDbyeYazAsync(firma, sube);
    }

    private async Task FirmaDbSenkronizeEtAsync(int firmaId, List<FirmaSube> kayitlar)
    {
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is null || kayitlar.Count == 0)
        {
            return;
        }

        await _senkron.FirmaTumunuSenkronizeEtAsync(firma, kayitlar);
    }

    private async Task<string?> SubeLimitiKontrolEtAsync(int firmaId)
    {
        var maxSube = await MaksimumSubeSayisiAlAsync(firmaId);
        var aktifSayi = await _repository.AktifSubeSayisiAsync(firmaId);
        if (aktifSayi >= maxSube)
        {
            return
                $"Şube limiti dolu. Aktif şube: {aktifSayi}, lisans maksimum: {maxSube}. " +
                "Yeni aktif şube için Aurix Admin panelinden lisans yükseltin.";
        }

        return null;
    }

    private async Task<int> MaksimumSubeSayisiAlAsync(int firmaId)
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

        return lisans?.LisansPaketi?.MaksimumSubeSayisi ?? 1;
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
