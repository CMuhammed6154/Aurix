using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/ayar")]
[Authorize(Policy = "SistemYoneticisi")]
public class AyarController : ControllerBase
{
    private readonly ISistemAyarYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;

    public AyarController(ISistemAyarYonetimServisi servis, ISistemLogServisi logServisi)
    {
        _servis = servis;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult<SistemAyarDto>> Getir()
    {
        return Ok(await _servis.GetirAsync());
    }

    [HttpPut]
    public async Task<ActionResult<SistemAyarDto>> Guncelle([FromBody] SistemAyarGuncelleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.SistemAdi))
        {
            return BadRequest("SistemAdi zorunludur.");
        }

        if (dto.VarsayilanLisansSuresi <= 0)
        {
            return BadRequest("VarsayilanLisansSuresi 0'dan büyük olmalıdır.");
        }

        var ayar = await _servis.GuncelleAsync(dto);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "SistemAyarGuncelleme",
            $"SistemAdi: {ayar.SistemAdi}, LisansSuresi: {ayar.VarsayilanLisansSuresi}");

        return Ok(ayar);
    }
}
