using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Models;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Admin — merkezi hata logları yönetimi</summary>
[ApiController]
[Route("api/hata-loglari")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
    public async Task<ActionResult<List<HataLogDto>>> Listele(
        [FromQuery] DateTime? baslangicTarihi,
        [FromQuery] DateTime? bitisTarihi,
        [FromQuery] int? firmaId,
        [FromQuery] string? hataKodu,
        [FromQuery] string? durum,
        [FromQuery] int adet = 100)
    {
        if (KimlikYardimcisi.FirmaIdAl(User).HasValue)
        {
            return Forbid();
        }

        var liste = await _hataLogService.ListeleAsync(new HataLogFiltreDto
        {
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            FirmaId = firmaId,
            HataKodu = hataKodu,
            Durum = durum,
            Adet = adet
        });

        return Ok(liste);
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
