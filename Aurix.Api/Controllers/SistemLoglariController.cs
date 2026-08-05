using Aurix.Application.DTOs;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/sistem-loglari")]
[Authorize(Policy = "SistemYoneticisi")]
public class SistemLoglariController : ControllerBase
{
    private readonly ISistemLogServisi _logServisi;

    public SistemLoglariController(ISistemLogServisi logServisi)
    {
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] DateTime? baslangicTarihi,
        [FromQuery] DateTime? bitisTarihi,
        [FromQuery] int? firmaId,
        [FromQuery] string? modul,
        [FromQuery] int? kullaniciId,
        [FromQuery] string? kullaniciAdi,
        [FromQuery] bool? basariliMi,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _logServisi.ListeleSayfaliAsync(new SistemLogFiltreDto
        {
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            FirmaId = firmaId,
            Modul = modul,
            KullaniciId = kullaniciId,
            KullaniciAdi = kullaniciAdi,
            BasariliMi = basariliMi,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SistemLogDto>> Detay(Guid id)
    {
        var kayit = await _logServisi.GetirAsync(id);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpGet("firma/{firmaId:int}")]
    public async Task<ActionResult> FirmaLoglari(
        int firmaId,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _logServisi.FirmaLoglariAsync(firmaId, sayfa, sayfaBoyutu));
    }
}
