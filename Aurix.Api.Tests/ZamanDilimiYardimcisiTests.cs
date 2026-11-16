using Aurix.Domain.Helpers;

namespace Aurix.Api.Tests;

public class ZamanDilimiYardimcisiTests
{
    [Fact]
    public void TurkiyeTarihi_ayni_gun_icin_dogru_hesaplanir()
    {
        // TR +03:00 (DST yok) → UTC 10:00, TR'de 13:00, aynı takvim günü.
        var utc = new DateTime(2026, 8, 12, 10, 0, 0, DateTimeKind.Utc);
        var trTarih = ZamanDilimiYardimcisi.TurkiyeTarihi(utc);
        Assert.Equal(new DateTime(2026, 8, 12), trTarih);
    }

    [Fact]
    public void TurkiyeTarihi_gece_yarisini_gecen_an_bir_sonraki_gune_duser()
    {
        // UTC 21:30 → TR 00:30 (ertesi gün).
        var utc = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc);
        var trTarih = ZamanDilimiYardimcisi.TurkiyeTarihi(utc);
        Assert.Equal(new DateTime(2026, 8, 5), trTarih);
    }

    [Fact]
    public void TurkiyeTarihi_gece_yarisindan_once_ayni_gunde_kalir()
    {
        // UTC 20:30 → TR 23:30 (hâlâ aynı gün).
        var utc = new DateTime(2026, 8, 4, 20, 30, 0, DateTimeKind.Utc);
        var trTarih = ZamanDilimiYardimcisi.TurkiyeTarihi(utc);
        Assert.Equal(new DateTime(2026, 8, 4), trTarih);
    }

    [Fact]
    public void TurkiyeGunBaslangiciUtc_sabit_uc_saat_fark_uretir()
    {
        var gun = new DateTime(2026, 8, 5);
        var utc = ZamanDilimiYardimcisi.TurkiyeGunBaslangiciUtc(gun);
        Assert.Equal(new DateTime(2026, 8, 4, 21, 0, 0, DateTimeKind.Utc), utc);
        Assert.Equal(DateTimeKind.Utc, utc.Kind);
    }

    [Fact]
    public void TurkiyeTarihi_ve_TurkiyeGunBaslangiciUtc_round_trip_kayma_olusturmaz()
    {
        var orijinalUtc = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc);
        var trTarih = ZamanDilimiYardimcisi.TurkiyeTarihi(orijinalUtc);
        var gunBaslangiciUtc = ZamanDilimiYardimcisi.TurkiyeGunBaslangiciUtc(trTarih);

        // Gün başlangıcı, orijinal ana eşit veya ondan önce olmalı (aynı TR günü içinde).
        Assert.True(gunBaslangiciUtc <= orijinalUtc);
        Assert.True(orijinalUtc - gunBaslangiciUtc < TimeSpan.FromHours(24));
    }

    [Fact]
    public void UtcdenTurkiyeyeCevir_uc_saat_ekler()
    {
        var utc = new DateTime(2026, 8, 12, 10, 0, 0, DateTimeKind.Utc);
        var tr = ZamanDilimiYardimcisi.UtcdenTurkiyeyeCevir(utc);
        Assert.Equal(new DateTime(2026, 8, 12, 13, 0, 0), tr);
    }

    [Fact]
    public void Unspecified_kind_girdi_utc_olarak_kabul_edilir_kaydirilmaz()
    {
        var unspecified = new DateTime(2026, 8, 12, 10, 0, 0, DateTimeKind.Unspecified);
        var utc = new DateTime(2026, 8, 12, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(
            ZamanDilimiYardimcisi.TurkiyeTarihi(unspecified),
            ZamanDilimiYardimcisi.TurkiyeTarihi(utc));
    }
}
