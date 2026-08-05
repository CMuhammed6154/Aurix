using Aurix.Application.DTOs;

namespace Aurix.Api.Tests;

public class ApiYanitTests
{
    [Fact]
    public void Basarili_Zarf_AlanlariDolu()
    {
        var istekId = Guid.NewGuid();
        var yanit = ApiYanitFabrikasi.Basarili(new { Id = 1 }, istekId, "Tamam");
        Assert.True(yanit.Basarili);
        Assert.Equal("Tamam", yanit.Mesaj);
        Assert.Equal(istekId, yanit.IstekId);
        Assert.NotNull(yanit.Veri);
    }

    [Fact]
    public void Hata_Zarf_ValidationKodu()
    {
        var istekId = Guid.NewGuid();
        var yanit = ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.Validation,
            "Doğrulama hatası.",
            ["E-posta zorunludur.", "Şifre zorunludur."]);

        Assert.False(yanit.Basarili);
        Assert.Equal(HataKodlari.Validation, yanit.Kod);
        Assert.Equal(2, yanit.Hatalar.Count);
        Assert.Equal(istekId, yanit.IstekId);
    }

    [Fact]
    public void Sayfalama_HesaplarDogru()
    {
        var kaynak = Enumerable.Range(1, 25).ToList();
        var sayfa = ApiYanitFabrikasi.Sayfala(kaynak, sayfa: 2, sayfaBoyutu: 10);
        Assert.Equal(25, sayfa.ToplamKayit);
        Assert.Equal(2, sayfa.Sayfa);
        Assert.Equal(10, sayfa.SayfaBoyutu);
        Assert.Equal(3, sayfa.ToplamSayfa);
        Assert.Equal(10, sayfa.Veriler.Count);
        Assert.Equal(11, sayfa.Veriler[0]);
    }
}
