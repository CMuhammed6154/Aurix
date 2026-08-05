using Aurix.Application.DTOs;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Policy = "SistemYoneticisi")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardYonetimServisi _dashboardYonetimServisi;

    public DashboardController(IDashboardYonetimServisi dashboardYonetimServisi)
    {
        _dashboardYonetimServisi = dashboardYonetimServisi;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Getir()
    {
        var veri = await _dashboardYonetimServisi.GetirAsync();
        return Ok(veri);
    }
}
