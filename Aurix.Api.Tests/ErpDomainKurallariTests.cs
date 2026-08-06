using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

/// <summary>Test için somut şube ERP varlığı (modül entity'si değil).</summary>
file sealed class OrnekSubeKaydi : SubeErpVarlikTemeli
{
    public string Ad { get; set; } = string.Empty;
}

public class ErpDomainKurallariTests
{
    [Fact]
    public void FirmaKimlik_sifir_veya_negatif_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => new FirmaKimlik(0));
        Assert.Throws<DomainDogrulamaException>(() => SubeKimlik.Olustur(-1));
        Assert.Throws<DomainDogrulamaException>(() => KullaniciKimlik.Olustur(0));
    }

    [Fact]
    public void YeniSubeKaydiHazirla_baglam_ve_denetim_doldurur()
    {
        var kayit = new OrnekSubeKaydi();
        ErpKayitKurallari.YeniSubeKaydiHazirla(kayit, firmaId: 10, subeId: 3, kullaniciId: 7);

        Assert.Equal(10, kayit.FirmaId);
        Assert.Equal(3, kayit.SubeId);
        Assert.Equal(7, kayit.OlusturanKullaniciId);
        Assert.True(kayit.AktifMi);
        Assert.NotEqual(Guid.Empty, kayit.Guid);
    }

    [Fact]
    public void CalismaBaglamiUyumuDogrula_uyumsuz_firmada_hata()
    {
        var kayit = new OrnekSubeKaydi { FirmaId = 1, SubeId = 2 };
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => ErpKayitKurallari.CalismaBaglamiUyumuDogrula(kayit, 99, 2));
        Assert.Equal(DomainHataKodlari.FirmaUyumsuz, ex.Kod);
    }

    [Fact]
    public void GuncellemeIcinDogrula_pasif_kayitta_hata()
    {
        var kayit = new OrnekSubeKaydi { FirmaId = 1, SubeId = 2, AktifMi = false };
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => ErpKayitKurallari.GuncellemeIcinDogrula(kayit, 1, 2, kullaniciId: 5, "Örnek"));
        Assert.Equal(DomainHataKodlari.PasifKayit, ex.Kod);
    }

    [Fact]
    public void GuncellemeIcinDogrula_aktif_kayitta_denetim_yazar()
    {
        var kayit = new OrnekSubeKaydi { FirmaId = 1, SubeId = 2, AktifMi = true };
        ErpKayitKurallari.GuncellemeIcinDogrula(kayit, 1, 2, kullaniciId: 5);
        Assert.Equal(5, kayit.GuncelleyenKullaniciId);
        Assert.NotNull(kayit.GuncellemeTarihi);
    }

    [Fact]
    public void FirmaCalismaKurallari_CalismaBaglamiDogrula_eksik_kimlikte_hata()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => FirmaCalismaKurallari.CalismaBaglamiDogrula(1, 0, 1));
        Assert.Equal(DomainHataKodlari.CalismaBaglami, ex.Kod);
    }

    [Fact]
    public void AktifPasif_metotlari()
    {
        var kayit = new OrnekSubeKaydi { AktifMi = true };
        kayit.PasifYap();
        Assert.False(kayit.AktifMi);
        Assert.Throws<DomainKuralIhlaliException>(
            () => AktiflikKurallari.IslemIcinAktifOlmali(kayit));
        kayit.AktifYap();
        AktiflikKurallari.IslemIcinAktifOlmali(kayit);
    }
}
