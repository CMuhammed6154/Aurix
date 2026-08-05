using Aurix.Infrastructure.Helpers;
using Aurix.Application.Helpers;

namespace Aurix.Api.Tests;

public class RefreshTokenHashYardimcisiTests
{
    [Fact]
    public void Hashle_AyniGirdi_AyniHash()
    {
        var a = RefreshTokenHashYardimcisi.Hashle("ornek-token-degeri");
        var b = RefreshTokenHashYardimcisi.Hashle("ornek-token-degeri");
        Assert.Equal(a, b);
        Assert.Equal(64, a.Length);
    }

    [Fact]
    public void Hashle_DuzMetinDegil()
    {
        const string duz = "gizli-refresh-token";
        var hash = RefreshTokenHashYardimcisi.Hashle(duz);
        Assert.DoesNotContain(duz, hash, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void EsitMi_DogruVeYanlis()
    {
        const string duz = "token-abc";
        var hash = RefreshTokenHashYardimcisi.Hashle(duz);
        Assert.True(RefreshTokenHashYardimcisi.EsitMi(duz, hash));
        Assert.False(RefreshTokenHashYardimcisi.EsitMi("baska", hash));
    }

    [Fact]
    public void Hashle_Bos_Hata()
    {
        Assert.Throws<ArgumentException>(() => RefreshTokenHashYardimcisi.Hashle("  "));
    }
}
