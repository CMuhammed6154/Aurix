using System.Security.Claims;
using Aurix.Api.Filters;
using Aurix.Application.DTOs;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Aurix.Api.Tests;

public class FirmaIslemLogFilterTests
{
    private sealed class SahteLog : ISistemLogServisi
    {
        public List<SistemLogEkleDto> Kayitlar { get; } = [];
        public Task EkleAsync(SistemLogEkleDto dto) { Kayitlar.Add(dto); return Task.CompletedTask; }
        public Task EkleAsync(int? k, string i, string a, int? f = null, bool b = true) => Task.CompletedTask;
        public Task<SayfalamaYanit<SistemLogDto>> ListeleSayfaliAsync(SistemLogFiltreDto f) => throw new NotImplementedException();
        public Task<List<SistemLogDto>> ListeleAsync(SistemLogFiltreDto f) => throw new NotImplementedException();
        public Task<List<SistemLogDto>> ListeleAsync(int adet = 20) => throw new NotImplementedException();
        public Task<SistemLogDto?> GetirAsync(Guid id) => throw new NotImplementedException();
        public Task<SayfalamaYanit<SistemLogDto>> FirmaLoglariAsync(int f, int s = 1, int b = 20) => throw new NotImplementedException();
    }

    private static async Task<SahteLog> Calistir(string metot, string yol, bool firmaKullanicisi, IActionResult? sonuc = null)
    {
        var log = new SahteLog();
        var http = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().AddSingleton<ISistemLogServisi>(log).BuildServiceProvider()
        };
        http.Request.Method = metot;
        http.Request.Path = yol;
        var claims = new List<Claim>();
        if (firmaKullanicisi)
        {
            claims.Add(new Claim("FirmaId", "25"));
            claims.Add(new Claim("KullaniciId", "7"));
        }
        http.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));

        var ac = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var executing = new ActionExecutingContext(ac, new List<IFilterMetadata>(), new Dictionary<string, object?>(), new object());
        await new FirmaIslemLogFilter().OnActionExecutionAsync(executing, () =>
            Task.FromResult(new ActionExecutedContext(ac, new List<IFilterMetadata>(), new object()) { Result = sonuc ?? new OkObjectResult(1) }));
        return log;
    }

    [Fact]
    public async Task Basarili_post_kullanici_ve_modul_ile_kaydedilir()
    {
        var log = await Calistir("POST", "/api/cari", true);
        var k = Assert.Single(log.Kayitlar);
        Assert.Equal(25, k.FirmaId);
        Assert.Equal(7, k.KullaniciId);
        Assert.Equal("Cari", k.Modul);
    }

    [Fact]
    public async Task Alt_islem_ve_kayit_no_aciklamada_yer_alir()
    {
        var log = await Calistir("POST", "/api/satis/12/iptal", true);
        Assert.Contains("İptal", log.Kayitlar.Single().Islem);
        Assert.Contains("#12", log.Kayitlar.Single().Aciklama);
    }

    [Fact]
    public async Task Get_hatali_sonuc_ve_firmasiz_kullanici_kaydedilmez()
    {
        Assert.Empty((await Calistir("GET", "/api/cari", true)).Kayitlar);
        Assert.Empty((await Calistir("POST", "/api/cari", true, new BadRequestObjectResult("x"))).Kayitlar);
        Assert.Empty((await Calistir("POST", "/api/cari", false)).Kayitlar);
    }
}
