using System.Text.RegularExpressions;
using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Models;
using Aurix.Api.Repositories;

namespace Aurix.Api.Services;

public interface IHataLogService
{
    Task<List<HataLogDto>> ListeleAsync(HataLogFiltreDto filtre);
    Task<HataLogDto?> GetirAsync(Guid id, bool stackTraceDahil = false);
    Task<(HataLogDto? Kayit, string? Hata)> DurumGuncelleAsync(Guid id, string durum);
    Task<HataLog> KaydetAsync(HataLog kayit);
}

public class HataLogService : IHataLogService
{
    private static readonly Regex HassasDesen = new(
        @"(password|sifre|şifre|secret|token|connectionstring|authorization|apikey|api_key)\s*[=:]\s*[^\s;,]+",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IHataLogRepository _repository;

    public HataLogService(IHataLogRepository repository)
    {
        _repository = repository;
    }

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
        kayit.HataMesaji = HassasTemizle(kayit.HataMesaji);
        kayit.StackTrace = HassasTemizle(kayit.StackTrace);
        kayit.RequestUrl = Truncate(kayit.RequestUrl, 500);
        kayit.HttpMethod = Truncate(kayit.HttpMethod, 20);
        kayit.IpAdresi = Truncate(kayit.IpAdresi, 100);
        kayit.HataKodu = Truncate(kayit.HataKodu, 50);
        kayit.Durum = HataLogDurumlari.Normalize(kayit.Durum);
        return _repository.EkleAsync(kayit);
    }

    public static string HassasTemizle(string? metin)
    {
        if (string.IsNullOrEmpty(metin))
        {
            return string.Empty;
        }

        return HassasDesen.Replace(metin, "$1=***");
    }

    private static string Truncate(string? deger, int max)
    {
        var t = deger ?? string.Empty;
        return t.Length <= max ? t : t[..max];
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
