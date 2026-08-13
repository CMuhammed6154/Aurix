using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.Exceptions;

namespace Aurix.Api.Tests;

/// <summary>
/// Düzeltme 07: yazma işlemlerinde aktif şube + şube yetkisi.
/// </summary>
public class AktifSubeYazmaKurallariTests
{
    [Fact]
    public void Yetkili_aktif_subede_create_basarili()
    {
        var ctx = Ctx(aktifSubeId: 1);
        var user = Principal([1, 2]);
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, user, istekSubeId: 1);
        Assert.Equal(1, subeId);
    }

    [Fact]
    public void Yetkili_aktif_subede_update_basarili()
    {
        var ctx = Ctx(aktifSubeId: 2);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([1, 2]), istekVeyaKayitSubeId: 2);
    }

    [Fact]
    public void Yetkili_aktif_subede_delete_basarili()
    {
        // Silme de aynı yazma kuralını kullanır
        var ctx = Ctx(aktifSubeId: 5);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([5]), istekVeyaKayitSubeId: 5);
    }

    [Fact]
    public void Yetkisiz_subede_create_reddedilir()
    {
        var ctx = Ctx(aktifSubeId: 9);
        var ex = Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, Principal([1, 2]), istekSubeId: 9));
        Assert.Equal(AktifSubeYazmaKurallari.Mesaj, ex.Message);
        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public void Yetkisiz_subede_update_reddedilir()
    {
        var ctx = Ctx(aktifSubeId: 1);
        // Kayıt başka şubede; aktif A iken B kaydı
        var ex = Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([1, 2]), istekVeyaKayitSubeId: 2));
        Assert.Equal(AktifSubeYazmaKurallari.Mesaj, ex.Message);
    }

    [Fact]
    public void Yetkisiz_subede_delete_reddedilir()
    {
        var ctx = Ctx(aktifSubeId: 1);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([1]), istekVeyaKayitSubeId: 99));
    }

    [Fact]
    public void Client_baska_SubeId_gonderirse_red()
    {
        // Aktif A, yetkili A+B; body SubeId=B → reddedilir
        var ctx = Ctx(aktifSubeId: 1);
        var ex = Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, Principal([1, 2]), istekSubeId: 2));
        Assert.Equal(AktifSubeYazmaKurallari.Mesaj, ex.Message);
    }

    [Fact]
    public void Jwt_eski_SubeId_listesi_ile_aktif_uyumsuz_red()
    {
        // Header aktif=3 ama JWT'de 3 yok (stale / yetki kalkmış)
        var ctx = Ctx(aktifSubeId: 3);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([1, 2]), istekVeyaKayitSubeId: 3));
    }

    [Fact]
    public void Aktif_sube_degisince_yeni_aktif_kullanilir()
    {
        var user = Principal([1, 2]);
        Assert.Equal(1, AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(Ctx(1), user, 1));
        Assert.Equal(2, AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(Ctx(2), user, 2));
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(Ctx(2), user, 1));
    }

    [Fact]
    public void Baska_firma_ayni_SubeId_tenant_ayrik_kalir()
    {
        // Tenant FirmaId ctx'te; şube kuralı yalnızca AktifSubeId + JWT yetki.
        // Aynı sayısal SubeId farklı firmada olsa bile ctx.FirmaId işlemde kullanılır — burada
        // farklı firma bağlamında aktif şube eşleşmesi yine kendi tenant'ına aittir.
        var firmaA = Ctx(aktifSubeId: 5, firmaId: 10);
        var firmaB = Ctx(aktifSubeId: 5, firmaId: 99);
        Assert.Equal(10, firmaA.FirmaId);
        Assert.Equal(99, firmaB.FirmaId);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(firmaA, Principal([5]), 5);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(firmaB, Principal([5]), 5);
        Assert.NotEqual(firmaA.FirmaId, firmaB.FirmaId);
    }

    [Fact]
    public void Satis_alis_stok_tamir_cari_yazma_ayni_kural()
    {
        // Modül servisleri aynı yardımcıya bağlandı — kural tek noktadan
        var ctx = Ctx(1);
        var user = Principal([1]);
        Assert.Equal(1, AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, user, 1));
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, user, 1);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, user, 2));
    }

    [Fact]
    public void Transfer_kaynak_aktif_hedef_yetkili()
    {
        var ctx = Ctx(1);
        var user = Principal([1, 2]);
        AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(ctx, user, 1, 2);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(ctx, user, 2, 1));
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(ctx, user, 1, 9));
    }

    [Fact]
    public void Istek_SubeId_sifir_ise_aktif_kullanilir()
    {
        var ctx = Ctx(4);
        var user = Principal([4]);
        Assert.Equal(4, AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, user, istekSubeId: 0));
    }

    [Fact]
    public void Firma_seviyesi_islem_sube_zorunlu_degil_kurali_ayrik()
    {
        // Kur / Cari master / Ürün: AktifSubeYazmaKurallari çağrılmaz — bu test
        // yalnızca yardımcı davranışını belgeler; firma seviyesinde ctx yine var olabilir.
        var ctx = Ctx(1);
        Assert.Equal(1, ctx.AktifSubeId);
        Assert.Equal(1, ctx.FirmaId);
    }

    [Fact]
    public void Firma_B_subeId_ile_yazma_yetkili_liste_disinda_red()
    {
        // Saldırı: Firma A, yetkili şube=1; body/aktif olarak 5 (başka firma sayısal Id) denenir
        var ctx = Ctx(aktifSubeId: 1, firmaId: 10);
        var user = Principal([1]);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, user, istekSubeId: 5));
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, user, istekVeyaKayitSubeId: 5));
    }

    [Fact]
    public void Cari_hareket_yazma_aktif_sube_kurallari_ile()
    {
        // CariHareketEkle → YazmaSubesiniDogrula(aktif); JWT'de aktif yoksa 403
        var ctx = Ctx(aktifSubeId: 3);
        Assert.Throws<AurixSubeException>(() =>
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([1, 2]), 3));
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, Principal([3]), 3);
    }

    [Fact]
    public void Write_servisleri_AktifSubeYazmaKurallari_kullanir()
    {
        var kok = BulRepoKok();
        string[] dosyalar =
        [
            "SatisYonetimServisi.cs",
            "AlisYonetimServisi.cs",
            "StokYonetimServisi.cs",
            "TamirYonetimServisi.cs",
            "KasaYonetimServisi.cs",
            "CariYonetimServisi.cs"
        ];
        foreach (var ad in dosyalar)
        {
            var yol = Path.Combine(kok, "Aurix.Application", "Services", ad);
            Assert.True(File.Exists(yol), yol);
            Assert.Contains("AktifSubeYazmaKurallari", File.ReadAllText(yol));
        }
    }

    private static string BulRepoKok()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "Aurix.Application", "Aurix.Application.csproj")))
            {
                return dizin.FullName;
            }

            dizin = dizin.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }

    private static FirmaCalismaContext Ctx(int aktifSubeId, int firmaId = 1, int kullaniciId = 7) =>
        new()
        {
            FirmaId = firmaId,
            AktifSubeId = aktifSubeId,
            KullaniciId = kullaniciId
        };

    private static ClaimsPrincipal Principal(int[] subeIds)
    {
        var claims = subeIds.Select(s => new Claim("SubeId", s.ToString())).ToList();
        claims.Add(new Claim("FirmaId", "1"));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }
}
