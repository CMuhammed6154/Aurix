using Aurix.Application.Authorization;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class RaporKurallariTests
{
    private static readonly DateTime Ref = new(2026, 8, 12, 15, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Bugun_aralik()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Bugun, null, null, Ref);
        Assert.Equal(new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc), bas);
        Assert.Equal(new DateTime(2026, 8, 12, 23, 59, 59, DateTimeKind.Utc).AddTicks(9999999), bit);
    }

    [Fact]
    public void Dun_aralik()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Dun, null, null, Ref);
        Assert.Equal(new DateTime(2026, 8, 11, 0, 0, 0, DateTimeKind.Utc), bas);
        Assert.True(bit < Ref.Date);
    }

    [Fact]
    public void BuHafta_pazartesi()
    {
        var (bas, _) = RaporKurallari.DonemCoz(RaporTarihDonemleri.BuHafta, null, null, Ref);
        Assert.Equal(DayOfWeek.Monday, bas.DayOfWeek);
        Assert.Equal(new DateTime(2026, 8, 10, 0, 0, 0, DateTimeKind.Utc), bas);
    }

    [Fact]
    public void BuAy_ve_GecenAy()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.BuAy, null, null, Ref);
        Assert.Equal(new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc), bas);
        Assert.True(bit.Month == 8);

        var (gBas, gBit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.GecenAy, null, null, Ref);
        Assert.Equal(new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), gBas);
        Assert.Equal(7, gBit.Month);
    }

    [Fact]
    public void Ozel_zorunlu_ve_ters_red()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            RaporKurallari.DonemCoz(RaporTarihDonemleri.Ozel, null, null, Ref));

        Assert.Throws<DomainDogrulamaException>(() =>
            RaporKurallari.DonemCoz(
                RaporTarihDonemleri.Ozel,
                new DateTime(2026, 8, 10),
                new DateTime(2026, 8, 1),
                Ref));
    }

    [Fact]
    public void Ozel_ayni_gun_gecerli()
    {
        var gun = new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc);
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Ozel, gun, gun, Ref);
        Assert.Equal(gun, bas);
        Assert.True(bit >= bas);
    }

    [Fact]
    public void Varsayilan_BuAy()
    {
        var (bas, _) = RaporKurallari.DonemCoz(null, null, null, Ref);
        Assert.Equal(new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc), bas);
    }
}

public class RaporYetkiTests
{
    [Fact]
    public void Katalog_rapor_kodlari()
    {
        Assert.Contains(YetkiKodlari.Rapor.Goruntule, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Satis, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Alis, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Kasa, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Stok, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Cari, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Urun, YetkiKodlari.ErpYetkiKatalogu);
        Assert.Contains(YetkiKodlari.Rapor.Tamir, YetkiKodlari.ErpYetkiKatalogu);
    }

    [Fact]
    public void SayfadanUret_rapor_alt_yetkiler()
    {
        var kodlar = YetkiKodlari.SayfadanUret("RAPOR", true, false).ToList();
        Assert.Contains(YetkiKodlari.Rapor.Goruntule, kodlar);
        Assert.Contains(YetkiKodlari.Rapor.Satis, kodlar);
        Assert.Contains(YetkiKodlari.Rapor.Tamir, kodlar);
        Assert.Contains("RAPOR_GORUNTULE", kodlar);
    }

    [Fact]
    public void Esdegerler_rapor_satis_goruntule()
    {
        var es = YetkiKodlari.Esdegerler(YetkiKodlari.Rapor.Satis).ToList();
        Assert.Contains(YetkiKodlari.Rapor.Goruntule, es);
        Assert.Contains("RAPOR_GORUNTULE", es);
    }
}
