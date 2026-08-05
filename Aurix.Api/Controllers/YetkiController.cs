using Aurix.Api.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/yetki")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYonetimGerekli]
public class YetkiController : ControllerBase
{
    private readonly IFirmaYetkiYonetimServisi _servis;

    public YetkiController(IFirmaYetkiYonetimServisi servis)
    {
        _servis = servis;
    }

    [HttpGet]
    public async Task<ActionResult<List<FirmaYetkiDto>>> Listele()
    {
        return Ok(await _servis.ListeleAsync(User));
    }
}

[ApiController]
[Route("api/firma-oturum")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaYonetimGerekli]
public class FirmaOturumController : ControllerBase
{
    private readonly IFirmaOturumSubeServisi _subeServisi;

    public FirmaOturumController(IFirmaOturumSubeServisi subeServisi)
    {
        _subeServisi = subeServisi;
    }

    [HttpGet("subeler")]
    public async Task<ActionResult<List<FirmaOturumSubeDto>>> SubeleriListele()
    {
        return Ok(await _subeServisi.AktifSubeleriListeleAsync(User));
    }
}
