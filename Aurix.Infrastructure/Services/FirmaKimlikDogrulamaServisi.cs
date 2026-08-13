using System.Security.Cryptography;
using Aurix.Application.Authorization;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Application.Options;
using Aurix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public interface IFirmaKimlikDogrulamaServisi
{
    Task<FirmaGirisSonucDto> GirisYapAsync(FirmaGirisIstekDto istek);
    Task<FirmaGirisSonucDto> TokenYenileAsync(AuthRefreshIstekDto istek);
    Task<(bool Basarili, string? Hata)> CikisYapAsync(AuthLogoutIstekDto istek);
}

public class FirmaKimlikDogrulamaServisi : IFirmaKimlikDogrulamaServisi
{
    private readonly IFirmaBulmaServisi _firmaBulmaServisi;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly IFirmaTokenServisi _tokenServisi;
    private readonly IFirmaRefreshTokenServisi _refreshTokenServisi;
    private readonly IFirmaJwtGuvenlikServisi _jwtGuvenlik;
    private readonly AurixMerkezDbContext _db;
    private readonly GirisGuvenlikAyarlari _guvenlik;

    public FirmaKimlikDogrulamaServisi(
        IFirmaBulmaServisi firmaBulmaServisi,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IFirmaTokenServisi tokenServisi,
        IFirmaRefreshTokenServisi refreshTokenServisi,
        IFirmaJwtGuvenlikServisi jwtGuvenlik,
        AurixMerkezDbContext db,
        IOptions<GirisGuvenlikAyarlari> guvenlik)
    {
        _firmaBulmaServisi = firmaBulmaServisi;
        _baglantiServisi = baglantiServisi;
        _tokenServisi = tokenServisi;
        _refreshTokenServisi = refreshTokenServisi;
        _jwtGuvenlik = jwtGuvenlik;
        _db = db;
        _guvenlik = guvenlik.Value;
    }

    public async Task<FirmaGirisSonucDto> GirisYapAsync(FirmaGirisIstekDto istek)
    {
        var altAlanAdi = istek.AltAlanAdi.Trim().ToLowerInvariant();
        var email = istek.Email.Trim();
        var utcSimdi = DateTime.UtcNow;

        var firma = await _firmaBulmaServisi.AltAlanAdinaGoreBulAsync(altAlanAdi);
        if (firma is null)
        {
            return Hata(FirmaGirisHataKodlari.KimlikHatali, "E-posta veya şifre hatalı.");
        }

        var firmaKontrol = await FirmaDurumKontrolEtAsync(firma);
        if (firmaKontrol is not null)
        {
            return firmaKontrol;
        }

        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return Hata(FirmaGirisHataKodlari.KimlikHatali, "E-posta veya şifre hatalı.");
        }

        try
        {
            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            await KullaniciGirisGuvenlikSema.GarantiEtAsync(baglanti);

            int kullaniciId;
            string adSoyad;
            string sifreHash;
            int basarisizSayisi;
            DateTime? kilitBitis;

            await using (var kullaniciKomut = new NpgsqlCommand(
                """
                SELECT "Id", "AdSoyad", "SifreHash",
                       "BasarisizGirisSayisi", "KilitBitisTarihi"
                FROM "Kullanici"
                WHERE LOWER("Email") = LOWER(@email) AND "AktifMi" = TRUE
                LIMIT 1
                """, baglanti))
            {
                kullaniciKomut.Parameters.AddWithValue("email", email);
                await using var okuyucu = await kullaniciKomut.ExecuteReaderAsync();
                if (!await okuyucu.ReadAsync())
                {
                    return Hata(FirmaGirisHataKodlari.KimlikHatali, "E-posta veya şifre hatalı.");
                }

                kullaniciId = okuyucu.GetInt32(0);
                adSoyad = okuyucu.GetString(1);
                sifreHash = okuyucu.GetString(2);
                basarisizSayisi = okuyucu.GetInt32(3);
                kilitBitis = okuyucu.IsDBNull(4)
                    ? null
                    : DateTime.SpecifyKind(okuyucu.GetDateTime(4), DateTimeKind.Utc);
            }

            if (GirisKilitYardimcisi.KilitliMi(kilitBitis, utcSimdi))
            {
                return Hata(
                    FirmaGirisHataKodlari.HesapKilitli,
                    GirisKilitYardimcisi.KilitMesaji(kilitBitis!.Value, utcSimdi));
            }

            if (!SifreYardimcisi.Dogrula(istek.Sifre, sifreHash, out var yenidenHashGerekli))
            {
                var (yeniSayac, yeniKilit) = GirisKilitYardimcisi.BasarisizKaydet(
                    basarisizSayisi,
                    kilitBitis,
                    _guvenlik.MaxBasarisizGiris,
                    _guvenlik.KilitDakika,
                    utcSimdi);

                await using var guncelle = new NpgsqlCommand(
                    """
                    UPDATE "Kullanici"
                    SET "BasarisizGirisSayisi" = @sayac,
                        "SonBasarisizGirisTarihi" = @tarih,
                        "KilitBitisTarihi" = @kilit
                    WHERE "Id" = @id
                    """, baglanti);
                guncelle.Parameters.AddWithValue("sayac", yeniSayac);
                guncelle.Parameters.AddWithValue("tarih", utcSimdi);
                guncelle.Parameters.AddWithValue("kilit", (object?)yeniKilit ?? DBNull.Value);
                guncelle.Parameters.AddWithValue("id", kullaniciId);
                await guncelle.ExecuteNonQueryAsync();

                if (yeniKilit.HasValue)
                {
                    return Hata(
                        FirmaGirisHataKodlari.HesapKilitli,
                        GirisKilitYardimcisi.KilitMesaji(yeniKilit.Value, utcSimdi));
                }

                return Hata(FirmaGirisHataKodlari.KimlikHatali, "E-posta veya şifre hatalı.");
            }

            if (yenidenHashGerekli)
            {
                await using var hashGuncelle = new NpgsqlCommand(
                    """UPDATE "Kullanici" SET "SifreHash" = @hash WHERE "Id" = @id""", baglanti);
                hashGuncelle.Parameters.AddWithValue("id", kullaniciId);
                hashGuncelle.Parameters.AddWithValue("hash", SifreYardimcisi.Hashle(istek.Sifre));
                await hashGuncelle.ExecuteNonQueryAsync();
            }

            await using (var sifirla = new NpgsqlCommand(
                """
                UPDATE "Kullanici"
                SET "BasarisizGirisSayisi" = 0,
                    "SonBasarisizGirisTarihi" = NULL,
                    "KilitBitisTarihi" = NULL
                WHERE "Id" = @id
                """, baglanti))
            {
                sifirla.Parameters.AddWithValue("id", kullaniciId);
                await sifirla.ExecuteNonQueryAsync();
            }

            return await OturumYanitiOlusturAsync(baglanti, firma, kullaniciId, adSoyad, email);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return Hata(
                FirmaGirisHataKodlari.FirmaBulunamadi,
                "Firma veritabanı şeması eksik veya bozuk. Yönetim panelinden firmayı kontrol edin.");
        }
        catch (CryptographicException)
        {
            return Hata(
                FirmaGirisHataKodlari.FirmaBulunamadi,
                "Firma veritabanı bağlantısı çözülemedi. API şifreleme anahtarını kontrol edin.");
        }
        catch (InvalidOperationException ex) when (
            ex.Message.Contains("bağlantı", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("AURIX_DB_ENCRYPTION_KEY", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("Sifreleme:BaglantiAnahtari", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("şifreleme anahtarı", StringComparison.OrdinalIgnoreCase))
        {
            return Hata(
                FirmaGirisHataKodlari.KimlikHatali,
                "E-posta veya şifre hatalı.");
        }
    }

    public async Task<FirmaGirisSonucDto> TokenYenileAsync(AuthRefreshIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken) || string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return Hata(FirmaGirisHataKodlari.KimlikHatali, "Refresh token ve alt alan adı zorunludur.");
        }

        var altAlanAdi = istek.AltAlanAdi.Trim().ToLowerInvariant();
        var firma = await _firmaBulmaServisi.AltAlanAdinaGoreBulAsync(altAlanAdi);
        if (firma is null || string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return Hata(FirmaGirisHataKodlari.KimlikHatali, "Oturum yenilenemedi.");
        }

        var firmaKontrol = await FirmaDurumKontrolEtAsync(firma);
        if (firmaKontrol is not null)
        {
            return firmaKontrol;
        }

        await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
        var dogrulama = await _refreshTokenServisi.DogrulaAsync(baglanti, istek.RefreshToken);

        if (dogrulama.Durum == RefreshTokenDurum.Kullanilmis)
        {
            // Çalınmış / tekrar kullanılan token — kullanıcının tüm refresh oturumlarını iptal et
            if (dogrulama.KullaniciId > 0)
            {
                await _refreshTokenServisi.KullaniciTokenleriniIptalEtAsync(baglanti, dogrulama.KullaniciId);
            }

            return Hata(
                FirmaGirisHataKodlari.KimlikHatali,
                "Refresh token geçersiz. Güvenlik nedeniyle oturumlar sonlandırıldı; yeniden giriş yapın.");
        }

        if (dogrulama.Durum is not RefreshTokenDurum.Gecerli)
        {
            return Hata(FirmaGirisHataKodlari.KimlikHatali, "Refresh token geçersiz veya süresi dolmuş.");
        }

        var kullaniciId = dogrulama.KullaniciId;
        string adSoyad;
        string email;

        await using (var kullaniciKomut = new NpgsqlCommand(
            """
            SELECT "AdSoyad", "Email"
            FROM "Kullanici"
            WHERE "Id" = @id AND "AktifMi" = TRUE
            LIMIT 1
            """, baglanti))
        {
            kullaniciKomut.Parameters.AddWithValue("id", kullaniciId);
            await using var okuyucu = await kullaniciKomut.ExecuteReaderAsync();
            if (!await okuyucu.ReadAsync())
            {
                return Hata(FirmaGirisHataKodlari.KimlikHatali, "Kullanıcı bulunamadı veya pasif.");
            }

            adSoyad = okuyucu.GetString(0);
            email = okuyucu.GetString(1);
        }

        // Rotation: eski token kullanıldı olarak işaretlenir; yeni hash üretilir
        await _refreshTokenServisi.KullanildiIsaretleAsync(baglanti, dogrulama.Id);
        return await OturumYanitiOlusturAsync(baglanti, firma, kullaniciId, adSoyad, email);
    }

    public async Task<(bool Basarili, string? Hata)> CikisYapAsync(AuthLogoutIstekDto istek)
    {
        if (string.IsNullOrWhiteSpace(istek.RefreshToken) || string.IsNullOrWhiteSpace(istek.AltAlanAdi))
        {
            return (false, "Refresh token ve alt alan adı zorunludur.");
        }

        var altAlanAdi = istek.AltAlanAdi.Trim().ToLowerInvariant();
        var firma = await _firmaBulmaServisi.AltAlanAdinaGoreBulAsync(altAlanAdi);
        if (firma is null || string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return (true, null);
        }

        await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);

        // Refresh'ten kullanıcıyı çöz; access JWT'yi YetkiSurumu ile düşür (tüm cihazlar).
        var dogrulama = await _refreshTokenServisi.DogrulaAsync(baglanti, istek.RefreshToken);
        if (dogrulama.KullaniciId > 0)
        {
            await LogoutYetkiSurumuArtirAsync(baglanti, dogrulama.KullaniciId);
            await _refreshTokenServisi.KullaniciTokenleriniIptalEtAsync(baglanti, dogrulama.KullaniciId);
            _jwtGuvenlik.GuvenlikOnbellegiTemizle(firma.Id, dogrulama.KullaniciId);
        }
        else
        {
            await _refreshTokenServisi.IptalEtAsync(baglanti, istek.RefreshToken);
        }

        return (true, null);
    }

    private static async Task LogoutYetkiSurumuArtirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        try
        {
            await using var komut = new NpgsqlCommand(
                """
                UPDATE "Kullanici"
                SET "YetkiSurumu" = COALESCE("YetkiSurumu", 1) + 1
                WHERE "Id" = @id
                """, baglanti);
            komut.Parameters.AddWithValue("id", kullaniciId);
            await komut.ExecuteNonQueryAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            // Kolon yoksa yalnızca refresh iptali kalır (082 henüz uygulanmamış tenant).
        }
    }

    private async Task<FirmaGirisSonucDto?> FirmaDurumKontrolEtAsync(Firma firma)
    {
        if (!firma.AktifMi)
        {
            return Hata(FirmaGirisHataKodlari.FirmaPasif, "Firma hesabı aktif değil.");
        }

        if (!await _firmaBulmaServisi.LisansGecerliMiAsync(firma.Id))
        {
            return Hata(FirmaGirisHataKodlari.LisansGecersiz, "Lisans aktif değil.");
        }

        return null;
    }

    private async Task<FirmaGirisSonucDto> OturumYanitiOlusturAsync(
        NpgsqlConnection baglanti,
        Firma firma,
        int kullaniciId,
        string adSoyad,
        string email)
    {
        var roller = await RolleriGetirAsync(baglanti, kullaniciId);
        var yetkiler = await YetkileriGetirAsync(baglanti, kullaniciId);
        var subeler = await SubeleriGetirAsync(baglanti, firma.Id, kullaniciId);
        var yetkiSurumu = await YetkiSurumuGetirAsync(baglanti, kullaniciId);

        var (accessToken, sonKullanma) = _tokenServisi.TokenUret(
            kullaniciId,
            firma.Id,
            firma.FirmaAdi,
            adSoyad,
            email,
            roller,
            yetkiler,
            subeler,
            yetkiSurumu);

        var refreshToken = await _refreshTokenServisi.OlusturAsync(baglanti, kullaniciId);

        return new FirmaGirisSonucDto
        {
            Basarili = true,
            Yanit = new FirmaGirisYanitDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Token = accessToken,
                SonKullanma = sonKullanma,
                KullaniciId = kullaniciId,
                FirmaId = firma.Id,
                FirmaAdi = firma.FirmaAdi,
                KullaniciAdi = adSoyad,
                AdSoyad = adSoyad,
                Email = email,
                Roller = roller,
                Yetkiler = yetkiler,
                Subeler = subeler
            }
        };
    }

    private static async Task<List<string>> RolleriGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var roller = new List<string>();
        try
        {
            await using var rolKomut = new NpgsqlCommand(
                """
                SELECT r."RolAdi"
                FROM "KullaniciRol" kr
                INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                WHERE kr."KullaniciId" = @kullaniciId
                  AND r."AktifMi" = TRUE
                ORDER BY r."RolAdi"
                """, baglanti);
            rolKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await rolKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                roller.Add(okuyucu.GetString(0));
            }
        }
        catch (PostgresException)
        {
            await using var rolKomut = new NpgsqlCommand(
                """
                SELECT r."RolAdi"
                FROM "KullaniciRol" kr
                INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                WHERE kr."KullaniciId" = @kullaniciId
                ORDER BY r."RolAdi"
                """, baglanti);
            rolKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await rolKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                roller.Add(okuyucu.GetString(0));
            }
        }

        return roller;
    }

    private static async Task<List<string>> YetkileriGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var yetkiler = new List<string>();
        try
        {
            await using var yetkiKomut = new NpgsqlCommand(
                """
                SELECT s."SayfaKodu", BOOL_OR(rsy."GorebilirMi") AS "GorebilirMi",
                       BOOL_OR(rsy."DegistirebilirMi") AS "DegistirebilirMi"
                FROM "KullaniciRol" kr
                INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                INNER JOIN "RolSayfaYetki" rsy ON rsy."RolId" = r."Id"
                INNER JOIN "Sayfa" s ON s."Id" = rsy."SayfaId"
                WHERE kr."KullaniciId" = @kullaniciId
                  AND r."AktifMi" = TRUE
                  AND s."AktifMi" = TRUE
                GROUP BY s."SayfaKodu"
                ORDER BY s."SayfaKodu"
                """, baglanti);
            yetkiKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await yetkiKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                var sayfaKodu = okuyucu.GetString(0);
                yetkiler.AddRange(YetkiKodlari.SayfadanUret(
                    sayfaKodu,
                    okuyucu.GetBoolean(1),
                    okuyucu.GetBoolean(2)));
            }
        }
        catch (PostgresException)
        {
            try
            {
                await using var eskiKomut = new NpgsqlCommand(
                    """
                    SELECT DISTINCT y."YetkiKodu"
                    FROM "KullaniciRol" kr
                    INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                    INNER JOIN "RolYetki" ry ON ry."RolId" = r."Id"
                    INNER JOIN "Yetki" y ON y."Id" = ry."YetkiId"
                    WHERE kr."KullaniciId" = @kullaniciId
                    ORDER BY y."YetkiKodu"
                    """, baglanti);
                eskiKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
                await using var okuyucu = await eskiKomut.ExecuteReaderAsync();
                while (await okuyucu.ReadAsync())
                {
                    yetkiler.Add(okuyucu.GetString(0));
                }
            }
            catch (PostgresException)
            {
                // Yetki tablosu yoksa boş bırak.
            }
        }

        return yetkiler;
    }

    private async Task<List<FirmaSubeOzetDto>> SubeleriGetirAsync(
        NpgsqlConnection baglanti,
        int firmaId,
        int kullaniciId)
    {
        // Öncelik: firma DB Subeler + KullaniciSube (tenant izolasyonu)
        try
        {
            var liste = new List<FirmaSubeOzetDto>();
            await using var komut = new NpgsqlCommand(
                """
                SELECT s."Id", s."Guid", s."SubeAdi"
                FROM "KullaniciSube" ks
                INNER JOIN "Subeler" s ON s."Id" = ks."SubeId"
                WHERE ks."KullaniciId" = @kullaniciId
                  AND s."AktifMi" = TRUE
                ORDER BY s."SubeAdi"
                """, baglanti);
            komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await komut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                liste.Add(new FirmaSubeOzetDto
                {
                    SubeId = okuyucu.GetInt32(0),
                    SubeGuid = okuyucu.GetGuid(1),
                    SubeAdi = okuyucu.GetString(2)
                });
            }

            if (liste.Count > 0)
            {
                return liste;
            }
        }
        catch (PostgresException)
        {
            // Subeler/KullaniciSube yoksa merkez fallback
        }

        var subeIdleri = new List<int>();
        try
        {
            await using var subeKomut = new NpgsqlCommand(
                """
                SELECT "SubeId"
                FROM "KullaniciSube"
                WHERE "KullaniciId" = @kullaniciId
                """, baglanti);
            subeKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await subeKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                subeIdleri.Add(okuyucu.GetInt32(0));
            }
        }
        catch (PostgresException)
        {
            // Eski firma DB'lerinde KullaniciSube olmayabilir.
        }

        if (subeIdleri.Count == 0)
        {
            return new List<FirmaSubeOzetDto>();
        }

        return await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && s.AktifMi && subeIdleri.Contains(s.Id))
            .Select(s => new FirmaSubeOzetDto
            {
                SubeId = s.Id,
                SubeGuid = s.Guid,
                SubeAdi = s.SubeAdi
            })
            .ToListAsync();
    }

    private static async Task<int> YetkiSurumuGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        try
        {
            await using var komut = new NpgsqlCommand(
                """
                SELECT COALESCE("YetkiSurumu", 1)
                FROM "Kullanici"
                WHERE "Id" = @id
                LIMIT 1
                """, baglanti);
            komut.Parameters.AddWithValue("id", kullaniciId);
            var deger = await komut.ExecuteScalarAsync();
            return deger is int i ? Math.Max(1, i) : 1;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            return 1;
        }
    }

    private static FirmaGirisSonucDto Hata(int kod, string mesaj)
    {
        return new FirmaGirisSonucDto
        {
            Basarili = false,
            HataKodu = kod,
            HataMesaji = mesaj
        };
    }
}
