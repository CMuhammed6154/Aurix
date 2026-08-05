using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Models;
using Aurix.Api.Repositories;
using Microsoft.AspNetCore.Http;

namespace Aurix.Api.Services;

public interface ISistemLogServisi
{
    Task<List<SistemLogDto>> ListeleAsync(SistemLogFiltreDto filtre);
    Task<List<SistemLogDto>> ListeleAsync(int adet = 100);
    Task<SistemLogDto?> GetirAsync(Guid id);
    Task<List<SistemLogDto>> FirmaLoglariAsync(int firmaId, int adet = 200);
    Task EkleAsync(SistemLogEkleDto dto);
    Task EkleAsync(int? kullaniciId, string islem, string aciklama, int? firmaId = null, bool basariliMi = true);
}

public class SistemLogServisi : ISistemLogServisi
{
    private readonly ISistemLogRepository _repository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SistemLogServisi(
        ISistemLogRepository repository,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<SistemLogDto>> ListeleAsync(SistemLogFiltreDto filtre)
    {
        var kayitlar = await _repository.ListeleAsync(filtre);
        return kayitlar.Select(DtoyaCevir).ToList();
    }

    public Task<List<SistemLogDto>> ListeleAsync(int adet = 100)
    {
        return ListeleAsync(new SistemLogFiltreDto { Adet = adet });
    }

    public async Task<SistemLogDto?> GetirAsync(Guid id)
    {
        var kayit = await _repository.GetirByGuidAsync(id);
        return kayit is null ? null : DtoyaCevir(kayit);
    }

    public Task<List<SistemLogDto>> FirmaLoglariAsync(int firmaId, int adet = 200)
    {
        return ListeleAsync(new SistemLogFiltreDto
        {
            FirmaId = firmaId,
            Adet = adet
        });
    }

    public async Task EkleAsync(SistemLogEkleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Islem))
        {
            return;
        }

        var context = _httpContextAccessor.HttpContext;
        var kullaniciId = dto.KullaniciId ?? KimlikYardimcisi.SistemYoneticisiIdAl(context?.User);
        var kullaniciAdi = dto.KullaniciAdi?.Trim()
            ?? KimlikYardimcisi.AdSoyadAl(context?.User)
            ?? string.Empty;

        await _repository.EkleAsync(new SistemLog
        {
            Guid = Guid.NewGuid(),
            FirmaId = dto.FirmaId,
            KullaniciId = kullaniciId,
            KullaniciAdi = kullaniciAdi,
            Islem = dto.Islem.Trim(),
            Modul = string.IsNullOrWhiteSpace(dto.Modul)
                ? SistemLogYardimcisi.ModulAl(dto.Islem)
                : dto.Modul.Trim(),
            Aciklama = dto.Aciklama?.Trim() ?? string.Empty,
            IpAdresi = string.IsNullOrWhiteSpace(dto.IpAdresi)
                ? SistemLogYardimcisi.IpAdresiAl(context)
                : dto.IpAdresi.Trim(),
            TarayiciBilgisi = string.IsNullOrWhiteSpace(dto.TarayiciBilgisi)
                ? SistemLogYardimcisi.TarayiciBilgisiAl(context)
                : dto.TarayiciBilgisi.Trim(),
            BasariliMi = dto.BasariliMi,
            OlusturmaTarihi = DateTime.UtcNow
        });
    }

    public Task EkleAsync(
        int? kullaniciId,
        string islem,
        string aciklama,
        int? firmaId = null,
        bool basariliMi = true)
    {
        return EkleAsync(new SistemLogEkleDto
        {
            KullaniciId = kullaniciId,
            Islem = islem,
            Aciklama = aciklama,
            FirmaId = firmaId,
            BasariliMi = basariliMi
        });
    }

    private static SistemLogDto DtoyaCevir(SistemLog l)
    {
        return new SistemLogDto
        {
            Id = l.Guid,
            FirmaId = l.FirmaId,
            FirmaAdi = l.Firma?.FirmaAdi,
            KullaniciId = l.KullaniciId,
            KullaniciAdi = l.KullaniciAdi,
            Islem = l.Islem,
            Modul = l.Modul,
            Aciklama = l.Aciklama,
            IpAdresi = l.IpAdresi,
            TarayiciBilgisi = l.TarayiciBilgisi,
            BasariliMi = l.BasariliMi,
            OlusturmaTarihi = l.OlusturmaTarihi
        };
    }
}
