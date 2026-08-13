using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class CariBelgeKurallariTests
{
    [Fact]
    public void Satis_veresiye_net_acik_tam()
    {
        var (tip, borc, alacak) = CariBelgeKurallari.SatisBelgeHareketi(100_000m);
        Assert.Equal(CariHareketTipleri.Borc, tip);
        Assert.Equal(100_000m, borc);
        Assert.Equal(0m, alacak);
        Assert.Equal(100_000m, CariBelgeKurallari.SatisNetAcik(100_000m, 0m));
    }

    [Fact]
    public void Satis_pesin_net_sifir()
    {
        Assert.Equal(0m, CariBelgeKurallari.SatisNetAcik(100_000m, 100_000m));
        var belge = CariBelgeKurallari.SatisBelgeHareketi(100_000m);
        // Ödeme Tahsilat: Alacak = 100000 → net = Borç - Alacak = 0
        Assert.Equal(0m, belge.Borc - 100_000m);
    }

    [Fact]
    public void Satis_kismi_odeme_net()
    {
        Assert.Equal(60_000m, CariBelgeKurallari.SatisNetAcik(100_000m, 40_000m));
    }

    [Fact]
    public void Satis_iptal_ters_alacak()
    {
        var (tip, borc, alacak) = CariBelgeKurallari.SatisBelgeIptalHareketi(100_000m);
        Assert.Equal(CariHareketTipleri.Alacak, tip);
        Assert.Equal(0m, borc);
        Assert.Equal(100_000m, alacak);
        // Belge + iptal net = 0
        Assert.Equal(0m, 100_000m - alacak);
    }

    [Fact]
    public void Alis_veresiye_alacak()
    {
        var (tip, borc, alacak) = CariBelgeKurallari.AlisBelgeHareketi(100_000m);
        Assert.Equal(CariHareketTipleri.Alacak, tip);
        Assert.Equal(0m, borc);
        Assert.Equal(100_000m, alacak);
        Assert.Equal(100_000m, CariBelgeKurallari.AlisNetAcik(100_000m, 0m));
    }

    [Fact]
    public void Alis_kismi_ve_iptal()
    {
        Assert.Equal(50_000m, CariBelgeKurallari.AlisNetAcik(100_000m, 50_000m));
        var iptal = CariBelgeKurallari.AlisBelgeIptalHareketi(100_000m);
        Assert.Equal(CariHareketTipleri.Borc, iptal.HareketTipi);
        Assert.Equal(100_000m, iptal.Borc);
    }

    [Fact]
    public void Odeme_cari_ile_kismi_ve_veresiye_izinli()
    {
        SatisKurallari.OdemeToplamiDogrula(100, 0, cariId: 5);
        SatisKurallari.OdemeToplamiDogrula(100, 40, cariId: 5);
        SatisKurallari.OdemeToplamiDogrula(100, 100, cariId: 5);
        AlisKurallari.OdemeToplamiDogrula(100, 0, cariId: 9);
        AlisKurallari.OdemeToplamiDogrula(100, 50, cariId: 9);
    }

    [Fact]
    public void Odeme_cari_olmadan_eslesmeli()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            SatisKurallari.OdemeToplamiDogrula(100, 90, cariId: null));
        SatisKurallari.OdemeToplamiDogrula(100, 100, cariId: null);
    }

    [Fact]
    public void Odeme_fazla_red()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            SatisKurallari.OdemeToplamiDogrula(100, 120, cariId: 1));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            AlisKurallari.OdemeToplamiDogrula(100, 120, cariId: 1));
    }

    [Fact]
    public void Cift_yansima_yok_pesin_satis_net()
    {
        // Belge Borç + Tahsilat Alacak = tek net 0 (ödeme belge tutarını tekrar borç yazmaz)
        var belge = CariBelgeKurallari.SatisBelgeHareketi(100m);
        const decimal tahsilatAlacak = 100m;
        Assert.Equal(0m, belge.Borc - tahsilatAlacak);
    }
}
