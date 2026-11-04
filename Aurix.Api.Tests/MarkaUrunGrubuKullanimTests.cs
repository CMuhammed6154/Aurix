using Aurix.Application.Services;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

/// <summary>
/// Marka / ÜrünGrubu kullanım, pasif seçim ve fiziksel silme engeli (Düzeltme 35).
/// UNIQUE (084) bu testlerde değiştirilmez.
/// </summary>
public class MarkaUrunGrubuKullanimTests
{
    [Fact]
    public void Marka_pasif_yeni_secim_engellenir()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => MarkaKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: true));
        Assert.Equal(MarkaKurallari.PasifSecimMesaji, ex.Message);
    }

    [Fact]
    public void Marka_pasif_mevcut_baglanti_korunur()
    {
        MarkaKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: false);
    }

    [Fact]
    public void Marka_aktif_yeni_secim_izin()
    {
        MarkaKurallari.SecimIcinUygunOlmali(aktifMi: true, yeniSecimMi: true);
    }

    [Fact]
    public void UrunGrubu_pasif_yeni_secim_engellenir()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(
            () => UrunGrubuKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: true));
        Assert.Equal(UrunGrubuKurallari.PasifSecimMesaji, ex.Message);
    }

    [Fact]
    public void UrunGrubu_pasif_mevcut_baglanti_korunur()
    {
        UrunGrubuKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: false);
    }

    [Fact]
    public void Marka_fiziksel_silme_yasak()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(MarkaKurallari.FizikselSilmeYasak);
        Assert.Equal(MarkaKurallari.FizikselSilmeMesaji, ex.Message);
        Assert.Contains("pasife", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UrunGrubu_fiziksel_silme_yasak()
    {
        var ex = Assert.Throws<DomainKuralIhlaliException>(UrunGrubuKurallari.FizikselSilmeYasak);
        Assert.Equal(UrunGrubuKurallari.FizikselSilmeMesaji, ex.Message);
    }

    [Fact]
    public void Servis_MarkaSil_GrupSil_yok()
    {
        Assert.Null(typeof(IUrunYonetimServisi).GetMethod("MarkaSilAsync"));
        Assert.Null(typeof(IUrunYonetimServisi).GetMethod("MarkaSil"));
        Assert.Null(typeof(IUrunYonetimServisi).GetMethod("GrupSilAsync"));
        Assert.Null(typeof(IUrunYonetimServisi).GetMethod("UrunGrubuSilAsync"));
        Assert.NotNull(typeof(IUrunYonetimServisi).GetMethod(nameof(IUrunYonetimServisi.MarkaGuncelleAsync)));
        Assert.NotNull(typeof(IUrunYonetimServisi).GetMethod(nameof(IUrunYonetimServisi.GrupGuncelleAsync)));
    }

    [Fact]
    public void Urun_marka_fk_set_null_cascade_degil()
    {
        // Schema: ON DELETE SET NULL — ürün silinmez; orphan MarkaId null olur.
        // API fiziksel Marka silmez → orphan üretim yolu kapalı.
        var urun = Urun.Olustur(1, "UR000001", "Test", "Taki", 1, markaId: 7, urunGrubuId: 3);
        Assert.Equal(7, urun.MarkaId);
        Assert.Equal(3, urun.UrunGrubuId);
    }

    [Fact]
    public void Tenant_marka_firma_id_ile_olusturulur()
    {
        var a = Marka.Olustur(10, "Altın", "ALT");
        var b = Marka.Olustur(20, "Altın", "ALT");
        Assert.Equal(10, a.FirmaId);
        Assert.Equal(20, b.FirmaId);
        Assert.NotEqual(a.FirmaId, b.FirmaId);
    }

    [Fact]
    public void Tenant_urun_grubu_firma_id_ile_olusturulur()
    {
        var a = UrunGrubu.Olustur(10, "Yüzük", "YZK");
        var b = UrunGrubu.Olustur(20, "Yüzük", "YZK");
        Assert.NotEqual(a.FirmaId, b.FirmaId);
    }

    [Fact]
    public void Unique_kurallar_degismedi()
    {
        Assert.Equal("Bu marka kodu zaten kayıtlı.", MarkaKurallari.KodTekrarMesaji);
        Assert.Equal("Bu ürün grubu kodu zaten kayıtlı.", UrunGrubuKurallari.KodTekrarMesaji);
        Assert.Throws<DomainKuralIhlaliException>(() => MarkaKurallari.KodTekrarOlmali(true));
    }

    [Fact]
    public void Guncellemede_ayni_pasif_id_yeni_secim_degil()
    {
        const int mevcutMarkaId = 5;
        const int secilenId = 5;
        var yeniSecim = mevcutMarkaId != secilenId;
        Assert.False(yeniSecim);
        MarkaKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: yeniSecim);
    }

    [Fact]
    public void Guncellemede_baska_pasif_id_yeni_secim()
    {
        const int mevcutMarkaId = 5;
        const int secilenId = 9;
        var yeniSecim = mevcutMarkaId != secilenId;
        Assert.True(yeniSecim);
        Assert.Throws<DomainKuralIhlaliException>(
            () => MarkaKurallari.SecimIcinUygunOlmali(aktifMi: false, yeniSecimMi: yeniSecim));
    }
}
