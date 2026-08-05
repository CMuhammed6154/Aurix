using Aurix.Api.DTOs;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Geriye uyumluluk: Dashboard eski /api/log yolunu kullanabilir.</summary>
[ApiController]
[Route("api/log")]
public class LogController : ControllerBase
{
    private readonly ISistemLogServisi _logServisi;

    public LogController(ISistemLogServisi logServisi)
    {
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<SistemLogDto>>> Listele([FromQuery] int adet = 100)
    {
        return Ok(await _logServisi.ListeleAsync(adet));
    }
}
