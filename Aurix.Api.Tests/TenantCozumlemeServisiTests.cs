using Aurix.Application.DTOs;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Services;
using Aurix.Infrastructure.Tenant;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aurix.Api.Tests;

public class TenantCozumlemeServisiTests
{
    [Theory]
    [InlineData("kuyumcu_a", "kuyumcu_a")]
    [InlineData("Firma-1", "firma-1")]
    public void AltAlanAdiAyikla_Header_Oncelikli(string header, string beklenen)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = header;
        ctx.Request.Host = new HostString("api.aurix.com");

        var sonuc = TenantCozumlemeServisi.AltAlanAdiAyikla(ctx);
        Assert.Equal(beklenen, sonuc);
    }

    [Fact]
    public void AltAlanAdiAyikla_Subdomain_Hosttan()
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString("kuyumcua.aurix.com");

        var sonuc = TenantCozumlemeServisi.AltAlanAdiAyikla(ctx);
        Assert.Equal("kuyumcua", sonuc);
    }

    [Theory]
    [InlineData("localhost")]
    [InlineData("127.0.0.1")]
    [InlineData("api.aurix.com")]
    [InlineData("www.aurix.com")]
    public void AltAlanAdiAyikla_RezerveVeyaLokal_Null(string host)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Host = new HostString(host);

        Assert.Null(TenantCozumlemeServisi.AltAlanAdiAyikla(ctx));
    }

    /// <summary>C-14: Firma bulunsa bile geçersiz/süresi dolmuş lisansla tenant çözümü reddedilir.</summary>
    [Fact]
    public async Task CozumleAsync_lisans_gecersizse_reddeder()
    {
        var firma = new Firma
        {
            Id = 1,
            AltAlanAdi = "demo",
            VeritabaniAdi = "aurix_demo",
            SifreliBaglantiBilgisi = "sifreli-bilgi",
            AktifMi = true
        };
        var fake = new SahteFirmaBulmaServisi(
            firma,
            new LisansDurumuSonucu { GecerliMi = false, Moduller = [] });
        var servis = new TenantCozumlemeServisi(fake, NullLogger<TenantCozumlemeServisi>.Instance);
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = "demo";

        var sonuc = await servis.CozumleAsync(ctx);

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.LisansGecersiz, sonuc.HataKodu);
        Assert.Equal(StatusCodes.Status403Forbidden, sonuc.StatusCode);
    }

    /// <summary>Firma pasifse lisans durumuna hiç bakılmadan reddedilir (mevcut davranış korunur).</summary>
    [Fact]
    public async Task CozumleAsync_firma_pasifse_lisansa_bakmadan_reddeder()
    {
        var firma = new Firma
        {
            Id = 1,
            AltAlanAdi = "demo",
            VeritabaniAdi = "aurix_demo",
            SifreliBaglantiBilgisi = "sifreli-bilgi",
            AktifMi = false
        };
        var fake = new SahteFirmaBulmaServisi(firma, lisansCagrilirsaFirlat: true);
        var servis = new TenantCozumlemeServisi(fake, NullLogger<TenantCozumlemeServisi>.Instance);
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = "demo";

        var sonuc = await servis.CozumleAsync(ctx);

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.TenantPasif, sonuc.HataKodu);
        Assert.False(fake.LisansDurumuCagrildi);
    }

    /// <summary>Lisans geçerli ama bağlantı bilgisi boşsa (mevcut kural) yine reddedilir.</summary>
    [Fact]
    public async Task CozumleAsync_lisans_gecerli_baglanti_boşsa_reddeder()
    {
        var firma = new Firma
        {
            Id = 1,
            AltAlanAdi = "demo",
            VeritabaniAdi = "aurix_demo",
            SifreliBaglantiBilgisi = null,
            AktifMi = true
        };
        var fake = new SahteFirmaBulmaServisi(
            firma,
            new LisansDurumuSonucu { GecerliMi = true, Moduller = ["Cari", "Kur"] });
        var servis = new TenantCozumlemeServisi(fake, NullLogger<TenantCozumlemeServisi>.Instance);
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TenantCozumlemeServisi.HeaderAdi] = "demo";

        var sonuc = await servis.CozumleAsync(ctx);

        Assert.False(sonuc.Basarili);
        Assert.Equal(HataKodlari.TenantBaglanti, sonuc.HataKodu);
        Assert.True(fake.LisansDurumuCagrildi);
    }

    private sealed class SahteFirmaBulmaServisi : IFirmaBulmaServisi
    {
        private readonly Firma? _firma;
        private readonly LisansDurumuSonucu _lisansDurumu;
        private readonly bool _lisansCagrilirsaFirlat;

        public bool LisansDurumuCagrildi { get; private set; }

        public SahteFirmaBulmaServisi(
            Firma? firma,
            LisansDurumuSonucu? lisansDurumu = null,
            bool lisansCagrilirsaFirlat = false)
        {
            _firma = firma;
            _lisansDurumu = lisansDurumu ?? new LisansDurumuSonucu { GecerliMi = true, Moduller = [] };
            _lisansCagrilirsaFirlat = lisansCagrilirsaFirlat;
        }

        public Task<Firma?> AltAlanAdinaGoreBulAsync(string altAlanAdi) => Task.FromResult(_firma);

        public Task<bool> LisansGecerliMiAsync(int firmaId) => Task.FromResult(_lisansDurumu.GecerliMi);

        public Task<LisansDurumuSonucu> LisansDurumuAsync(int firmaId)
        {
            LisansDurumuCagrildi = true;
            if (_lisansCagrilirsaFirlat)
            {
                throw new InvalidOperationException("Lisans durumu bu test senaryosunda çağrılmamalıydı.");
            }

            return Task.FromResult(_lisansDurumu);
        }
    }
}
