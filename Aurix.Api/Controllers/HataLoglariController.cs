using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Admin — merkezi hata logları yönetimi</summary>
[ApiController]
[Route("api/hata-loglari")]
[Authorize(Policy = "SistemYoneticisi")]
public class HataLoglariController : ControllerBase
{
    private readonly IHataLogService _hataLogService;
    private readonly ISistemLogServisi _logServisi;

    public HataLoglariController(IHataLogService hataLogService, ISistemLogServisi logServisi)
    {
        _hataLogService = hataLogService;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] DateTime? baslangicTarihi,
        [FromQuery] DateTime? bitisTarihi,
        [FromQuery] int? firmaId,
        [FromQuery] string? hataKodu,
        [FromQuery] string? durum,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        return Ok(await _hataLogService.ListeleSayfaliAsync(new HataLogFiltreDto
        {
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            FirmaId = firmaId,
            HataKodu = hataKodu,
            Durum = durum,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HataLogDto>> Getir(Guid id)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var kayit = await _hataLogService.GetirAsync(id, stackTraceDahil: true);
        return kayit is null ? NotFound(new { mesaj = "Hata kaydı bulunamadı." }) : Ok(kayit);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<HataLogDto>> DurumGuncelle(
        Guid id,
        [FromBody] HataLogDurumGuncelleDto dto)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var (kayit, hata) = await _hataLogService.DurumGuncelleAsync(id, dto.Durum);
        if (hata is not null)
        {
            return kayit is null && hata.Contains("bulunamadı", StringComparison.OrdinalIgnoreCase)
                ? NotFound(new { mesaj = hata })
                : BadRequest(new { mesaj = hata });
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "HataLogDurumGuncelleme",
            $"HataId={id}, Durum={kayit!.Durum}");

        return Ok(kayit);
    }
}
