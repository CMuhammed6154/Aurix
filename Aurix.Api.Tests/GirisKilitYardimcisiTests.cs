using Aurix.Infrastructure.Helpers;
using Aurix.Application.Helpers;

namespace Aurix.Api.Tests;

public class GirisKilitYardimcisiTests
{
    private static readonly DateTime Simdi = new(2026, 8, 5, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void KilitliMi_bitis_gelecekte()
    {
        Assert.True(GirisKilitYardimcisi.KilitliMi(Simdi.AddMinutes(10), Simdi));
        Assert.False(GirisKilitYardimcisi.KilitliMi(Simdi.AddMinutes(-1), Simdi));
        Assert.False(GirisKilitYardimcisi.KilitliMi(null, Simdi));
    }

    [Fact]
    public void BasarisizKaydet_limit_oncesi_kilit_yok()
    {
        var (sayac, kilit) = GirisKilitYardimcisi.BasarisizKaydet(3, null, 5, 15, Simdi);
        Assert.Equal(4, sayac);
        Assert.Null(kilit);
    }

    [Fact]
    public void BasarisizKaydet_limitte_kilitler()
    {
        var (sayac, kilit) = GirisKilitYardimcisi.BasarisizKaydet(4, null, 5, 15, Simdi);
        Assert.Equal(5, sayac);
        Assert.Equal(Simdi.AddMinutes(15), kilit);
    }

    [Fact]
    public void KilitMesaji_dakika_icerir()
    {
        var mesaj = GirisKilitYardimcisi.KilitMesaji(Simdi.AddMinutes(12), Simdi);
        Assert.Contains("12", mesaj);
        Assert.Contains("kilitlendi", mesaj, StringComparison.OrdinalIgnoreCase);
    }
}
