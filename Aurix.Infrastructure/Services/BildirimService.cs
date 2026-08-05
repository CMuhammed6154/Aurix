using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public interface IBildirimService
{
    Task<BildirimListeDto> ListeleAsync(int? firmaId, int? kullaniciId);
    Task<BildirimListeDto> YonetimListeleAsync();
    Task<(BildirimDto? Bildirim, string? Hata)> OkunduYapAsync(Guid id, int? firmaId, int? kullaniciId);
    Task<int> TumuOkunduYapAsync(int? firmaId, int? kullaniciId);
    Task<(BildirimOlusturSonucDto? Sonuc, string? Hata)> OlusturAsync(
        BildirimOlusturDto dto,
        bool adminKaynakliMi = false,
        bool duyuruMu = false);
    Task<(bool Basarili, string? Hata)> PasifYapAsync(Guid id, int? firmaId, int? kullaniciId);
}

public class BildirimService : IBildirimService
{
    private readonly IBildirimRepository _repository;
    private readonly AurixMerkezDbContext _db;

    public BildirimService(IBildirimRepository repository, AurixMerkezDbContext db)
    {
        _repository = repository;
        _db = db;
    }

    public async Task<BildirimListeDto> ListeleAsync(int? firmaId, int? kullaniciId)
    {
        var liste = await _repository.ListeleAsync(firmaId, kullaniciId);
        var okunmamis = await _repository.OkunmamisSayisiAsync(firmaId, kullaniciId);

        return new BildirimListeDto
        {
            Ogeler = liste.Select(DtoCevir).ToList(),
            OkunmamisSayisi = okunmamis
        };
    }

    public async Task<BildirimListeDto> YonetimListeleAsync()
    {
        var liste = await _repository.YonetimListeleAsync();
        return new BildirimListeDto
        {
            Ogeler = liste.Select(DtoCevir).ToList(),
            OkunmamisSayisi = liste.Count(b => !b.OkunduMu)
        };
    }

    public async Task<(BildirimDto? Bildirim, string? Hata)> OkunduYapAsync(
        Guid id,
        int? firmaId,
        int? kullaniciId)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (null, "Bildirim bulunamadı.");
        }

        if (!ErisimVarMi(kayit, firmaId, kullaniciId))
        {
            return (null, "Bu bildirime erişim yetkiniz yok.");
        }

        if (!kayit.OkunduMu)
        {
            kayit.OkunduMu = true;
            kayit.OkunmaTarihi = DateTime.UtcNow;
            await _repository.GuncelleAsync(kayit);
        }

        return (DtoCevir(kayit), null);
    }

    public Task<int> TumuOkunduYapAsync(int? firmaId, int? kullaniciId)
    {
        return _repository.TumuOkunduYapAsync(firmaId, kullaniciId);
    }

    public async Task<(BildirimOlusturSonucDto? Sonuc, string? Hata)> OlusturAsync(
        BildirimOlusturDto dto,
        bool adminKaynakliMi = false,
        bool duyuruMu = false)
    {
        if (string.IsNullOrWhiteSpace(dto.Baslik))
        {
            return (null, "Bildirim başlığı zorunludur.");
        }

        var baslik = dto.Baslik.Trim();
        var mesaj = (dto.Mesaj ?? string.Empty).Trim();
        var tur = BildirimTurleri.Normalize(dto.BildirimTuru);
        var simdi = DateTime.UtcNow;

        if (dto.TumFirmalaraMi)
        {
            if (!adminKaynakliMi)
            {
                return (null, "Tüm firmalara yalnızca sistem yöneticisi duyuru gönderebilir.");
            }

            var firmaIds = await _db.Firma
                .AsNoTracking()
                .Where(f => f.AktifMi)
                .Select(f => f.Id)
                .ToListAsync();

            if (firmaIds.Count == 0)
            {
                return (null, "Aktif firma bulunamadı.");
            }

            var kayitlar = firmaIds.Select(fid => new Bildirim
            {
                Id = Guid.NewGuid(),
                FirmaId = fid,
                KullaniciId = null,
                Baslik = baslik,
                Mesaj = mesaj,
                BildirimTuru = tur,
                OkunduMu = false,
                OlusturmaTarihi = simdi,
                AktifMi = true,
                AdminKaynakliMi = true,
                DuyuruMu = duyuruMu
            }).ToList();

            await _repository.EkleCokluAsync(kayitlar);
            return (new BildirimOlusturSonucDto
            {
                Bildirim = DtoCevir(kayitlar[0]),
                Adet = kayitlar.Count
            }, null);
        }

        if (adminKaynakliMi && dto.FirmaId.HasValue)
        {
            var firmaVar = await _db.Firma.AsNoTracking()
                .AnyAsync(f => f.Id == dto.FirmaId.Value && f.AktifMi);
            if (!firmaVar)
            {
                return (null, "Seçilen firma bulunamadı veya pasif.");
            }
        }

        if (!adminKaynakliMi && !dto.FirmaId.HasValue)
        {
            return (null, "Firma duyurusu için firma bilgisi zorunludur.");
        }

        var kayit = new Bildirim
        {
            Id = Guid.NewGuid(),
            FirmaId = dto.FirmaId,
            KullaniciId = dto.KullaniciId,
            Baslik = baslik,
            Mesaj = mesaj,
            BildirimTuru = tur,
            OkunduMu = false,
            OlusturmaTarihi = simdi,
            AktifMi = true,
            AdminKaynakliMi = adminKaynakliMi,
            DuyuruMu = duyuruMu
        };

        await _repository.EkleAsync(kayit);
        return (new BildirimOlusturSonucDto
        {
            Bildirim = DtoCevir(kayit),
            Adet = 1
        }, null);
    }

    public async Task<(bool Basarili, string? Hata)> PasifYapAsync(
        Guid id,
        int? firmaId,
        int? kullaniciId)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null || !kayit.AktifMi)
        {
            return (false, "Bildirim bulunamadı.");
        }

        if (!ErisimVarMi(kayit, firmaId, kullaniciId))
        {
            return (false, "Bu bildirime erişim yetkiniz yok.");
        }

        kayit.AktifMi = false;
        await _repository.GuncelleAsync(kayit);
        return (true, null);
    }

    private static bool ErisimVarMi(Bildirim kayit, int? firmaId, int? kullaniciId)
    {
        if (firmaId.HasValue)
        {
            // Firma: yalnızca kendi duyurularını (admin + firma kaynaklı) okuyabilir/pasifleştirebilir
            return kayit.FirmaId == firmaId.Value &&
                   (kayit.KullaniciId == null || kayit.KullaniciId == kullaniciId);
        }

        // Admin: yalnızca kendi gönderdiği (AdminKaynakliMi) kayıtlar
        return kayit.AdminKaynakliMi &&
               (kayit.KullaniciId == null || kayit.KullaniciId == kullaniciId);
    }

    private static BildirimDto DtoCevir(Bildirim kayit)
    {
        return new BildirimDto
        {
            Id = kayit.Id,
            FirmaId = kayit.FirmaId,
            KullaniciId = kayit.KullaniciId,
            Baslik = kayit.Baslik,
            Mesaj = kayit.Mesaj,
            BildirimTuru = kayit.BildirimTuru,
            OkunduMu = kayit.OkunduMu,
            OlusturmaTarihi = kayit.OlusturmaTarihi,
            OkunmaTarihi = kayit.OkunmaTarihi,
            AktifMi = kayit.AktifMi,
            AdminKaynakliMi = kayit.AdminKaynakliMi,
            DuyuruMu = kayit.DuyuruMu
        };
    }
}
