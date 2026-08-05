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

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var baglantiVarMi = await _db.Database.CanConnectAsync();

        return Ok(new
        {
            Uygulama = "Aurix Yönetim",
            VeritabaniBaglantisi = baglantiVarMi ? "Basarili" : "Basarisiz"
        });
    }
}
