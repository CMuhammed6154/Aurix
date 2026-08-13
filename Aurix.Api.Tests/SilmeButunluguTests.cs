using Aurix.Application.Authorization;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>
/// Ürün / Cari fiziksel silme ve pasifleştirme bütünlüğü (domain + yetki yüzeyi).
/// Kullanım EXISTS kontrolleri repository'de FirmaId ile uygulanır; burada kural kapısı doğrulanır.
/// </summary>
public class SilmeButunluguTests
{
    // —— Ürün ——

    [Fact]
    public void Urun_kullanilmamissa_silinebilir()
    {
        UrunKurallari.SilinebilirOlmali(stokVeyaHareketVarMi: false);
    }

    [Fact]
    public void Urun_stok_hareketi_olan_silinemez()
    {
        AssertKullanimEngeli(UrunKurallari.SilinebilirOlmali, "stok veya ticari hareketlerde kullanıldığı için silinemez");
    }

    [Fact]
    public void Urun_satis_alis_veya_tamir_kullanimi_silinemez()
    {
        // Repository SatisKalem / AlisKalem / Tamir EXISTS → aynı domain kapısı
        AssertKullanimEngeli(UrunKurallari.SilinebilirOlmali, "pasif hale getirebilirsiniz");
    }

    [Fact]
    public void Urun_pasiflestirme_calisir()
    {
        var urun = OrnekUrun();
        Assert.True(urun.AktifMi);
        urun.PasifeAl(7);
        Assert.False(urun.AktifMi);
        Assert.Equal(7, urun.GuncelleyenKullaniciId);
        urun.AktifeAl(8);
        Assert.True(urun.AktifMi);
    }

    [Fact]
    public void Urun_sil_yetkisi_goruntulemeden_ayridir()
    {
        Assert.Equal("Urun.Sil", YetkiKodlari.Urun.Sil);
        Assert.Equal("Urun.PasifYap", YetkiKodlari.Urun.PasifYap);
        Assert.Contains(YetkiKodlari.Urun.Sil, YetkiKodlari.ErpYetkiKatalogu);
        Assert.DoesNotContain(YetkiKodlari.Urun.Sil, YetkiKodlari.Esdegerler(YetkiKodlari.Urun.Goruntule));
    }

    [Fact]
    public void Urun_firma_uyumu_tenant_izolasyonu()
    {
        var urun = OrnekUrun(firmaId: 10);
        UrunKurallari.FirmaUyumuDogrula(urun, 10);
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => UrunKurallari.FirmaUyumuDogrula(urun, 99));
        Assert.Equal(DomainHataKodlari.FirmaUyumsuz, ex.Kod);
    }

    // —— Cari ——

    [Fact]
    public void Cari_kullanilmamissa_silinebilir()
    {
        CariKurallari.SilinebilirOlmali(kullanimVarMi: false);
    }

    [Fact]
    public void Cari_carihareket_olan_silinemez()
    {
        AssertKullanimEngeli(CariKurallari.SilinebilirOlmali, "ticari işlemlerde kullanıldığı için silinemez");
    }

    [Fact]
    public void Cari_satis_alis_odeme_tahsilat_veya_tamir_kullanimi_silinemez()
    {
        // Repository Satis / Alis / KasaHareket / Tamir EXISTS → aynı domain kapısı
        AssertKullanimEngeli(CariKurallari.SilinebilirOlmali, "pasif hale getirebilirsiniz");
    }

    [Fact]
    public void Cari_pasiflestirme_calisir()
    {
        var cari = Cari.Olustur(1, "CR000099", CariTipleri.Kisi, 1, adSoyad: "Test");
        Assert.True(cari.AktifMi);
        cari.PasifeAl(3);
        Assert.False(cari.AktifMi);
        cari.AktifeAl(4);
        Assert.True(cari.AktifMi);
    }

    [Fact]
    public void Cari_sil_yetkisi_goruntulemeden_ayridir()
    {
        Assert.Equal("Cari.Sil", YetkiKodlari.Cari.Sil);
        Assert.Contains(YetkiKodlari.Cari.Sil, YetkiKodlari.ErpYetkiKatalogu);
        Assert.DoesNotContain(YetkiKodlari.Cari.Sil, YetkiKodlari.Esdegerler(YetkiKodlari.Cari.Goruntule));
    }

    [Fact]
    public void Cari_firma_uyumu_tenant_izolasyonu()
    {
        var cari = Cari.Olustur(10, "CR000010", CariTipleri.Kisi, 1, adSoyad: "A");
        CariKurallari.FirmaUyumuDogrula(cari, 10);
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => CariKurallari.FirmaUyumuDogrula(cari, 99));
        Assert.Equal(DomainHataKodlari.FirmaUyumsuz, ex.Kod);
    }

    [Fact]
    public void Silme_fk_restrict_kullanım_engeli_orphan_onler()
    {
        // Stok/Satış/Alış/Tamir/Kasa → Urun/Cari FK: CASCADE yok (NO ACTION).
        // Uygulama kullanım varsa silmeyi engeller; CASCADE ile geçmiş silinmez.
        UrunKurallari.SilinebilirOlmali(false);
        Assert.Throws<DomainKuralIhlaliException>(() => UrunKurallari.SilinebilirOlmali(true));
        CariKurallari.SilinebilirOlmali(false);
        Assert.Throws<DomainKuralIhlaliException>(() => CariKurallari.SilinebilirOlmali(true));
    }

    private static void AssertKullanimEngeli(Action<bool> kural, string mesajParcasi)
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(() => kural(true));
        Assert.Contains(mesajParcasi, ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static Urun OrnekUrun(int firmaId = 1) =>
        Urun.Olustur(
            firmaId,
            "UR000001",
            "Test Ürün",
            UrunTipleri.Sarf,
            olusturanKullaniciId: 1);
}
