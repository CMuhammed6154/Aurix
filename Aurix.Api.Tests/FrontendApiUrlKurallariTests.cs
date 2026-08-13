using Aurix.Application.Helpers;

namespace Aurix.Api.Tests;

public class FrontendApiUrlKurallariTests
{
    [Fact]
    public void Development_env_yoksa_localhost_varsayilan()
    {
        Assert.Equal(
            FrontendApiUrlKurallari.GelistirmeApiVarsayilan,
            FrontendApiUrlKurallari.Coz(null, productionMu: false, FrontendApiUrlKurallari.GelistirmeApiVarsayilan));
    }

    [Fact]
    public void Production_env_yoksa_localhost_kullanilmaz()
    {
        Assert.Equal(
            string.Empty,
            FrontendApiUrlKurallari.Coz(null, productionMu: true, FrontendApiUrlKurallari.GelistirmeApiVarsayilan));
        Assert.Equal(
            string.Empty,
            FrontendApiUrlKurallari.Coz("  ", productionMu: true, FrontendApiUrlKurallari.GelistirmeApiVarsayilan));
    }

    [Fact]
    public void Production_env_ile_api_url_configden_gelir()
    {
        Assert.Equal(
            "https://API_DOMAIN",
            FrontendApiUrlKurallari.Coz("https://API_DOMAIN/", productionMu: true, FrontendApiUrlKurallari.GelistirmeApiVarsayilan));
    }

    [Fact]
    public void Admin_client_url_ayri_config()
    {
        Assert.Equal(
            "https://CLIENT_DOMAIN",
            FrontendApiUrlKurallari.Coz(
                "https://CLIENT_DOMAIN",
                productionMu: true,
                FrontendApiUrlKurallari.GelistirmeClientVarsayilan));
    }

    [Theory]
    [InlineData("http://localhost:5159")]
    [InlineData("http://127.0.0.1:5159")]
    [InlineData("https://localhost")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("http://API_DOMAIN")]
    public void Production_localhost_ve_http_gecersiz(string? url)
    {
        Assert.False(FrontendApiUrlKurallari.ProductionIcinGecerliMi(url));
    }

    [Fact]
    public void Production_https_domain_gecerli()
    {
        Assert.True(FrontendApiUrlKurallari.ProductionIcinGecerliMi("https://API_DOMAIN"));
    }
}
