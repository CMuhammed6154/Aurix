using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Personel satış hedefi ve prim. Yetki: Satış.</summary>
[ApiController]
[Route("api/personel-hedef")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class PersonelHedefController : ControllerBase
{
    private readonly IPersonelHedefYonetimServisi _servis;

    public PersonelHedefController(IPersonelHedefYonetimServisi servis) => _servis = servis;

    [HttpGet]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    public async Task<ActionResult<IReadOnlyList<PersonelHedefDto>>> Listele([FromQuery] string? donem = null, CancellationToken ct = default) =>
        Ok(await _servis.ListeleAsync(donem, ct));

    [HttpPut]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Guncelle)]
    public async Task<ActionResult<IReadOnlyList<PersonelHedefDto>>> Kaydet([FromBody] PersonelHedefKaydetDto dto, CancellationToken ct = default) =>
        Ok(await _servis.KaydetAsync(dto, ct));
}
