using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Firma yöneticisinin kendi firmasına ait işlem (denetim) kayıtlarını görmesi.</summary>
[ApiController]
[Route("api/firma-log")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaYoneticisi")]
public sealed class FirmaLogController : ControllerBase
{
    private readonly ISistemLogServisi _log;

    public FirmaLogController(ISistemLogServisi log) => _log = log;

    [HttpGet]
    public async Task<ActionResult<SayfalamaYanit<SistemLogDto>>> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 25)
    {
        if (KimlikYardimcisi.FirmaIdAl(User) is not int firmaId)
        {
            return Unauthorized();
        }

        return Ok(await _log.ListeleSayfaliAsync(new SistemLogFiltreDto
        {
            FirmaId = firmaId,
            KullaniciIslemleriMi = true,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu
        }));
    }
}
