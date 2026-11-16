using Aurix.Application.Authorization;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class RaporKurallariTests
{
    // 2026-08-12T15:00:00Z = Türkiye saatiyle 2026-08-12 18:00 (TR takvim günü: 12 Ağustos).
    private static readonly DateTime Ref = new(2026, 8, 12, 15, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Bugun_aralik_turkiye_gun_sinirina_gore()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Bugun, null, null, Ref);
        // TR 12 Ağustos 00:00 → UTC 11 Ağustos 21:00
        Assert.Equal(new DateTime(2026, 8, 11, 21, 0, 0, DateTimeKind.Utc), bas);
        // TR 13 Ağustos 00:00'dan 1 tick önce → UTC 12 Ağustos 20:59:59.9999999
        Assert.Equal(
            new DateTime(2026, 8, 12, 21, 0, 0, DateTimeKind.Utc).AddTicks(-1),
            bit);
        Assert.Equal(DateTimeKind.Utc, bas.Kind);
        Assert.Equal(DateTimeKind.Utc, bit.Kind);
    }

    [Fact]
    public void Dun_aralik()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.Dun, null, null, Ref);
        Assert.Equal(new DateTime(2026, 8, 10, 21, 0, 0, DateTimeKind.Utc), bas);
        Assert.True(bit < Ref);
    }

    [Fact]
    public void BuHafta_pazartesi()
    {
        var (bas, _) = RaporKurallari.DonemCoz(RaporTarihDonemleri.BuHafta, null, null, Ref);
        // Haftanın TR takvim-günü Pazartesi'si 10 Ağustos → UTC karşılığı 9 Ağustos 21:00
        Assert.Equal(new DateTime(2026, 8, 9, 21, 0, 0, DateTimeKind.Utc), bas);
    }

    [Fact]
    public void BuAy_ve_GecenAy()
    {
        var (bas, bit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.BuAy, null, null, Ref);
        // TR 1 Ağustos 00:00 → UTC 31 Temmuz 21:00
        Assert.Equal(new DateTime(2026, 7, 31, 21, 0, 0, DateTimeKind.Utc), bas);
        Assert.True(bit.Month == 8 || (bit.Month == 7 && bit.Day == 31));

        var (gBas, gBit) = RaporKurallari.DonemCoz(RaporTarihDonemleri.GecenAy, null, null, Ref);
        Assert.Equal(new DateTime(2026, 6, 30, 21, 0, 0, DateTimeKind.Utc), gBas);
        Assert.Equal(7, gBit.Month);
    }

    [Fact]
    public void Gece_yarisini_gecen_an_dogru_turkiye_gunune_duser()
    {
        // UTC 2026-08-04T21:30:00Z = TR 2026-08-05 00:30 → "bugün" TR'de 5 Ağustos'tur.
        var referansGeceYarisiSonrasi = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc);
        var (bas, bit) = RaporKurallari.DonemCoz(
            RaporTarihDonemleri.Bugun, null, null, referansGeceYarisiSonrasi);

        // Aynı TR günü (5 Ağustos) içindeki bir an aralığa dahil olmalı.
        var ayniTrGunuIcindeOlay = new DateTime(2026, 8, 4, 22, 0, 0, DateTimeKind.Utc);
        Assert.InRange(ayniTrGunuIcindeOlay, bas, bit);

        // Önceki TR günü (4 Ağustos, TR 23:00) içindeki bir olay aralığa dahil OLMAMALI.
        var oncekiTrGunuOlayi = new DateTime(2026, 8, 4, 20, 0, 0, DateTimeKind.Utc);
        Assert.True(oncekiTrGunuOlayi < bas);
    }

    [Fact]
    public void Gece_yarisindan_once_dogru_turkiye_gunune_duser()
    {
        // UTC 2026-08-04T20:30:00Z = TR 2026-08-04 23:30 → "bugün" TR'de hâlâ 4 Ağustos'tur.
        var referansGeceYarisindanOnce = new DateTime(2026, 8, 4, 20, 30, 0, DateTimeKind.Utc);
        var (bas, bit) = RaporKurallari.DonemCoz(
            RaporTarihDonemleri.Bugun, null, null, referansGeceYarisindanOnce);

        Assert.InRange(referansGeceYarisindanOnce, bas, bit);
        // 5 Ağustos TR gününe ait bir olay bu aralığa dahil OLMAMALI.
        var sonrakiTrGunuOlayi = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc);
        Assert.True(sonrakiTrGunuOlayi > bit);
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
        Assert.Equal(new DateTime(2026, 7, 31, 21, 0, 0, DateTimeKind.Utc), bas);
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
