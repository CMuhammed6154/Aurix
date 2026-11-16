using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Services;

public class FirmaOlusturmaServisi : IFirmaOlusturmaServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly FirmaDatabaseOlusturucu _databaseOlusturucu;
    private readonly IFirmaSemaOlusturmaServisi _semaOlusturmaServisi;
    private readonly IFirmaDbMigrasyonServisi _migrasyonServisi;

    public FirmaOlusturmaServisi(
        AurixMerkezDbContext db,
        FirmaDatabaseOlusturucu databaseOlusturucu,
        IFirmaSemaOlusturmaServisi semaOlusturmaServisi,
        IFirmaDbMigrasyonServisi migrasyonServisi)
    {
        _db = db;
        _databaseOlusturucu = databaseOlusturucu;
        _semaOlusturmaServisi = semaOlusturmaServisi;
        _migrasyonServisi = migrasyonServisi;
    }

    public async Task<(FirmaDto? Firma, string? Hata)> OlusturAsync(FirmaOlusturDto dto)
    {
        var firmaAdi = dto.FirmaAdi.Trim();
        var altAlanAdi = dto.AltAlanAdi.Trim().ToLowerInvariant();
        var ilkSubeAdi = string.IsNullOrWhiteSpace(dto.IlkSubeAdi) ? "Merkez" : dto.IlkSubeAdi.Trim();
        var yoneticiAdSoyad = dto.YoneticiAdSoyad.Trim();
        var yoneticiEmail = dto.YoneticiEmail.Trim();
        var yoneticiSifre = dto.YoneticiSifre;

        if (dto.LisansPaketiId == Guid.Empty)
        {
            return (null, "Lisans paketi seçimi zorunludur.");
        }

        var paket = await _db.LisansPaketi
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == dto.LisansPaketiId && p.AktifMi);
        if (paket is null)
        {
            return (null, "Seçilen lisans paketi bulunamadı veya pasif.");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(altAlanAdi, "^[a-z][a-z0-9_]*$"))
        {
            return (null, "AltAlanAdi yalnızca küçük harf, rakam ve alt çizgi içerebilir; harfle başlamalıdır.");
        }

        if (string.IsNullOrWhiteSpace(yoneticiAdSoyad) ||
            string.IsNullOrWhiteSpace(yoneticiEmail) ||
            string.IsNullOrWhiteSpace(yoneticiSifre))
        {
            return (null, "İlk yönetici AdSoyad, Email ve Sifre zorunludur.");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(
                yoneticiEmail,
                @"^[^\s@]+@[^\s@]+\.[^\s@]+$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
        {
            return (null,
                "Geçersiz e-posta adresi. @ işareti içeren geçerli bir adres girin (örn. ornek@firma.com).");
        }

        var sifreHata = SifreYardimcisi.PolitikaKontrolEt(yoneticiSifre);
        if (sifreHata is not null)
        {
            return (null, sifreHata);
        }

        var veritabaniAdi = $"aurix_{altAlanAdi}";
        if (veritabaniAdi.Length > 63)
        {
            return (null, "Oluşturulan veritabanı adı çok uzun.");
        }

        if (await _db.Firma.AnyAsync(f => f.AltAlanAdi.ToLower() == altAlanAdi))
        {
            return (null, "Bu alt alan adı zaten kullanılıyor.");
        }

        if (await _db.Firma.AnyAsync(f => f.VeritabaniAdi.ToLower() == veritabaniAdi))
        {
            return (null, "Bu veritabanı adı zaten kayıtlı.");
        }

        var veritabaniOlusturuldu = false;
        int? firmaId = null;

        try
        {
            // 1-4. Merkez: Firma + Lisans + İlk Şube
            await using var transaction = await _db.Database.BeginTransactionAsync();

            var firma = new Firma
            {
                Guid = Guid.NewGuid(),
                FirmaAdi = firmaAdi,
                AltAlanAdi = altAlanAdi,
                VeritabaniAdi = veritabaniAdi,
                SifreliBaglantiBilgisi = null,
                AktifMi = true,
                OlusturmaTarihi = DateTime.UtcNow
            };

            _db.Firma.Add(firma);
            await _db.SaveChangesAsync();
            firmaId = firma.Id;

            var bugun = DateOnly.FromDateTime(DateTime.UtcNow);
            _db.Lisans.Add(new Lisans
            {
                Guid = Guid.NewGuid(),
                FirmaId = firma.Id,
                LisansPaketiId = paket.Id,
                BaslangicTarihi = bugun,
                BitisTarihi = bugun.AddYears(1),
                AktifMi = true,
                OlusturmaTarihi = DateTime.UtcNow
            });

            var sube = new FirmaSube
            {
                Guid = Guid.NewGuid(),
                FirmaId = firma.Id,
                SubeAdi = ilkSubeAdi,
                SubeKodu = "MRK",
                YetkiliKisi = string.Empty,
                Adres = string.Empty,
                Telefon = string.Empty,
                Email = string.Empty,
                Il = string.Empty,
                Ilce = string.Empty,
                PostaKodu = string.Empty,
                VergiDairesi = string.Empty,
                VergiNo = string.Empty,
                AktifMi = true,
                OlusturmaTarihi = DateTime.UtcNow
            };
            _db.FirmaSube.Add(sube);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            // 5-8. Firma DB + şema + yönetici + şube bağlama
            await _databaseOlusturucu.OlusturAsync(veritabaniAdi);
            veritabaniOlusturuldu = true;

            var baglantiDizesi = _databaseOlusturucu.BaglantiDizesiOlustur(veritabaniAdi);
            await _databaseOlusturucu.BaglantiTestiYapAsync(baglantiDizesi);

            await _semaOlusturmaServisi.SemayiKurAsync(
                baglantiDizesi,
                yoneticiAdSoyad,
                yoneticiEmail,
                yoneticiSifre,
                sube.Id,
                sube.Guid,
                sube.SubeAdi,
                sube.SubeKodu);

            await _migrasyonServisi.BaselineKaydetAsync(baglantiDizesi);

            firma.SifreliBaglantiBilgisi = BaglantiSifrelemeYardimcisi.Sifrele(baglantiDizesi);
            await _db.SaveChangesAsync();

            // Baseline sonrası tüm gömülü migration'lar (bkz. FirmaMigrasyonKayitDefteri.Gomulu)
            var migrasyon = await _migrasyonServisi.EksikleriUygulaAsync(firma.Id);
            var hedefVersiyon = FirmaMigrasyonKayitDefteri.HedefVersiyon();
            if (!migrasyon.Basarili || (migrasyon.DatabaseVersiyon ?? 0) < hedefVersiyon)
            {
                throw new InvalidOperationException(
                    migrasyon.HataMesaji
                    ?? $"Firma oluşturuldu ancak veritabanı migration'ları tamamlanamadı. Beklenen sürüm: {hedefVersiyon}, mevcut: {migrasyon.DatabaseVersiyon?.ToString() ?? "yok"}.");
            }

            return (new FirmaDto
            {
                Id = firma.Id,
                Guid = firma.Guid,
                FirmaAdi = firma.FirmaAdi,
                AltAlanAdi = firma.AltAlanAdi,
                VeritabaniAdi = firma.VeritabaniAdi,
                BaglantiVarMi = !string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi),
                AktifMi = firma.AktifMi,
                OlusturmaTarihi = firma.OlusturmaTarihi
            }, null);
        }
        catch (Exception ex)
        {
            if (veritabaniOlusturuldu)
            {
                try
                {
                    await _databaseOlusturucu.SilAsync(veritabaniAdi);
                }
                catch
                {
                    // Geri alma sırasında silme hatası ana hatayı gizlemesin.
                }
            }

            if (firmaId.HasValue)
            {
                try
                {
                    var subeler = await _db.FirmaSube.Where(s => s.FirmaId == firmaId.Value).ToListAsync();
                    if (subeler.Count > 0)
                    {
                        _db.FirmaSube.RemoveRange(subeler);
                    }

                    var lisanslar = await _db.Lisans.Where(l => l.FirmaId == firmaId.Value).ToListAsync();
                    if (lisanslar.Count > 0)
                    {
                        _db.Lisans.RemoveRange(lisanslar);
                    }

                    var firma = await _db.Firma.FirstOrDefaultAsync(f => f.Id == firmaId.Value);
                    if (firma is not null)
                    {
                        _db.Firma.Remove(firma);
                    }

                    await _db.SaveChangesAsync();
                }
                catch
                {
                    // Merkez geri alma hatası ana hatayı gizlemesin.
                }
            }

            return (null, $"Firma oluşturulamadı: {ex.Message}");
        }
    }
}
