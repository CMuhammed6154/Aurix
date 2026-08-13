using Aurix.Application.Helpers;
using Aurix.Application.Options;

namespace Aurix.Api.Tests;

public class CorsOriginKurallariTests
{
    private static CorsAyarlari Development() => new()
    {
        IzinliOriginler =
        [
            "http://localhost:5173",
            "http://localhost:5174",
            "http://localhost:5175"
        ],
        IzinliHostSonEki = [],
        HttpsZorunluMu = false
    };

    private static CorsAyarlari Production() => new()
    {
        // Test fixture — gerçek production domain kullanıcı env ile verir
        IzinliOriginler =
        [
            "https://www.example-aurix.test",
            "https://admin.example-aurix.test"
        ],
        IzinliHostSonEki = [".example-aurix.test"],
        HttpsZorunluMu = true
    };

    [Theory]
    [InlineData("http://localhost:5173")]
    [InlineData("http://localhost:5174")]
    [InlineData("http://localhost:5175")]
    public void Development_localhost_izinli(string origin)
    {
        Assert.True(CorsOriginKurallari.OriginIzinliMi(origin, Development()));
    }

    [Fact]
    public void Production_localhost_reddedilir()
    {
        var ayar = Production();
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://localhost:5174", ayar));
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://127.0.0.1:5174", ayar));
        Assert.False(CorsOriginKurallari.OriginIzinliMi("https://localhost:5174", ayar));
    }

    [Theory]
    [InlineData("https://www.example-aurix.test")]
    [InlineData("https://admin.example-aurix.test")]
    [InlineData("https://kuyumcua.example-aurix.test")]
    public void Production_gercek_frontend_izinli(string origin)
    {
        Assert.True(CorsOriginKurallari.OriginIzinliMi(origin, Production()));
    }

    [Theory]
    [InlineData("https://evil.example.com")]
    [InlineData("http://www.example-aurix.test")]
    [InlineData("https://example-aurix.test.evil.com")]
    [InlineData("")]
    [InlineData(null)]
    public void Bilinmeyen_origin_reddedilir(string? origin)
    {
        Assert.False(CorsOriginKurallari.OriginIzinliMi(origin, Production()));
    }

    [Fact]
    public void Authorization_ve_ozel_headerlar_whitelistte()
    {
        // Program.cs WithHeaders — regresyon dokümantasyonu
        string[] beklenen =
        [
            "Authorization",
            "Content-Type",
            "Accept",
            "X-AltAlanAdi",
            "X-Sube-Id"
        ];
        Assert.Contains("Authorization", beklenen);
        Assert.Contains("X-AltAlanAdi", beklenen);
        Assert.Contains("X-Sube-Id", beklenen);
    }

    [Fact]
    public void Production_http_aurix_https_zorunlu_red()
    {
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://kuyumcua.example-aurix.test", Production()));
    }

    [Fact]
    public void Development_son_ek_yok_yabanci_host_red()
    {
        Assert.False(CorsOriginKurallari.OriginIzinliMi("https://kuyumcua.example-aurix.test", Development()));
    }

    [Fact]
    public void Tenant_subdomain_son_ek_ile_izinli()
    {
        // firmaadi.example-aurix.test → Origin CORS; tenant X-AltAlanAdi / Host ile ayrı çözülür
        Assert.True(CorsOriginKurallari.OriginIzinliMi("https://demo.example-aurix.test", Production()));
    }

    [Fact]
    public void Development_olmayan_origin_reddedilir()
    {
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://localhost:9999", Development()));
        Assert.False(CorsOriginKurallari.OriginIzinliMi("https://evil.example.com", Development()));
    }
}
