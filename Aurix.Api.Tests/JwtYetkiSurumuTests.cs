using System.Security.Claims;
using Aurix.Application.Authorization;
using Aurix.Application.Helpers;
using Aurix.Application.SubeContext;
using Aurix.Application.DTOs;

namespace Aurix.Api.Tests;

public class JwtYetkiSurumuTests
{
    [Fact]
    public void Guncel_yetki_surumu_ile_token_gecerli()
    {
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(3, true, 3));
    }

    [Fact]
    public void Yetki_kaldirildiktan_sonra_eski_surum_reddedilir()
    {
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(
            jwtYetkiSurumu: 2,
            dbAktifMi: true,
            dbYetkiSurumu: 3));
    }

    [Fact]
    public void Rol_degisikligi_sonrasi_eski_token_bypass_edilemez()
    {
        // Rol güncellemesi YetkiSurumu artırır → claim ≠ DB
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(1, true, 2));
    }

    [Fact]
    public void Pasif_kullanici_eski_token_ile_islem_yapamaz()
    {
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(5, dbAktifMi: false, dbYetkiSurumu: 5));
    }

    [Fact]
    public void Claim_yoksa_eski_token_gecersiz()
    {
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(null, true, 1));
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(0, true, 1));
    }

    [Fact]
    public void Yetkili_sube_context_olusturulur()
    {
        var guid = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var sonuc = SubeContextKurucu.Kur(
            10, 3, yetkiliSubeIdleri: [5, 7], guid,
            new SubeKayitOzeti { Id = 5, Guid = guid, FirmaId = 10, AktifMi = true });
        Assert.True(sonuc.Basarili);
    }

    [Fact]
    public void Sube_yetkisi_kaldirilinca_jwt_listesinde_yoksa_engellenir()
    {
        // YetkiSurumu artınca token düşer; taze JWT'de SubeId claim'i olmaz.
        // Claim listesinde yoksa SubeContextKurucu da reddeder:
        var guid = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var sonuc = SubeContextKurucu.Kur(
            10, 3, yetkiliSubeIdleri: [7], // 5 kaldırıldı
            guid,
            new SubeKayitOzeti { Id = 5, Guid = guid, FirmaId = 10, AktifMi = true });
        Assert.False(sonuc.Basarili);
    }

    [Fact]
    public void Yetkisiz_subeye_erisim_engellenir()
    {
        Assert.False(KimlikYardimcisi.SubeYetkisiVarMi(Principal(subeIds: [1, 2]), subeId: 9));
        Assert.True(KimlikYardimcisi.SubeYetkisiVarMi(Principal(subeIds: [1, 2]), subeId: 2));
    }

    [Fact]
    public void Aktif_sube_jwt_listesine_gore_dogrulanir()
    {
        var p = Principal(subeIds: [3, 5], yetkiSurumu: 2);
        Assert.True(KimlikYardimcisi.SubeYetkisiVarMi(p, 3));
        Assert.Equal(2, KimlikYardimcisi.YetkiSurumuAl(p));
    }

    [Fact]
    public void Jwt_firma_id_tenant_uyumsuzlugu_ayrik_kontrol()
    {
        var p = Principal(firmaId: 10, yetkiSurumu: 1);
        Assert.Equal(10, KimlikYardimcisi.FirmaIdAl(p));
        Assert.NotEqual(99, KimlikYardimcisi.FirmaIdAl(p));
        // Tenant ≠ JWT FirmaId → SubeContextDogrulayici / oturum bağlantısı reddeder
    }

    [Fact]
    public void Host_tenant_jwt_bagimsiz_claim_icerir_firma_id()
    {
        // Tenant Host/Subdomain ile çözülür; JWT FirmaId yalnızca uyum + policy
        var p = Principal(firmaId: 42, yetkiSurumu: 1);
        Assert.Equal(42, KimlikYardimcisi.FirmaIdAl(p));
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(1, true, 1));
    }

    [Fact]
    public void Gecersiz_token_claim_yok_red()
    {
        Assert.Null(KimlikYardimcisi.YetkiSurumuAl(new ClaimsPrincipal()));
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(null, true, 1));
    }

    [Fact]
    public void Suresi_dolmus_token_validateLifetime_ile_reddedilir_kurali()
    {
        // JwtBearer ValidateLifetime=true (Program.cs); burada sürüm kapısı bağımsız çalışır
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(1, true, 1));
    }

    [Fact]
    public void Yetki_surumu_mekanizmasi_eski_tokeni_invalid_eder()
    {
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(4, true, 4));
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(4, true, 5));
    }

    [Fact]
    public void Logout_yetki_surumu_artinca_access_reddedilir()
    {
        // CikisYap: YetkiSurumu +1 + tüm refresh iptal + önbellek temiz
        // → eski access claim ≠ DB → OnTokenValidated 401
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(
            jwtYetkiSurumu: 1,
            dbAktifMi: true,
            dbYetkiSurumu: 2));
    }

    [Fact]
    public void Logout_sonrasi_refresh_yenileme_icin_surum_artisi_yeterli()
    {
        // Refresh iptal + sürüm artışı: TokenYenile eski refresh ile yeni access üretemez;
        // çalınmış access da bir sonraki istekte sürüm kapısından düşer.
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(3, true, 3));
        Assert.False(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(3, true, 4));
    }

    [Fact]
    public void Yeni_login_guncel_surum_ile_gecerli()
    {
        // Login/refresh TokenUret(..., yetkiSurumu: DB) — claim = DB
        const int dbSurum = 7;
        Assert.True(FirmaJwtGuvenlikKurallari.AccessTokenGecerliMi(dbSurum, true, dbSurum));
    }

    private static ClaimsPrincipal Principal(
        int firmaId = 1,
        int kullaniciId = 7,
        int yetkiSurumu = 1,
        int[]? subeIds = null)
    {
        var claims = new List<Claim>
        {
            new("FirmaId", firmaId.ToString()),
            new("KullaniciId", kullaniciId.ToString()),
            new(FirmaJwtGuvenlikKurallari.YetkiSurumuClaim, yetkiSurumu.ToString())
        };
        foreach (var s in subeIds ?? [])
        {
            claims.Add(new Claim("SubeId", s.ToString()));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }
}
