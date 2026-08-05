using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

[ApiController]
[Route("api/firma")]
[Authorize(Policy = "SistemYoneticisi")]
public class FirmaController : ControllerBase
{
    private readonly IFirmaYonetimServisi _firmaYonetimServisi;
    private readonly IFirmaOlusturmaServisi _firmaOlusturmaServisi;
    private readonly ISistemLogServisi _logServisi;

    public FirmaController(
        IFirmaYonetimServisi firmaYonetimServisi,
        IFirmaOlusturmaServisi firmaOlusturmaServisi,
        ISistemLogServisi logServisi)
    {
        _firmaYonetimServisi = firmaYonetimServisi;
        _firmaOlusturmaServisi = firmaOlusturmaServisi;
        _logServisi = logServisi;
    }

    [HttpGet]
    public async Task<ActionResult> Listele(
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        [FromQuery] string? arama = null,
        [FromQuery] bool? aktifMi = null)
    {
        return Ok(await _firmaYonetimServisi.ListeleAsync(sayfa, sayfaBoyutu, arama, aktifMi));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FirmaDto>> Getir(int id)
    {
        var firma = await _firmaYonetimServisi.GetirAsync(id);
        if (firma is null)
        {
            return NotFound();
        }

        return Ok(firma);
    }

    [HttpGet("{id:int}/detay")]
    public async Task<ActionResult<FirmaDetayDto>> GetirDetay(int id)
    {
        var firma = await _firmaYonetimServisi.GetirDetayAsync(id);
        if (firma is null)
        {
            return NotFound();
        }

        return Ok(firma);
    }

    [HttpPost]
    public async Task<ActionResult<FirmaDto>> Olustur([FromBody] FirmaOlusturDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirmaAdi) ||
            string.IsNullOrWhiteSpace(dto.AltAlanAdi) ||
            string.IsNullOrWhiteSpace(dto.IlkSubeAdi) ||
            string.IsNullOrWhiteSpace(dto.YoneticiAdSoyad) ||
            string.IsNullOrWhiteSpace(dto.YoneticiEmail) ||
            string.IsNullOrWhiteSpace(dto.YoneticiSifre) ||
            dto.LisansPaketiId == Guid.Empty)
        {
            return BadRequest("FirmaAdi, AltAlanAdi, LisansPaketiId, IlkSubeAdi ve ilk yönetici (AdSoyad, Email, Sifre) zorunludur.");
        }

        var (firma, hata) = await _firmaOlusturmaServisi.OlusturAsync(dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "FirmaOlusturma",
            $"Firma: {firma!.FirmaAdi} ({firma.AltAlanAdi})",
            firma.Id);

        return CreatedAtAction(nameof(Getir), new { id = firma.Id }, firma);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FirmaDto>> Guncelle(int id, [FromBody] FirmaGuncelleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirmaAdi) ||
            string.IsNullOrWhiteSpace(dto.AltAlanAdi) ||
            string.IsNullOrWhiteSpace(dto.VeritabaniAdi))
        {
            return BadRequest("FirmaAdi, AltAlanAdi ve VeritabaniAdi zorunludur.");
        }

        var firma = await _firmaYonetimServisi.GuncelleAsync(id, dto);
        if (firma is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "FirmaGuncelleme",
            $"Id: {id}, Firma: {firma.FirmaAdi}",
            firma.Id);

        return Ok(firma);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<FirmaDto>> PasifYap(int id)
    {
        var firma = await _firmaYonetimServisi.PasifYapAsync(id);
        if (firma is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "FirmaPasif",
            $"Id: {id}, Firma: {firma.FirmaAdi}",
            firma.Id);

        return Ok(firma);
    }

    [HttpPut("{id:int}/aktif")]
    public async Task<ActionResult<FirmaDto>> AktifYap(int id)
    {
        var firma = await _firmaYonetimServisi.AktifYapAsync(id);
        if (firma is null)
        {
            return NotFound();
        }

        await _logServisi.EkleAsync(
            KimlikYardimcisi.SistemYoneticisiIdAl(User),
            "FirmaAktif",
            $"Id: {id}, Firma: {firma.FirmaAdi}",
            firma.Id);

        return Ok(firma);
    }
}
