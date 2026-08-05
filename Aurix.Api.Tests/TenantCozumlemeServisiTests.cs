using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Http;

namespace Aurix.Api.Tests;

public class TenantCozumlemeServisiTests
{
    [Theory]
    [InlineData("kuyumcu_a", "kuyumcu_a")]
    [InlineData("Firma-1", "firma-1")]
    public void AltAlanAdiAyikla_Header_Oncelikli(string header, string beklenen)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = header;
        ctx.Request.Host = new HostString("api.aurix.com");

        var sonuc = TenantCozumlemeServisi.AltAlanAdiAyikla(ctx);
        Assert.Equal(beklenen, sonuc);
    }

    [Fact]
    public void AltAlanAdiAyikla_Subdomain_Hosttan()
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString("kuyumcua.aurix.com");

        var sonuc = TenantCozumlemeServisi.AltAlanAdiAyikla(ctx);
        Assert.Equal("kuyumcua", sonuc);
    }

    [Theory]
    [InlineData("localhost")]
    [InlineData("127.0.0.1")]
    [InlineData("api.aurix.com")]
    [InlineData("www.aurix.com")]
    public void AltAlanAdiAyikla_RezerveVeyaLokal_Null(string host)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString(host);

        Assert.Null(TenantCozumlemeServisi.AltAlanAdiAyikla(ctx));
    }
}
