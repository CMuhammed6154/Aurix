using Aurix.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/durum")]
[AllowAnonymous]
public class DurumController : ControllerBase
{
    private readonly AurixMerkezDbContext _db;

    public DurumController(AurixMerkezDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Anonim sağlık kontrolü. Connection string / secret / config sızdırmaz.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var baglantiVarMi = await _db.Database.CanConnectAsync();
        if (!baglantiVarMi)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                Uygulama = "Aurix Yönetim",
                Durum = "Servis kullanılamıyor"
            });
        }

        return Ok(new
        {
            Uygulama = "Aurix Yönetim",
            Durum = "OK"
        });
    }
}
