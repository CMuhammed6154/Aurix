using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Oturumdaki kullanıcının kişisel arayüz tercihi (tema, yoğunluk).</summary>
[ApiController]
[Route("api/kullanici-tercihi")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class KullaniciTercihiController : ControllerBase
{
    private readonly IKullaniciTercihiRepository _repository;

    public KullaniciTercihiController(IKullaniciTercihiRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<KullaniciTercihiDto>> Getir(CancellationToken iptalToken)
    {
        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(User);
        if (kullaniciId is null)
        {
            return Unauthorized();
        }

        return Ok(await _repository.GetirAsync(User, kullaniciId.Value, iptalToken));
    }

    [HttpPut]
    public async Task<ActionResult<KullaniciTercihiDto>> Guncelle(
        [FromBody] KullaniciTercihiGuncelleDto dto,
        CancellationToken iptalToken)
    {
        var kullaniciId = KimlikYardimcisi.KullaniciIdAl(User);
        if (kullaniciId is null)
        {
            return Unauthorized();
        }

        try
        {
            var gecerli = KullaniciTercihi.Olustur(kullaniciId.Value, dto.Tema, dto.Yogunluk);
            var kayit = await _repository.KaydetAsync(
                User,
                kullaniciId.Value,
                gecerli.Tema,
                gecerli.Yogunluk,
                iptalToken);

            return Ok(kayit);
        }
        catch (DomainDogrulamaException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
