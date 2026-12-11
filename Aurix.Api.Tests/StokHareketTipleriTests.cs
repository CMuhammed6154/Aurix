using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class StokHareketTipleriTests
{
    [Theory]
    [InlineData(StokHareketTipleri.ManuelGiris, true)]
    [InlineData(StokHareketTipleri.AlisGirisi, true)]
    [InlineData(StokHareketTipleri.TransferGirisi, true)]
    [InlineData(StokHareketTipleri.IadeGirisi, true)]
    [InlineData(StokHareketTipleri.TamirGirisi, true)]
    [InlineData(StokHareketTipleri.ManuelCikis, false)]
    [InlineData(StokHareketTipleri.SatisCikisi, false)]
    [InlineData(StokHareketTipleri.TransferCikisi, false)]
    [InlineData(StokHareketTipleri.IadeCikisi, false)]
    [InlineData(StokHareketTipleri.TamirCikisi, false)]
    [InlineData(StokHareketTipleri.KonsinyeGirisi, true)]
    [InlineData(StokHareketTipleri.KonsinyeCikisi, false)]
    [InlineData(StokHareketTipleri.Giris, true)]
    [InlineData(StokHareketTipleri.Cikis, false)]
    public void BakiyeArtirirMi_yon(string tip, bool artirir)
    {
        Assert.Equal(artirir, StokHareketTipleri.BakiyeArtirirMi(tip));
        Assert.Equal(!artirir, StokHareketTipleri.BakiyeAzaltirMi(tip));
    }

    [Fact]
    public void TransferSubeleri_ayni_olamaz()
    {
        Assert.Throws<Aurix.Domain.Exceptions.DomainKuralIhlaliException>(
            () => StokHareketKurallari.TransferSubeleriDogrula(1, 1));
    }

    [Fact]
    public void Yetersiz_stok_cikis_engellenir()
    {
        Assert.Throws<Aurix.Domain.Exceptions.DomainKuralIhlaliException>(() =>
            StokHareketKurallari.YeniBakiyeHesapla(
                StokHareketTipleri.ManuelCikis,
                mevcutMiktar: 5,
                mevcutGram: null,
                mevcutHasGram: null,
                hareketMiktar: 6,
                hareketGram: null,
                hareketHasGram: null));
    }

    [Fact]
    public void Manuel_giris_bakiye_artar()
    {
        var (m, _, _) = StokHareketKurallari.YeniBakiyeHesapla(
            StokHareketTipleri.ManuelGiris,
            5, null, null, 3, null, null);
        Assert.Equal(8, m);
    }
}
