namespace Aurix.Api.Tests;

/// <summary>
/// C-13: GET /api/yetki artık kullanıcının anlık, DB'den hesaplanan gerçek yetki kodlarını
/// döner (önceden kullanılmayan bir sayfa kataloğu dönüyordu). Giriş/refresh akışıyla AYNI
/// hesaplama kaynağını (FirmaYetkiHesaplayici) paylaşır — iki yerde ayrı ayrı yazılmış sorgu
/// yüzünden zamanla sapma oluşmaz. Bu testler gerçek DB gerektirmediğinden kaynak taraması
/// (source-scan) ile mimari değişmezleri doğrular; canlı hesaplama zaten var olan JWT/giriş
/// testleriyle (JwtYetkiSurumuTests) dolaylı olarak korunur.
/// </summary>
public class YetkiControllerTests
{
    private static string KaynakOku(params string[] parcalar)
    {
        var yol = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "..", Path.Combine(parcalar)));
        return File.ReadAllText(yol);
    }

    [Fact]
    public void YetkiController_firma_bearer_semasini_kullanir_admin_degil()
    {
        var kaynak = KaynakOku("Aurix.Api", "Controllers", "YetkiController.cs");
        Assert.Contains("AuthenticationSchemes = \"FirmaBearer\"", kaynak);
        Assert.Contains("Policy = \"FirmaKullanici\"", kaynak);
        Assert.DoesNotContain("SistemYoneticisi", kaynak);
    }

    [Fact]
    public void YetkiController_liste_metodu_string_liste_doner()
    {
        var kaynak = KaynakOku("Aurix.Api", "Controllers", "YetkiController.cs");
        Assert.Contains("ActionResult<List<string>>> Listele()", kaynak);
        Assert.Contains("_servis.ListeleAsync(User)", kaynak);
        Assert.DoesNotContain("FirmaYetkiDto", kaynak);
    }

    [Fact]
    public void FirmaYetkiYonetimServisi_paylasilan_hesaplayiciyi_kullanir()
    {
        var kaynak = KaynakOku("Aurix.Infrastructure", "Services", "FirmaYetkiYonetimServisi.cs");
        Assert.Contains("FirmaYetkiHesaplayici.YetkileriGetirAsync", kaynak);
        // Eski davranış (yalnızca sayfa kataloğu, kullanıcıyı hiç kullanmayan) geri gelmemeli.
        Assert.DoesNotContain("FROM \"Sayfa\"", kaynak);
    }

    [Fact]
    public void FirmaKimlikDogrulamaServisi_ayni_paylasilan_hesaplayiciyi_kullanir()
    {
        var kaynak = KaynakOku("Aurix.Infrastructure", "Services", "FirmaKimlikDogrulamaServisi.cs");
        Assert.Contains("FirmaYetkiHesaplayici.YetkileriGetirAsync", kaynak);
        // Giriş/refresh akışında artık kendi özel (kopya) sorgusu olmamalı — tek kaynak.
        Assert.DoesNotContain("private static async Task<List<string>> YetkileriGetirAsync", kaynak);
    }

    [Fact]
    public void FirmaYetkiHesaplayici_hem_yeni_hem_eski_semayi_destekler()
    {
        var kaynak = KaynakOku("Aurix.Infrastructure", "Helpers", "FirmaYetkiHesaplayici.cs");
        Assert.Contains("RolSayfaYetki", kaynak);
        Assert.Contains("RolYetki", kaynak);
        Assert.Contains("YetkiKodlari.SayfadanUret", kaynak);
    }
}
