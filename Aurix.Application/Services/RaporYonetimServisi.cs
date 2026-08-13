using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IRaporYonetimServisi
{
    Task<RaporOzetDto> OzetGetirAsync(CancellationToken ct = default);
    Task<RaporBelgeSonucDto> SatisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<RaporBelgeSonucDto> AlisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<RaporKasaSonucDto> KasaRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporStokDurumSatirDto>> StokDurumAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporStokHareketSatirDto>> StokHareketAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporCariOzetSatirDto>> CariOzetAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporCariHareketSatirDto>> CariHareketAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporUrunSatirDto>> UrunRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<(RaporTamirOzetDto Ozet, SayfalamaYanit<RaporTamirSatirDto> Liste)> TamirRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default);
}

public sealed class RaporYonetimServisi : IRaporYonetimServisi
{
    private readonly IRaporRepository _repo;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public RaporYonetimServisi(
        IRaporRepository repo,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _repo = repo;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<RaporOzetDto> OzetGetirAsync(CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        var bugun = DateTime.UtcNow.Date;
        var (bas, bit) = RaporKurallari.DonemCoz("Bugun", null, null, bugun);
        var seriBas = bugun.AddDays(-6);
        return await _repo.OzetGetirAsync(ctx.FirmaId, yetkili, bas, bit, seriBas, ct);
    }

    public async Task<RaporBelgeSonucDto> SatisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, seri) = await _repo.SatisRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                filtre.Durum, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporBelgeSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukSeri = seri
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<RaporBelgeSonucDto> AlisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, seri) = await _repo.AlisRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                filtre.Durum, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporBelgeSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukSeri = seri
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<RaporKasaSonucDto> KasaRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, giris, cikis) = await _repo.KasaRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.KasaId, filtre.HareketTipi,
                filtre.CariId, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporKasaSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukGiris = giris,
                GunlukCikis = cikis
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporStokDurumSatirDto>> StokDurumAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var (liste, toplam) = await _repo.StokDurumAsync(
            ctx.FirmaId, yetkili, subeId, filtre.UrunId, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
    }

    public async Task<SayfalamaYanit<RaporStokHareketSatirDto>> StokHareketAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.StokHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, filtre.HareketTipi,
                b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporCariOzetSatirDto>> CariOzetAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariOzetAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporCariHareketSatirDto>> CariHareketAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporUrunSatirDto>> UrunRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.UrunSatisAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<(RaporTamirOzetDto Ozet, SayfalamaYanit<RaporTamirSatirDto> Liste)> TamirRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam) = await _repo.TamirRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.Durum,
                b, (s - 1) * b, ct);
            return (ozet, SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b));
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private (FirmaCalismaContext Ctx, IReadOnlyList<int> Yetkili, DateTime Bas, DateTime Bit, int Sayfa, int Boyut, int? SubeId)
        Hazirla(RaporFiltreDto filtre)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        try
        {
            var ctx = BaglamAl();
            var yetkili = YetkiliSubeleriAl();
            var (bas, bit) = RaporKurallari.DonemCoz(filtre.Donem, filtre.BaslangicTarihi, filtre.BitisTarihi);
            var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
            var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
            return (ctx, yetkili, bas, bit, s, b, subeId);
        }
        catch (DomainException ex)
        {
            // DonemCoz doğrulaması try dışında kalırsa API katmanına DomainException sızmasın.
            throw DomainHatayiCevir(ex);
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();
    private ClaimsPrincipal? KullaniciAl() => _httpContextAccessor.HttpContext?.User;

    private IReadOnlyList<int> YetkiliSubeleriAl()
    {
        var yetkili = KimlikYardimcisi.SubeIdleriAl(KullaniciAl());
        return yetkili.Count > 0 ? yetkili : Array.Empty<int>();
    }

    private static int? SubeFiltresiCoz(IReadOnlyList<int> yetkili, int? subeId)
    {
        if (subeId is null or <= 0) return null;
        if (!yetkili.Contains(subeId.Value))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, "Seçilen şube için yetkiniz yok.", 403);
        }

        return subeId.Value;
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };
}
