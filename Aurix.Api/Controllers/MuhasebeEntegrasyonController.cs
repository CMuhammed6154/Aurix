using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Muhasebe entegrasyonu ayarı + gönderim kuyruğu. Ayarlar sayfası yetkisini kullanır.</summary>
[ApiController]
[Route("api/muhasebe-entegrasyonu")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
public class MuhasebeEntegrasyonController : ControllerBase
{
    private readonly IMuhasebeEntegrasyonYonetimServisi _servis;
    private readonly ISistemLogServisi _logServisi;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;

    public MuhasebeEntegrasyonController(
        IMuhasebeEntegrasyonYonetimServisi servis,
        ISistemLogServisi logServisi,
        IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _servis = servis;
        _logServisi = logServisi;
        _oturumBaglanti = oturumBaglanti;
    }

    [HttpGet("ayar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule)]
    public async Task<ActionResult<MuhasebeEntegrasyonAyarDto>> AyarGetir()
    {
        var (ayar, hata) = await _servis.AyarGetirAsync(User);
        return hata is not null ? BadRequest(hata) : Ok(ayar);
    }

    [HttpPut("ayar")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    public async Task<ActionResult<MuhasebeEntegrasyonAyarDto>> AyarGuncelle(
        [FromBody] MuhasebeEntegrasyonAyarGuncelleDto dto)
    {
        var (ayar, hata) = await _servis.AyarGuncelleAsync(User, dto);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "MuhasebeEntegrasyonAyarGuncelleme",
            $"Sağlayıcı: {dto.Saglayici}, Aktif: {dto.AktifMi}",
            firmaId);

        return Ok(ayar);
    }

    [HttpGet("kuyruk")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Goruntule)]
    public async Task<ActionResult<SayfalamaYanit<MuhasebeGonderimKaydiDto>>> KuyrukListele(
        [FromQuery] string? durum = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20)
    {
        var (liste, hata) = await _servis.KuyrukListeleAsync(
            User, new MuhasebeGonderimFiltreDto { Durum = durum, Sayfa = sayfa, SayfaBoyutu = sayfaBoyutu });
        return hata is not null ? BadRequest(hata) : Ok(liste);
    }

    [HttpPost("kuyruk/{id:int}/yeniden-dene")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    public async Task<ActionResult<MuhasebeGonderimKaydiDto>> YenidenDene(int id)
    {
        var (kayit, hata) = await _servis.YenidenDeneAsync(User, id);
        if (hata is not null)
        {
            return BadRequest(hata);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(User);
        await _logServisi.EkleAsync(
            KimlikYardimcisi.KullaniciIdAl(User),
            "MuhasebeGonderimYenidenDene",
            $"KayitId: {id}, Durum: {kayit?.Durum}",
            firmaId);

        return Ok(kayit);
    }
}
