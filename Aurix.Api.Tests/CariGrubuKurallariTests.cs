using Aurix.Application.DTOs;
using Aurix.Application.Services;
using Aurix.Application.Validators;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;
using FluentValidation.TestHelper;

namespace Aurix.Api.Tests;

public class CariGrubuKurallariTests
{
    [Fact]
    public void CariGrubu_Olustur_basarili()
    {
        var g = CariGrubu.Olustur(10, "  Müşteri  ", " MUS ");
        Assert.Equal(10, g.FirmaId);
        Assert.Equal("Müşteri", g.Ad);
        Assert.Equal("MUS", g.Kod);
        Assert.True(g.AktifMi);
    }

    [Fact]
    public void CariGrubu_Olustur_adsiz_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => CariGrubu.Olustur(1, "  "));
    }

    [Fact]
    public void CariGrubu_Olustur_gecersiz_firma_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() => CariGrubu.Olustur(0, "Müşteri"));
    }

    [Fact]
    public void CariGrubu_Guncelle_ve_pasife_al()
    {
        var g = CariGrubu.Olustur(1, "Perakende", "PRK");
        g.Guncelle("Toptan", "TPT");
        Assert.Equal("Toptan", g.Ad);
        Assert.Equal("TPT", g.Kod);

        g.PasifeAl();
        Assert.False(g.AktifMi);
        g.AktifeAl();
        Assert.True(g.AktifMi);
    }

    [Fact]
    public void Cari_Olustur_CariGrubuId_opsiyonel_ve_saklanir()
    {
        var bos = Cari.Olustur(1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "A");
        Assert.Null(bos.CariGrubuId);

        var dolu = Cari.Olustur(
            1,
            "CR000002",
            CariTipleri.Kisi,
            1,
            adSoyad: "B",
            cariGrubuId: 7);
        Assert.Equal(7, dolu.CariGrubuId);
    }

    [Fact]
    public void Cari_BilgileriGuncelle_CariGrubuId_degistirilebilir()
    {
        var cari = Cari.Olustur(1, "CR000001", CariTipleri.Kisi, 1, adSoyad: "A", cariGrubuId: 3);
        cari.BilgileriGuncelle(CariTipleri.Kisi, 1, adSoyad: "A", cariGrubuId: 9);
        Assert.Equal(9, cari.CariGrubuId);

        cari.BilgileriGuncelle(CariTipleri.Kisi, 1, adSoyad: "A", cariGrubuId: null);
        Assert.Null(cari.CariGrubuId);
    }

    [Fact]
    public void CariGrubuYonetimServisi_fiziksel_silme_yok_pasif_var()
    {
        Assert.Null(typeof(ICariGrubuYonetimServisi).GetMethod("SilAsync"));
        Assert.Null(typeof(ICariGrubuYonetimServisi).GetMethod("Sil"));
        Assert.NotNull(typeof(ICariGrubuYonetimServisi).GetMethod(nameof(ICariGrubuYonetimServisi.PasifeAlAsync)));
    }

    [Fact]
    public void CariGrubuOlusturDto_validator_ad_zorunlu()
    {
        var v = new CariGrubuOlusturDtoValidator();
        v.TestValidate(new CariGrubuOlusturDto { Ad = "" }).ShouldHaveValidationErrorFor(x => x.Ad);
        v.TestValidate(new CariGrubuOlusturDto { Ad = "Müşteri", Kod = "M" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CariOlusturDto_CariGrubuId_sifir_reddedilir()
    {
        var v = new CariOlusturDtoValidator();
        var dto = new CariOlusturDto
        {
            CariTipi = "Kisi",
            MusteriMi = true,
            AdSoyad = "Test",
            CariGrubuId = 0
        };
        v.TestValidate(dto).ShouldHaveValidationErrorFor(x => x.CariGrubuId);
    }

    [Fact]
    public void CariListeDto_CariGrubu_uyumluluk_adi_doner()
    {
        var dto = new CariListeDto { CariGrubuAdi = "Müşteri" };
        Assert.Equal("Müşteri", dto.CariGrubu);
    }

    [Fact]
    public void CariGrubu_entity_FirmaId_tenant_alani()
    {
        var a = CariGrubu.Olustur(10, "Toptan", "TPT");
        var b = CariGrubu.Olustur(20, "Toptan", "TPT");
        Assert.Equal(10, a.FirmaId);
        Assert.Equal(20, b.FirmaId);
        Assert.Equal(a.Kod, b.Kod);
        // UNIQUE (FirmaId, Kod) — aynı kod farklı firmada geçerli
    }

    [Fact]
    public void Cari_entity_serbest_CariGrubu_metin_alani_yok()
    {
        Assert.Null(typeof(Cari).GetProperty("CariGrubu"));
        Assert.NotNull(typeof(Cari).GetProperty(nameof(Cari.CariGrubuId)));
    }

    [Fact]
    public void Domain_CariGrubu_pasife_alma_fiziksel_silme_degil()
    {
        var g = CariGrubu.Olustur(1, "X", "X");
        g.PasifeAl();
        Assert.False(g.AktifMi);
        Assert.Equal("X", g.Ad);
    }
}
