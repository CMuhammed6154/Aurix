using Aurix.Application.DTOs;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Geriye uyumluluk: Dashboard eski /api/log yolunu kullanabilir.</summary>
[ApiController]
[Route("api/log")]
[Authorize(Policy = "SistemYoneticisi")]
public class LogController : ControllerBase
{
    private readonly ISistemLogServisi _logServisi;

    public LogController(ISistemLogServisi logServisi)
    {
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        return Ok(await _logServisi.ListeleSayfaliAsync(new SistemLogFiltreDto
        {
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        }));
    }
}
