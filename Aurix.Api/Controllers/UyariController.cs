using Aurix.Api.Filters;
using Aurix.Application.Authorization;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Controllers;

/// <summary>Kritik stok, vadesi gelen çek/senet ve lisans bitişi uyarıları (türetilmiş; kayıt tutulmaz).</summary>
[ApiController]
[Route("api/uyarilar")]
[Authorize(AuthenticationSchemes = "FirmaBearer", Policy = "FirmaKullanici")]
[FirmaCalismaGerekli]
public sealed class UyariController : ControllerBase
{
    private const int LisansUyariGunu = 30;

    private readonly IUyariRepository _repo;
    private readonly AurixMerkezDbContext _merkez;
    private readonly IFirmaCalismaContextAccessor _ctx;

    public UyariController(IUyariRepository repo, AurixMerkezDbContext merkez, IFirmaCalismaContextAccessor ctx)
    {
        _repo = repo;
        _merkez = merkez;
        _ctx = ctx;
    }

    private bool Yetkili(string kod) =>
        YetkiSeviyeleri.FirmaYoneticisiMi(User) || KimlikYardimcisi.YetkiVarMi(User, kod);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UyariDto>>> Listele(CancellationToken ct = default)
    {
        var ctx = _ctx.Gerekli();
        var subeler = KimlikYardimcisi.SubeIdleriAl(User);
        var uyarilar = new List<UyariDto>();

        if (Yetkili(YetkiKodlari.Stok.Goruntule))
        {
            var tukenen = await _repo.TukenenStokSayisiAsync(ctx.FirmaId, subeler, ct);
            if (tukenen > 0)
            {
                uyarilar.Add(new UyariDto
                {
                    Tur = "Stok",
                    Seviye = "Uyari",
                    Baslik = "Tükenen stok",
                    Mesaj = $"{tukenen} üründe stok miktarı sıfır.",
                    Yol = "/firma/stok"
                });
            }

            var kritik = await _repo.KritikStokSayisiAsync(ctx.FirmaId, subeler, ct);
            if (kritik > 0)
            {
                uyarilar.Add(new UyariDto
                {
                    Tur = "Stok",
                    Seviye = "Uyari",
                    Baslik = "Kritik stok",
                    Mesaj = $"{kritik} ürün kritik stok eşiğinin altına indi.",
                    Yol = "/firma/stok"
                });
            }
        }

        if (Yetkili(YetkiKodlari.Kasa.Goruntule))
        {
            var (geciken, yaklasan) = await _repo.CekVadeOzetiAsync(ctx.FirmaId, subeler, ct);
            if (geciken > 0)
            {
                uyarilar.Add(new UyariDto
                {
                    Tur = "Vade",
                    Seviye = "Kritik",
                    Baslik = "Vadesi geçmiş çek/senet",
                    Mesaj = $"{geciken} çek/senedin vadesi geçti.",
                    Yol = "/firma/kasa/cek-senet"
                });
            }

            if (yaklasan > 0)
            {
                uyarilar.Add(new UyariDto
                {
                    Tur = "Vade",
                    Seviye = "Uyari",
                    Baslik = "Vadesi yaklaşan çek/senet",
                    Mesaj = $"{yaklasan} çek/senedin vadesi 7 gün içinde doluyor.",
                    Yol = "/firma/kasa/cek-senet"
                });
            }
        }

        // Lisans bitişi yalnızca firma yöneticisine gösterilir.
        if (YetkiSeviyeleri.FirmaYoneticisiMi(User))
        {
            var bugun = DateOnly.FromDateTime(DateTime.UtcNow.Date);
            var bitis = await _merkez.Lisans.AsNoTracking()
                .Where(l => l.FirmaId == ctx.FirmaId && l.AktifMi && l.BaslangicTarihi <= bugun && l.BitisTarihi >= bugun)
                .OrderByDescending(l => l.BitisTarihi)
                .Select(l => (DateOnly?)l.BitisTarihi)
                .FirstOrDefaultAsync(ct);
            if (bitis is { } b)
            {
                var kalan = b.DayNumber - bugun.DayNumber;
                if (kalan <= LisansUyariGunu)
                {
                    uyarilar.Add(new UyariDto
                    {
                        Tur = "Lisans",
                        Seviye = kalan <= 7 ? "Kritik" : "Uyari",
                        Baslik = "Lisans bitiyor",
                        Mesaj = $"Lisansınızın bitmesine {kalan} gün kaldı ({b:dd.MM.yyyy}).",
                        Yol = null
                    });
                }
            }
        }

        return Ok(uyarilar);
    }
}
