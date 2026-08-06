using Aurix.Application.DTOs;
using Aurix.Application.Options;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/firma-kimlik")]
public class FirmaKimlikController : ControllerBase
{
    private readonly IFirmaKimlikDogrulamaServisi _firmaKimlikDogrulamaServisi;

    public FirmaKimlikController(IFirmaKimlikDogrulamaServisi firmaKimlikDogrulamaServisi)
    {
        _firmaKimlikDogrulamaServisi = firmaKimlikDogrulamaServisi;
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingAyarlari.KimlikGirisPolicy)]
    [HttpPost("giris")]
    public async Task<ActionResult<FirmaGirisYanitDto>> Giris([FromBody] FirmaGirisIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Email) ||
            string.IsNullOrWhiteSpace(istek.Sifre) ||
            string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return BadRequest("Email, Sifre ve AltAlanAdi zorunludur.");
        }

        var sonuc = await _firmaKimlikDogrulamaServisi.GirisYapAsync(istek);
        if (!sonuc.Basarili || sonuc.Yanit is null)
        {
            var mesaj = sonuc.HataMesaji ?? "Giriş başarısız.";
            if (sonuc.HataKodu == FirmaGirisHataKodlari.FirmaPasif ||
                sonuc.HataKodu == FirmaGirisHataKodlari.LisansGecersiz)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { Mesaj = mesaj });
            }

            if (sonuc.HataKodu == FirmaGirisHataKodlari.HesapKilitli)
            {
                return StatusCode(StatusCodes.Status423Locked, new { Mesaj = mesaj });
            }

            return Unauthorized(new { Mesaj = mesaj });
        }

        return Ok(sonuc.Yanit);
    }
}
