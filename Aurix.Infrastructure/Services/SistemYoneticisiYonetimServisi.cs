using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public class SistemYoneticisiYonetimServisi : ISistemYoneticisiYonetimServisi
{
    private readonly ISistemYoneticisiRepository _repository;

    public SistemYoneticisiYonetimServisi(ISistemYoneticisiRepository repository)
    {
        _repository = repository;
    }

    public async Task<SayfalamaYanit<SistemYoneticisiDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20)
    {
        var sayfaSonuc = await _repository.ListeleSayfaliAsync(sayfa, sayfaBoyutu);
        return new SayfalamaYanit<SistemYoneticisiDto>
        {
            ToplamKayit = sayfaSonuc.ToplamKayit,
            Sayfa = sayfaSonuc.Sayfa,
            SayfaBoyutu = sayfaSonuc.SayfaBoyutu,
            ToplamSayfa = sayfaSonuc.ToplamSayfa,
            Veriler = sayfaSonuc.Veriler.Select(DtoyaCevir).ToList()
        };
    }

    public async Task<SistemYoneticisiDto?> GetirAsync(int id)
    {
        var kayit = await _repository.GetirAsync(id);
        return kayit is null ? null : DtoyaCevir(kayit);
    }

    public async Task<(SistemYoneticisiDto? Kayit, string? Hata)> OlusturAsync(SistemYoneticisiOlusturDto dto)
    {
        var email = dto.Email.Trim();
        var sifreHata = SifreYardimcisi.PolitikaKontrolEt(dto.Sifre);
        if (sifreHata is not null)
        {
            return (null, sifreHata);
        }

        if (await _repository.EmailKullaniliyorMuAsync(email))
        {
            return (null, "Bu e-posta adresi zaten kayıtlı.");
        }

        var yonetici = new SistemYoneticisi
        {
            Guid = Guid.NewGuid(),
            AdSoyad = dto.AdSoyad.Trim(),
            Email = email,
            SifreHash = SifreYardimcisi.Hashle(dto.Sifre),
            AktifMi = dto.AktifMi,
            OlusturmaTarihi = DateTime.UtcNow
        };

        var kayit = await _repository.EkleAsync(yonetici);
        return (DtoyaCevir(kayit), null);
    }

    public async Task<(SistemYoneticisiDto? Kayit, string? Hata)> GuncelleAsync(int id, SistemYoneticisiGuncelleDto dto)
    {
        var yonetici = await _repository.GetirAsync(id);
        if (yonetici is null)
        {
            return (null, null);
        }

        var email = dto.Email.Trim();
        if (await _repository.EmailKullaniliyorMuAsync(email, id))
        {
            return (null, "Bu e-posta adresi zaten kayıtlı.");
        }

        yonetici.AdSoyad = dto.AdSoyad.Trim();
        yonetici.Email = email;
        yonetici.AktifMi = dto.AktifMi;

        if (!string.IsNullOrWhiteSpace(dto.Sifre))
        {
            var sifreHata = SifreYardimcisi.PolitikaKontrolEt(dto.Sifre);
            if (sifreHata is not null)
            {
                return (null, sifreHata);
            }

            yonetici.SifreHash = SifreYardimcisi.Hashle(dto.Sifre);
        }

        await _repository.GuncelleAsync(yonetici);
        return (DtoyaCevir(yonetici), null);
    }

    public async Task<SistemYoneticisiDto?> PasifYapAsync(int id)
    {
        var yonetici = await _repository.GetirAsync(id);
        if (yonetici is null)
        {
            return null;
        }

        yonetici.AktifMi = false;
        await _repository.GuncelleAsync(yonetici);
        return DtoyaCevir(yonetici);
    }

    private static SistemYoneticisiDto DtoyaCevir(SistemYoneticisi yonetici)
    {
        return new SistemYoneticisiDto
        {
            Id = yonetici.Id,
            Guid = yonetici.Guid,
            AdSoyad = yonetici.AdSoyad,
            Email = yonetici.Email,
            AktifMi = yonetici.AktifMi,
            OlusturmaTarihi = yonetici.OlusturmaTarihi
        };
    }
}
