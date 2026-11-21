using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Services;
using Aurix.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurix.Api.Controllers;

/// <summary>Fiyat listesi yönetimi + merkezi fiyat belirleme API (C7).</summary>
[ApiController]
[Route("api/fiyat")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class FiyatListesiController : ControllerBase
{
    private readonly IFiyatListesiYonetimServisi _servis;
    private readonly IFiyatBelirlemeServisi _belirlemeServisi;

    public FiyatListesiController(IFiyatListesiYonetimServisi servis, IFiyatBelirlemeServisi belirlemeServisi)
    {
        _servis = servis;
        _belirlemeServisi = belirlemeServisi;
    }

    // —— Fiyat listesi tanımı ——

    [HttpGet("listeler")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<FiyatListesiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FiyatListesiDto>>> Listele(
        [FromQuery] bool? aktifMi = null, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.ListeleAsync(aktifMi, iptalToken));
    }

    [HttpGet("listeler/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(FiyatListesiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FiyatListesiDto>> Getir(int id, CancellationToken iptalToken = default)
    {
        var kayit = await _servis.GetirAsync(id, iptalToken);
        return kayit is null ? NotFound() : Ok(kayit);
    }

    [HttpPost("listeler")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(FiyatListesiDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FiyatListesiDto>> Olustur(
        [FromBody] FiyatListesiOlusturDto dto, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.OlusturAsync(dto, iptalToken));
    }

    [HttpPut("listeler/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(FiyatListesiDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FiyatListesiDto>> Guncelle(
        int id, [FromBody] FiyatListesiGuncelleDto dto, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.GuncelleAsync(id, dto, iptalToken));
    }

    // —— Fiyat listesine özel ürün fiyatı ——

    [HttpGet("listeler/{fiyatListesiId:int}/urunler")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<FiyatListesiUrunDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FiyatListesiUrunDto>>> UrunleriListele(
        int fiyatListesiId, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.UrunleriListeleAsync(fiyatListesiId, iptalToken));
    }

    [HttpPost("listeler/{fiyatListesiId:int}/urunler")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Ekle)]
    [ProducesResponseType(typeof(FiyatListesiUrunDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FiyatListesiUrunDto>> UrunEkle(
        int fiyatListesiId, [FromBody] FiyatListesiUrunOlusturDto dto, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.UrunEkleAsync(fiyatListesiId, dto, iptalToken));
    }

    [HttpPut("listeler/{fiyatListesiId:int}/urunler/{id:int}")]
    [FirmaYetkiGerekli(YetkiKodlari.Ayarlar.Guncelle)]
    [ProducesResponseType(typeof(FiyatListesiUrunDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FiyatListesiUrunDto>> UrunGuncelle(
        int fiyatListesiId, int id, [FromBody] FiyatListesiUrunGuncelleDto dto, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.UrunGuncelleAsync(fiyatListesiId, id, dto, iptalToken));
    }

    [HttpGet("listeler/{fiyatListesiId:int}/onizleme")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(IReadOnlyList<FiyatListesiOnizlemeSatirDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FiyatListesiOnizlemeSatirDto>>> Onizle(
        int fiyatListesiId, CancellationToken iptalToken = default)
    {
        return Ok(await _servis.OnizleAsync(fiyatListesiId, iptalToken));
    }

    // —— Merkezi fiyat belirleme (C7 §6-7) ——

    /// <summary>
    /// Bir ürün için (müşteri/şube bağlamında) geçerli fiyatı ve kaynağını döner. ManuelFiyat
    /// yalnızca kullanıcının Satış veya Alış güncelleme yetkisi varsa dikkate alınır; aksi halde
    /// 403 döner (C7 §6-7 — "İndirim ve fiyat yetkileri mevcut yetkilendirme sistemiyle kontrol edilsin").
    /// </summary>
    [HttpPost("belirle")]
    [FirmaYetkiGerekli(YetkiKodlari.Satis.Goruntule)]
    [ProducesResponseType(typeof(FiyatSonucDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FiyatSonucDto>> FiyatiBelirle(
        [FromBody] FiyatBelirleIstekDto istek, CancellationToken iptalToken = default)
    {
        if (istek.ManuelFiyat is not null)
        {
            var yetkiliMi =
                KimlikYardimcisi.YetkiVarMi(User, YetkiKodlari.Satis.Guncelle) ||
                KimlikYardimcisi.YetkiVarMi(User, YetkiKodlari.Satis.Ekle) ||
                KimlikYardimcisi.YetkiVarMi(User, YetkiKodlari.Alis.Guncelle) ||
                KimlikYardimcisi.YetkiVarMi(User, YetkiKodlari.Alis.Ekle) ||
                YetkiSeviyeleri.FirmaYoneticisiMi(User);
            if (!yetkiliMi)
            {
                throw new AurixAuthorizationException("Manuel fiyat girmek için yetkiniz yok.");
            }
        }

        return Ok(await _belirlemeServisi.FiyatiBelirleAsync(istek, iptalToken));
    }
}
