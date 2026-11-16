using Aurix.Infrastructure.Helpers;

namespace Aurix.Api.Tests;

public class HassasVeriTemizleyiciTests
{
    [Fact]
    public void UrlTemizle_token_parametresini_maskeler()
    {
        var sonuc = HassasVeriTemizleyici.UrlTemizle("/api/kimlik/yenile?token=abc123XYZ");
        Assert.DoesNotContain("abc123XYZ", sonuc);
        Assert.Equal("/api/kimlik/yenile?token=***", sonuc);
    }

    [Theory]
    [InlineData("token")]
    [InlineData("TOKEN")]
    [InlineData("Token")]
    [InlineData("access_token")]
    [InlineData("ACCESS_TOKEN")]
    [InlineData("accessToken")]
    [InlineData("refresh_token")]
    [InlineData("refreshToken")]
    [InlineData("password")]
    [InlineData("PASSWORD")]
    [InlineData("secret")]
    [InlineData("api_key")]
    [InlineData("apiKey")]
    [InlineData("API-KEY")]
    [InlineData("authorization")]
    [InlineData("Authorization")]
    [InlineData("code")]
    public void UrlTemizle_buyuk_kucuk_harf_ve_ayrac_farkliliklarinda_dogru_tespit_eder(string anahtar)
    {
        var sonuc = HassasVeriTemizleyici.UrlTemizle($"/api/x?{anahtar}=gizliDeger123");
        Assert.DoesNotContain("gizliDeger123", sonuc);
        Assert.Contains($"{anahtar}=***", sonuc);
    }

    [Fact]
    public void UrlTemizle_birden_fazla_hassas_parametreyi_maskeler()
    {
        var sonuc = HassasVeriTemizleyici.UrlTemizle(
            "/api/dis-entegrasyon?token=t1&refresh_token=t2&password=p1&kullaniciAdi=ahmet");

        Assert.DoesNotContain("t1", sonuc);
        Assert.DoesNotContain("t2", sonuc);
        Assert.DoesNotContain("p1", sonuc);
        Assert.Contains("token=***", sonuc);
        Assert.Contains("refresh_token=***", sonuc);
        Assert.Contains("password=***", sonuc);
        // Hassas olmayan parametre olduğu gibi kalmalı.
        Assert.Contains("kullaniciAdi=ahmet", sonuc);
    }

    [Fact]
    public void UrlTemizle_hassas_olmayan_parametreleri_degistirmez()
    {
        var sonuc = HassasVeriTemizleyici.UrlTemizle("/api/urun?sayfa=2&sayfaBoyutu=20&arama=yuzuk");
        Assert.Equal("/api/urun?sayfa=2&sayfaBoyutu=20&arama=yuzuk", sonuc);
    }

    [Fact]
    public void UrlTemizle_bos_metin_bos_doner()
    {
        Assert.Equal(string.Empty, HassasVeriTemizleyici.UrlTemizle(""));
        Assert.Equal(string.Empty, HassasVeriTemizleyici.UrlTemizle(null));
    }

    [Fact]
    public void UrlTemizle_query_string_yoksa_oldugu_gibi_doner()
    {
        Assert.Equal("/api/urun/42", HassasVeriTemizleyici.UrlTemizle("/api/urun/42"));
    }

    [Fact]
    public void UrlTemizle_soru_isareti_var_ama_sorgu_bossa_oldugu_gibi_doner()
    {
        Assert.Equal("/api/urun?", HassasVeriTemizleyici.UrlTemizle("/api/urun?"));
    }

    [Fact]
    public void UrlTemizle_anahtari_olmayan_parcayi_bozmaz()
    {
        // "=" içermeyen bir query parçası (örn. tekil flag) dokunulmadan kalır.
        var sonuc = HassasVeriTemizleyici.UrlTemizle("/api/urun?aktif&token=xyz");
        Assert.Contains("aktif", sonuc);
        Assert.Contains("token=***", sonuc);
        Assert.DoesNotContain("xyz", sonuc);
    }

    [Fact]
    public void UrlTemizle_orijinal_metni_degistirmez_yeni_metin_doner()
    {
        var girdi = "/api/kimlik/yenile?token=abc";
        var sonuc = HassasVeriTemizleyici.UrlTemizle(girdi);
        Assert.Equal("/api/kimlik/yenile?token=abc", girdi); // girdi değişmedi (string immutable + saf fonksiyon)
        Assert.NotEqual(girdi, sonuc);
    }

    [Fact]
    public void Temizle_authorization_header_degerini_maskeler()
    {
        var ham = "Authorization: Bearer eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0.dGVzdFNpZ25hdHVyZQ";
        var temiz = HassasVeriTemizleyici.Temizle(ham);
        Assert.DoesNotContain("eyJhbGciOiJIUzI1NiJ9", temiz);
        Assert.Contains("***", temiz);
    }

    [Fact]
    public void Temizle_body_benzeri_metinde_sifre_alanini_maskeler()
    {
        var ham = "{\"email\":\"user@firma.com\",\"sifre\":\"GizliParola123\"}";
        var temiz = HassasVeriTemizleyici.Temizle(ham);
        Assert.DoesNotContain("GizliParola123", temiz);
        Assert.Contains("user@firma.com", temiz);
    }

    [Fact]
    public void Temizle_exception_mesajindaki_connection_stringi_maskeler()
    {
        var ham = "Npgsql.NpgsqlException: Host=db.internal;Database=firma_x;Username=u;Password=cokGizli";
        var temiz = HassasVeriTemizleyici.Temizle(ham);
        Assert.DoesNotContain("cokGizli", temiz);
        Assert.DoesNotContain("firma_x", temiz);
    }
}
