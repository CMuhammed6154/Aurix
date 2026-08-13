using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

public class KurCanliKurallariTests
{
    [Fact]
    public void Has_uzerinden_22_ayar()
    {
        var fiyat = KurCanliKurallari.AyarFiyati(2400m, 22);
        Assert.Equal(2200m, fiyat);
    }

    [Fact]
    public void Has_uzerinden_18_ve_14_ayar()
    {
        Assert.Equal(1800m, KurCanliKurallari.AyarFiyati(2400m, 18));
        Assert.Equal(1400m, KurCanliKurallari.AyarFiyati(2400m, 14));
    }

    [Fact]
    public void Yirmi_dort_ayar_has_esit()
    {
        Assert.Equal(5763.52m, KurCanliKurallari.AyarFiyati(5763.52m, 24));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void Gecersiz_ayar_red(int ayar)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => KurCanliKurallari.AyarFiyati(100m, ayar));
    }
}
