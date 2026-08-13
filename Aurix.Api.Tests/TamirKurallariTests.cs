using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Api.Tests;

public class TamirKurallariTests
{
    [Fact]
    public void Durum_akisi_beklemede_izinli()
    {
        TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Beklemede, TamirDurumlari.Islemde);
        TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Beklemede, TamirDurumlari.Iptal);
    }

    [Fact]
    public void Durum_atlama_red()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Beklemede, TamirDurumlari.TeslimeHazir));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Beklemede, TamirDurumlari.Tamamlandi));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Islemde, TamirDurumlari.TeslimeHazir));
    }

    [Fact]
    public void Teslim_edildi_yalniz_teslim_islemi()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.TeslimeHazir, TamirDurumlari.TeslimEdildi));
    }

    [Fact]
    public void Kapali_yeniden_acilamaz()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.TeslimEdildi, TamirDurumlari.Islemde));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Iptal, TamirDurumlari.Beklemede));
    }

    [Fact]
    public void Teslim_yalniz_tamamlandi_veya_teslime_hazir()
    {
        TamirKurallari.TeslimEdilebilirOlmali(TamirDurumlari.Tamamlandi);
        TamirKurallari.TeslimEdilebilirOlmali(TamirDurumlari.TeslimeHazir);
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.TeslimEdilebilirOlmali(TamirDurumlari.Beklemede));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.TeslimEdilebilirOlmali(TamirDurumlari.Islemde));
        Assert.Throws<DomainKuralIhlaliException>(() =>
            TamirKurallari.TeslimEdilebilirOlmali(TamirDurumlari.Iptal));
    }

    [Fact]
    public void Stok_iadesi_yalniz_teslim_veya_iptal()
    {
        Assert.False(TamirKurallari.StokIadesiGerekliMi(TamirDurumlari.Tamamlandi));
        Assert.False(TamirKurallari.StokIadesiGerekliMi(TamirDurumlari.TeslimeHazir));
        Assert.False(TamirKurallari.StokIadesiGerekliMi(TamirDurumlari.Islemde));
        Assert.True(TamirKurallari.StokIadesiGerekliMi(TamirDurumlari.TeslimEdildi));
        Assert.True(TamirKurallari.StokIadesiGerekliMi(TamirDurumlari.Iptal));
    }

    [Fact]
    public void Sonraki_durumlar_ui_ile_uyumlu()
    {
        Assert.Equal(
            [TamirDurumlari.Islemde, TamirDurumlari.Iptal],
            TamirKurallari.SonrakiDurumlar(TamirDurumlari.Beklemede));
        Assert.Contains(TamirDurumlari.Tamamlandi, TamirKurallari.SonrakiDurumlar(TamirDurumlari.Islemde));
        Assert.Contains(TamirDurumlari.TeslimeHazir, TamirKurallari.SonrakiDurumlar(TamirDurumlari.Tamamlandi));
        Assert.DoesNotContain(
            TamirDurumlari.TeslimEdildi,
            TamirKurallari.SonrakiDurumlar(TamirDurumlari.TeslimeHazir));
    }

    [Fact]
    public void Tamamlandi_teslime_hazir_gecisi()
    {
        TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.Tamamlandi, TamirDurumlari.TeslimeHazir);
        TamirKurallari.DurumGecisiniDogrula(TamirDurumlari.TeslimeHazir, TamirDurumlari.Tamamlandi);
    }
}
