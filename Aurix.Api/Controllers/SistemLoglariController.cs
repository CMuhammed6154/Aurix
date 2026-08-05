using Aurix.Api.DTOs;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/sistem-loglari")]
public class SistemLoglariController : ControllerBase
{
    private readonly ISistemLogServisi _logServisi;

    public SistemLoglariController(ISistemLogServisi logServisi)
    {
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<SistemLogDto>>> Listele(
        [FromQuery] DateTime? baslangicTarihi,
        [FromQuery] DateTime? bitisTarihi,
        [FromQuery] int? firmaId,
        [FromQuery] string? modul,
        [FromQuery] int? kullaniciId,
        [FromQuery] string? kullaniciAdi,
        [FromQuery] bool? basariliMi,
        [FromQuery] int adet = 200)
    {
        var filtre = new SistemLogFiltreDto
        {
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            FirmaId = firmaId,
            Modul = modul,
            KullaniciId = kullaniciId,
            KullaniciAdi = kullaniciAdi,
            BasariliMi = basariliMi,
            Adet = adet
        };

        return Ok(await _logServisi.ListeleAsync(filtre));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SistemLogDto>> Detay(Guid id)
    {
        var kayit = await _logServisi.GetirAsync(id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpGet("firma/{firmaId:int}")]
    public async Task<ActionResult<List<SistemLogDto>>> FirmaLoglari(
        int firmaId,
        [FromQuery] int adet = 200)
    {
        return Ok(await _logServisi.FirmaLoglariAsync(firmaId, adet));
    }
}
