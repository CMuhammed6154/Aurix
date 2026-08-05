using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public interface IGuncellemeYonetimServisi
{
    Task<SayfalamaYanit<GuncellemeDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20);
    Task<GuncellemeDto?> GetirAsync(int id);
    Task<GuncellemeDto> OlusturAsync(GuncellemeOlusturDto dto);
    Task<GuncellemeDto?> GuncelleAsync(int id, GuncellemeGuncelleDto dto);
    Task<GuncellemeDto?> PasifYapAsync(int id);
}

public class GuncellemeYonetimServisi : IGuncellemeYonetimServisi
{
    private readonly IGuncellemeRepository _repository;

    public GuncellemeYonetimServisi(IGuncellemeRepository repository)
    {
        _repository = repository;
    }

    public async Task<SayfalamaYanit<GuncellemeDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20)
    {
        var sayfaSonuc = await _repository.ListeleSayfaliAsync(sayfa, sayfaBoyutu);
        return new SayfalamaYanit<GuncellemeDto>
        {
            ToplamKayit = sayfaSonuc.ToplamKayit,
            Sayfa = sayfaSonuc.Sayfa,
            SayfaBoyutu = sayfaSonuc.SayfaBoyutu,
            ToplamSayfa = sayfaSonuc.ToplamSayfa,
            Veriler = sayfaSonuc.Veriler.Select(DtoyaCevir).ToList()
        };
    }

    public async Task<GuncellemeDto?> GetirAsync(int id)
    {
        var kayit = await _repository.GetirAsync(id);
        return kayit is null ? null : DtoyaCevir(kayit);
    }

    public async Task<GuncellemeDto> OlusturAsync(GuncellemeOlusturDto dto)
    {
        var kayit = new Guncelleme
        {
            Versiyon = dto.Versiyon.Trim(),
            YayinTarihi = dto.YayinTarihi,
            Aciklama = dto.Aciklama?.Trim() ?? string.Empty,
            AktifMi = dto.AktifMi
        };
        await _repository.EkleAsync(kayit);
        return DtoyaCevir(kayit);
    }

    public async Task<GuncellemeDto?> GuncelleAsync(int id, GuncellemeGuncelleDto dto)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return null;
        }

        kayit.Versiyon = dto.Versiyon.Trim();
        kayit.YayinTarihi = dto.YayinTarihi;
        kayit.Aciklama = dto.Aciklama?.Trim() ?? string.Empty;
        kayit.AktifMi = dto.AktifMi;
        await _repository.GuncelleAsync(kayit);
        return DtoyaCevir(kayit);
    }

    public async Task<GuncellemeDto?> PasifYapAsync(int id)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return null;
        }

        kayit.AktifMi = false;
        await _repository.GuncelleAsync(kayit);
        return DtoyaCevir(kayit);
    }

    private static GuncellemeDto DtoyaCevir(Guncelleme kayit)
    {
        return new GuncellemeDto
        {
            Id = kayit.Id,
            Versiyon = kayit.Versiyon,
            YayinTarihi = kayit.YayinTarihi,
            Aciklama = kayit.Aciklama,
            AktifMi = kayit.AktifMi
        };
    }
}
