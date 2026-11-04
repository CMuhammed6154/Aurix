using System.Text.Json;
using Aurix.Application.Helpers;
using Aurix.Application.Options;

namespace Aurix.Api.Tests;

public class CorsProductionConfigTests
{
    private static string ApiKok =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Aurix.Api"));

    [Fact]
    public void Production_appsettings_localhost_icermez()
    {
        var yol = Path.Combine(ApiKok, "appsettings.Production.json");
        Assert.True(File.Exists(yol), "appsettings.Production.json eksik");
        var json = File.ReadAllText(yol);
        Assert.DoesNotContain("localhost", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("127.0.0.1", json);
    }

    [Fact]
    public void Base_appsettings_cors_uydurma_domain_yok_bos_guvenli()
    {
        var yol = Path.Combine(ApiKok, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(yol));
        var cors = doc.RootElement.GetProperty("Cors");
        Assert.True(cors.GetProperty("HttpsZorunluMu").GetBoolean());
        Assert.Empty(cors.GetProperty("IzinliOriginler").EnumerateArray());
        Assert.Empty(cors.GetProperty("IzinliHostSonEki").EnumerateArray());
    }

    [Fact]
    public void Production_bos_cors_localhost_ve_her_origin_red()
    {
        var ayar = new CorsAyarlari
        {
            IzinliOriginler = [],
            IzinliHostSonEki = [],
            HttpsZorunluMu = true
        };
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://localhost:5174", ayar));
        Assert.False(CorsOriginKurallari.OriginIzinliMi("http://127.0.0.1:5173", ayar));
        Assert.False(CorsOriginKurallari.OriginIzinliMi("https://evil.example.com", ayar));
    }

    [Fact]
    public void Program_cs_AllowAnyOrigin_kullanmiyor()
    {
        var yol = Path.Combine(ApiKok, "Program.cs");
        var kaynak = File.ReadAllText(yol);
        Assert.DoesNotContain("AllowAnyOrigin()", kaynak);
        Assert.DoesNotContain(".AllowCredentials(", kaynak);
        Assert.Contains("CorsOriginKurallari.OriginIzinliMi", kaynak);
        Assert.Contains("X-AltAlanAdi", kaynak);
    }

    [Fact]
    public void Durum_endpoint_hassas_alan_donmez_kurali()
    {
        var yol = Path.Combine(ApiKok, "Controllers", "DurumController.cs");
        var kaynak = File.ReadAllText(yol);
        Assert.DoesNotContain("ConnectionString", kaynak);
        Assert.DoesNotContain("Password", kaynak);
        Assert.DoesNotContain("Jwt:", kaynak);
        Assert.Contains("Durum", kaynak);
        Assert.Contains("OK", kaynak);
    }

    [Fact]
    public void Development_appsettings_localhost_vite_originleri()
    {
        var yol = Path.Combine(ApiKok, "appsettings.Development.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(yol));
        var originler = doc.RootElement.GetProperty("Cors").GetProperty("IzinliOriginler")
            .EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.Contains("http://localhost:5173", originler);
        Assert.Contains("http://localhost:5174", originler);
        Assert.Contains("http://localhost:5175", originler);
        Assert.False(doc.RootElement.GetProperty("Cors").GetProperty("HttpsZorunluMu").GetBoolean());
    }

    [Fact]
    public void Client_Admin_env_production_localhost_yok_placeholder_var()
    {
        var kok = Path.GetFullPath(Path.Combine(ApiKok, ".."));
        foreach (var rel in new[]
                 {
                     Path.Combine("Aurix.Client", ".env.production"),
                     Path.Combine("Aurix.Admin", ".env.production")
                 })
        {
            var yol = Path.Combine(kok, rel);
            Assert.True(File.Exists(yol), yol);
            var metin = File.ReadAllText(yol);
            Assert.DoesNotContain("localhost", metin, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("127.0.0.1", metin);
            Assert.Contains("VITE_API_URL=", metin);
            Assert.Contains("API_DOMAIN", metin);
        }
    }

    [Fact]
    public void Client_Admin_env_development_api_url_env_uzerinden()
    {
        var kok = Path.GetFullPath(Path.Combine(ApiKok, ".."));
        var client = File.ReadAllText(Path.Combine(kok, "Aurix.Client", ".env.development"));
        Assert.Contains("VITE_API_URL=http://localhost:5159", client);
        var admin = File.ReadAllText(Path.Combine(kok, "Aurix.Admin", ".env.development"));
        Assert.Contains("VITE_API_URL=http://localhost:5159", admin);
    }

    [Fact]
    public void Vite_production_build_localhost_engeli_var()
    {
        var kok = Path.GetFullPath(Path.Combine(ApiKok, ".."));
        foreach (var rel in new[]
                 {
                     Path.Combine("Aurix.Client", "vite.config.ts"),
                     Path.Combine("Aurix.Admin", "vite.config.ts")
                 })
        {
            var kaynak = File.ReadAllText(Path.Combine(kok, rel));
            Assert.Contains("localhost", kaynak);
            Assert.Contains("production", kaynak);
            Assert.Contains("VITE_API_URL", kaynak);
            Assert.Contains("https://", kaynak);
        }
    }

    [Fact]
    public void ApiAyarlari_production_dev_fallback_import_meta_dev_korumali()
    {
        var kok = Path.GetFullPath(Path.Combine(ApiKok, ".."));
        foreach (var rel in new[]
                 {
                     Path.Combine("Aurix.Client", "src", "services", "apiAyarlari.ts"),
                     Path.Combine("Aurix.Admin", "src", "services", "apiAyarlari.ts")
                 })
        {
            var kaynak = File.ReadAllText(Path.Combine(kok, rel));
            Assert.Contains("import.meta.env.DEV", kaynak);
            Assert.Contains("VITE_API_URL", kaynak);
            // Production dalında boş dönüş; localhost yalnızca DEV içinde
            var prodSonrasi = kaynak.IndexOf("import.meta.env.DEV", StringComparison.Ordinal);
            Assert.True(prodSonrasi > 0);
            Assert.Contains("return ''", kaynak);
        }
    }
}
