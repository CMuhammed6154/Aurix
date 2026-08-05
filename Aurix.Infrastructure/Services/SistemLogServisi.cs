using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Infrastructure.Services;

public interface ISistemLogServisi
{
    Task<SayfalamaYanit<SistemLogDto>> ListeleSayfaliAsync(SistemLogFiltreDto filtre);
    Task<List<SistemLogDto>> ListeleAsync(SistemLogFiltreDto filtre);
    Task<List<SistemLogDto>> ListeleAsync(int adet = 20);
    Task<SistemLogDto?> GetirAsync(Guid id);
    Task<SayfalamaYanit<SistemLogDto>> FirmaLoglariAsync(int firmaId, int sayfa = 1, int sayfaBoyutu = 20);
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

    public Task<SayfalamaYanit<SistemLogDto>> ListeleSayfaliAsync(SistemLogFiltreDto filtre) =>
        _repository.ListeleSayfaliAsync(filtre);

    public async Task<List<SistemLogDto>> ListeleAsync(SistemLogFiltreDto filtre)
    {
        var kayitlar = await _repository.ListeleAsync(filtre);
        return kayitlar.Select(DtoyaCevir).ToList();
    }

    public Task<List<SistemLogDto>> ListeleAsync(int adet = 20)
    {
        return ListeleAsync(new SistemLogFiltreDto { Adet = adet });
    }

    public async Task<SistemLogDto?> GetirAsync(Guid id)
    {
        var kayit = await _repository.GetirByGuidAsync(id);
        return kayit is null ? null : DtoyaCevir(kayit);
    }

    public Task<SayfalamaYanit<SistemLogDto>> FirmaLoglariAsync(int firmaId, int sayfa = 1, int sayfaBoyutu = 20)
    {
        return ListeleSayfaliAsync(new SistemLogFiltreDto
        {
            FirmaId = firmaId,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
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
            Aciklama = HassasVeriTemizleyici.Truncate(
                HassasVeriTemizleyici.Temizle(dto.Aciklama?.Trim() ?? string.Empty),
                2000),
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
