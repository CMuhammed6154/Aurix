using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public interface IHataLogService
{
    Task<SayfalamaYanit<HataLogDto>> ListeleSayfaliAsync(HataLogFiltreDto filtre);
    Task<List<HataLogDto>> ListeleAsync(HataLogFiltreDto filtre);
    Task<HataLogDto?> GetirAsync(Guid id, bool stackTraceDahil = false);
    Task<(HataLogDto? Kayit, string? Hata)> DurumGuncelleAsync(Guid id, string durum);
    Task<HataLog> KaydetAsync(HataLog kayit);
}

public class HataLogService : IHataLogService
{
    private readonly IHataLogRepository _repository;

    public HataLogService(IHataLogRepository repository)
    {
        _repository = repository;
    }

    public Task<SayfalamaYanit<HataLogDto>> ListeleSayfaliAsync(HataLogFiltreDto filtre) =>
        _repository.ListeleSayfaliAsync(filtre);

    public async Task<List<HataLogDto>> ListeleAsync(HataLogFiltreDto filtre)
    {
        var liste = await _repository.ListeleAsync(filtre);
        return liste.Select(h => DtoCevir(h, stackTraceDahil: false)).ToList();
    }

    public async Task<HataLogDto?> GetirAsync(Guid id, bool stackTraceDahil = false)
    {
        var kayit = await _repository.GetirAsync(id);
        return kayit is null ? null : DtoCevir(kayit, stackTraceDahil);
    }

    public async Task<(HataLogDto? Kayit, string? Hata)> DurumGuncelleAsync(Guid id, string durum)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return (null, "Hata kaydı bulunamadı.");
        }

        if (!HataLogDurumlari.Tum.Contains(durum.Trim()))
        {
            return (null, "Geçersiz durum değeri.");
        }

        kayit.Durum = HataLogDurumlari.Normalize(durum);
        await _repository.GuncelleAsync(kayit);
        return (DtoCevir(kayit, stackTraceDahil: true), null);
    }

    public Task<HataLog> KaydetAsync(HataLog kayit)
    {
        kayit.HataMesaji = HassasVeriTemizleyici.Temizle(kayit.HataMesaji);
        kayit.StackTrace = HassasVeriTemizleyici.Temizle(kayit.StackTrace);
        // Çağıran taraf zaten maskelemiş olabilir (idempotent); burada son güvenlik katmanı olarak
        // tekrar uygulanır — kayıt DB'ye yazılmadan önceki son nokta.
        kayit.RequestUrl = HassasVeriTemizleyici.Truncate(
            HassasVeriTemizleyici.UrlTemizle(kayit.RequestUrl), 500);
        kayit.HttpMethod = HassasVeriTemizleyici.Truncate(kayit.HttpMethod, 20);
        kayit.IpAdresi = HassasVeriTemizleyici.Truncate(kayit.IpAdresi, 100);
        kayit.HataKodu = HassasVeriTemizleyici.Truncate(kayit.HataKodu, 50);
        kayit.Durum = HataLogDurumlari.Normalize(kayit.Durum);
        return _repository.EkleAsync(kayit);
    }

    private static HataLogDto DtoCevir(HataLog kayit, bool stackTraceDahil)
    {
        return new HataLogDto
        {
            Id = kayit.Id,
            FirmaId = kayit.FirmaId,
            FirmaAdi = kayit.Firma?.FirmaAdi,
            KullaniciId = kayit.KullaniciId,
            HataKodu = kayit.HataKodu,
            HataMesaji = kayit.HataMesaji,
            StackTrace = stackTraceDahil ? kayit.StackTrace : null,
            RequestUrl = kayit.RequestUrl,
            HttpMethod = kayit.HttpMethod,
            IpAdresi = kayit.IpAdresi,
            OlusturmaTarihi = kayit.OlusturmaTarihi,
            Durum = kayit.Durum
        };
    }
}
