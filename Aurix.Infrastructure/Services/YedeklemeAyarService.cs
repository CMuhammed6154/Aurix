using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public interface IYedeklemeAyarService
{
    Task<List<YedeklemeAyarDto>> ListeleAsync();
    Task<(YedeklemeAyarDto? Kayit, string? Hata)> KaydetAsync(YedeklemeAyarKaydetDto dto);
    Task<(YedeklemeAyarDto? Kayit, string? Hata)> GuncelleAsync(Guid id, YedeklemeAyarKaydetDto dto);
    Task<(bool Basarili, string? Hata)> SilAsync(Guid id);
    Task<List<YedeklemeAyar>> ZamaniGelenleriGetirAsync(DateTime utcSimdi);
    Task ZamanDamgasiGuncelleAsync(YedeklemeAyar ayar, DateTime utcSimdi);
}

public class YedeklemeAyarService : IYedeklemeAyarService
{
    private readonly IYedeklemeAyarRepository _repository;
    private readonly AurixMerkezDbContext _db;

    public YedeklemeAyarService(IYedeklemeAyarRepository repository, AurixMerkezDbContext db)
    {
        _repository = repository;
        _db = db;
    }

    public async Task<List<YedeklemeAyarDto>> ListeleAsync()
    {
        var liste = await _repository.ListeleAsync();
        return liste.Select(DtoCevir).ToList();
    }

    public async Task<(YedeklemeAyarDto? Kayit, string? Hata)> KaydetAsync(YedeklemeAyarKaydetDto dto)
    {
        var (firmaId, hata) = await FirmaDogrulaAsync(dto.FirmaId);
        if (hata is not null) return (null, hata);

        var mevcut = await _repository.GetirFirmaIcinAsync(firmaId);
        if (mevcut is not null)
        {
            return (null, "Bu hedef için zaten bir yedekleme ayarı var. Güncelleyin.");
        }

        if (!SaatParse(dto.CalismaSaati, out var saat))
        {
            return (null, "Çalışma saati HH:mm formatında olmalıdır.");
        }

        var saklama = Math.Clamp(dto.SaklamaGunSayisi <= 0 ? 30 : dto.SaklamaGunSayisi, 1, 3650);
        var periyot = YedeklemePeriyotlari.Normalize(dto.YedeklemePeriyodu);
        var simdi = DateTime.UtcNow;

        var kayit = new YedeklemeAyar
        {
            Id = Guid.NewGuid(),
            FirmaId = firmaId,
            AktifMi = dto.AktifMi,
            YedeklemePeriyodu = periyot,
            CalismaSaati = saat,
            SaklamaGunSayisi = saklama,
            SonrakiCalismaTarihi = dto.AktifMi
                ? SonrakiCalismaHesapla(simdi, saat, periyot, ilkMi: true)
                : null
        };

        await _repository.EkleAsync(kayit);
        return (DtoCevir(await _repository.GetirAsync(kayit.Id) ?? kayit), null);
    }

    public async Task<(YedeklemeAyarDto? Kayit, string? Hata)> GuncelleAsync(
        Guid id,
        YedeklemeAyarKaydetDto dto)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null) return (null, "Yedekleme ayarı bulunamadı.");

        if (!SaatParse(dto.CalismaSaati, out var saat))
        {
            return (null, "Çalışma saati HH:mm formatında olmalıdır.");
        }

        kayit.AktifMi = dto.AktifMi;
        kayit.YedeklemePeriyodu = YedeklemePeriyotlari.Normalize(dto.YedeklemePeriyodu);
        kayit.CalismaSaati = saat;
        kayit.SaklamaGunSayisi = Math.Clamp(dto.SaklamaGunSayisi <= 0 ? 30 : dto.SaklamaGunSayisi, 1, 3650);
        kayit.SonrakiCalismaTarihi = dto.AktifMi
            ? SonrakiCalismaHesapla(DateTime.UtcNow, saat, kayit.YedeklemePeriyodu, ilkMi: true)
            : null;

        await _repository.GuncelleAsync(kayit);
        return (DtoCevir(await _repository.GetirAsync(kayit.Id) ?? kayit), null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(Guid id)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null) return (false, "Yedekleme ayarı bulunamadı.");
        await _repository.SilAsync(kayit);
        return (true, null);
    }

    public Task<List<YedeklemeAyar>> ZamaniGelenleriGetirAsync(DateTime utcSimdi) =>
        _repository.ZamaniGelenleriGetirAsync(utcSimdi);

    public async Task ZamanDamgasiGuncelleAsync(YedeklemeAyar ayar, DateTime utcSimdi)
    {
        ayar.SonCalismaTarihi = utcSimdi;
        ayar.SonrakiCalismaTarihi = SonrakiCalismaHesapla(
            utcSimdi,
            ayar.CalismaSaati,
            ayar.YedeklemePeriyodu,
            ilkMi: false);
        await _repository.GuncelleAsync(ayar);
    }

    public static DateTime SonrakiCalismaHesapla(
        DateTime utcReferans,
        TimeSpan calismaSaati,
        string periyot,
        bool ilkMi)
    {
        var aday = utcReferans.Date.Add(calismaSaati);
        if (ilkMi && aday <= utcReferans)
        {
            aday = aday.AddDays(1);
        }
        else if (!ilkMi)
        {
            aday = periyot switch
            {
                YedeklemePeriyotlari.Haftalik => aday.AddDays(7),
                YedeklemePeriyotlari.Aylik => aday.AddMonths(1),
                _ => aday.AddDays(1)
            };
            if (aday <= utcReferans)
            {
                aday = periyot switch
                {
                    YedeklemePeriyotlari.Haftalik => utcReferans.Date.Add(calismaSaati).AddDays(7),
                    YedeklemePeriyotlari.Aylik => utcReferans.Date.Add(calismaSaati).AddMonths(1),
                    _ => utcReferans.Date.Add(calismaSaati).AddDays(1)
                };
            }
        }

        return DateTime.SpecifyKind(aday, DateTimeKind.Utc);
    }

    private async Task<(int? FirmaId, string? Hata)> FirmaDogrulaAsync(int? firmaId)
    {
        if (firmaId is null || firmaId <= 0)
        {
            return (null, null);
        }

        var varMi = await _db.Firma.AsNoTracking().AnyAsync(f => f.Id == firmaId.Value);
        return varMi ? (firmaId.Value, null) : (null, "Firma bulunamadı.");
    }

    private static bool SaatParse(string? deger, out TimeSpan saat)
    {
        saat = default;
        if (string.IsNullOrWhiteSpace(deger)) return false;
        return TimeSpan.TryParseExact(deger.Trim(), @"hh\:mm", null, out saat)
            || TimeSpan.TryParse(deger.Trim(), out saat);
    }

    private static YedeklemeAyarDto DtoCevir(YedeklemeAyar a) => new()
    {
        Id = a.Id,
        FirmaId = a.FirmaId,
        FirmaAdi = a.FirmaId is null ? "Merkez (aurix_merkez)" : (a.Firma?.FirmaAdi ?? "—"),
        AktifMi = a.AktifMi,
        YedeklemePeriyodu = a.YedeklemePeriyodu,
        CalismaSaati = $"{(int)a.CalismaSaati.TotalHours:00}:{a.CalismaSaati.Minutes:00}",
        SonCalismaTarihi = a.SonCalismaTarihi,
        SonrakiCalismaTarihi = a.SonrakiCalismaTarihi,
        SaklamaGunSayisi = a.SaklamaGunSayisi
    };
}
