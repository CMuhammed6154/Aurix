using System.Security.Claims;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public interface IFirmaAyarYonetimServisi
{
    Task<(FirmaAyarDto? Ayar, string? Hata)> GetirAsync(ClaimsPrincipal kullanici);
    Task<(FirmaAyarDto? Ayar, string? Hata)> GuncelleAsync(ClaimsPrincipal kullanici, FirmaAyarGuncelleDto dto);
}

public class FirmaAyarYonetimServisi : IFirmaAyarYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly AurixMerkezDbContext _db;

    public FirmaAyarYonetimServisi(IFirmaOturumBaglantiServisi oturumBaglanti, AurixMerkezDbContext db)
    {
        _oturumBaglanti = oturumBaglanti;
        _db = db;
    }

    public async Task<(FirmaAyarDto? Ayar, string? Hata)> GetirAsync(ClaimsPrincipal kullanici)
    {
        try
        {
            var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);

            var mevcut = await KayitOkuAsync(baglanti);
            if (mevcut is not null)
            {
                return (mevcut, null);
            }

            var firmaAdi = await MerkezFirmaAdiAlAsync(firmaId) ?? "Firma";

            var olusan = await VarsayilanOlusturAsync(baglanti, firmaAdi);
            return (olusan, null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return (null, "Firma ayar tablosu bulunamadı. SQL scriptlerini çalıştırın.");
        }
    }

    public async Task<(FirmaAyarDto? Ayar, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        FirmaAyarGuncelleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirmaAdi))
        {
            return (null, "Firma adı zorunludur.");
        }

        try
        {
            var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);

            if (dto.VarsayilanSubeId.HasValue)
            {
                var aktifMi = false;
                try
                {
                    await using var kontrol = new NpgsqlCommand(
                        """
                        SELECT COUNT(*) FROM "Subeler"
                        WHERE "Id" = @id AND "AktifMi" = TRUE
                        """, baglanti);
                    kontrol.Parameters.AddWithValue("id", dto.VarsayilanSubeId.Value);
                    aktifMi = Convert.ToInt32(await kontrol.ExecuteScalarAsync()) > 0;
                }
                catch (PostgresException)
                {
                    aktifMi = await _db.FirmaSube.AsNoTracking().AnyAsync(s =>
                        s.Id == dto.VarsayilanSubeId.Value &&
                        s.FirmaId == firmaId &&
                        s.AktifMi);
                }

                if (!aktifMi)
                {
                    return (null, "Varsayılan şube aktif olmak zorundadır.");
                }
            }

            var mevcut = await KayitOkuAsync(baglanti);
            if (mevcut is null)
            {
                await VarsayilanOlusturAsync(baglanti, dto.FirmaAdi.Trim());
                mevcut = await KayitOkuAsync(baglanti);
            }

            if (mevcut is null)
            {
                return (null, "Firma ayarları oluşturulamadı.");
            }

            await using var komut = new NpgsqlCommand(
                """
                UPDATE "FirmaAyar"
                SET
                    "FirmaAdi" = @firmaAdi,
                    "KisaAd" = @kisaAd,
                    "LogoUrl" = @logoUrl,
                    "VergiDairesi" = @vergiDairesi,
                    "VergiNo" = @vergiNo,
                    "Telefon" = @telefon,
                    "Email" = @email,
                    "WebSitesi" = @webSitesi,
                    "Adres" = @adres,
                    "Il" = @il,
                    "Ilce" = @ilce,
                    "PostaKodu" = @postaKodu,
                    "VarsayilanSubeId" = @varsayilanSubeId,
                    "ParaBirimi" = @paraBirimi,
                    "TarihFormati" = @tarihFormati,
                    "GuncellemeTarihi" = @guncellemeTarihi
                WHERE "Id" = @id
                """, baglanti);

            komut.Parameters.AddWithValue("id", mevcut.Id);
            komut.Parameters.AddWithValue("firmaAdi", dto.FirmaAdi.Trim());
            komut.Parameters.AddWithValue("kisaAd", Temizle(dto.KisaAd));
            komut.Parameters.AddWithValue("logoUrl", Temizle(dto.LogoUrl));
            komut.Parameters.AddWithValue("vergiDairesi", Temizle(dto.VergiDairesi));
            komut.Parameters.AddWithValue("vergiNo", Temizle(dto.VergiNo));
            komut.Parameters.AddWithValue("telefon", Temizle(dto.Telefon));
            komut.Parameters.AddWithValue("email", Temizle(dto.Email));
            komut.Parameters.AddWithValue("webSitesi", Temizle(dto.WebSitesi));
            komut.Parameters.AddWithValue("adres", Temizle(dto.Adres));
            komut.Parameters.AddWithValue("il", Temizle(dto.Il));
            komut.Parameters.AddWithValue("ilce", Temizle(dto.Ilce));
            komut.Parameters.AddWithValue("postaKodu", Temizle(dto.PostaKodu));
            komut.Parameters.AddWithValue(
                "varsayilanSubeId",
                dto.VarsayilanSubeId.HasValue ? dto.VarsayilanSubeId.Value : DBNull.Value);
            komut.Parameters.AddWithValue(
                "paraBirimi",
                string.IsNullOrWhiteSpace(dto.ParaBirimi) ? "TRY" : dto.ParaBirimi.Trim().ToUpperInvariant());
            komut.Parameters.AddWithValue(
                "tarihFormati",
                string.IsNullOrWhiteSpace(dto.TarihFormati) ? "dd.MM.yyyy" : dto.TarihFormati.Trim());
            komut.Parameters.AddWithValue("guncellemeTarihi", DateTime.UtcNow);

            await komut.ExecuteNonQueryAsync();
            return (await KayitOkuAsync(baglanti), null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return (null, "Firma ayar tablosu bulunamadı. SQL scriptlerini çalıştırın.");
        }
    }

    private async Task<string?> MerkezFirmaAdiAlAsync(int firmaId)
    {
        return await _db.Firma.AsNoTracking()
            .Where(f => f.Id == firmaId)
            .Select(f => f.FirmaAdi)
            .FirstOrDefaultAsync();
    }

    private static async Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS "FirmaAyar"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaAdi" VARCHAR(200) NOT NULL,
                "KisaAd" VARCHAR(100) NOT NULL DEFAULT '',
                "LogoUrl" TEXT NOT NULL DEFAULT '',
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNo" VARCHAR(50) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "WebSitesi" VARCHAR(250) NOT NULL DEFAULT '',
                "Adres" TEXT NOT NULL DEFAULT '',
                "Il" VARCHAR(100) NOT NULL DEFAULT '',
                "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
                "PostaKodu" VARCHAR(20) NOT NULL DEFAULT '',
                "VarsayilanSubeId" INTEGER NULL,
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "TarihFormati" VARCHAR(30) NOT NULL DEFAULT 'dd.MM.yyyy',
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL
            );
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task<FirmaAyarDto> VarsayilanOlusturAsync(NpgsqlConnection baglanti, string firmaAdi)
    {
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "FirmaAyar"
                ("FirmaAdi", "KisaAd", "LogoUrl", "VergiDairesi", "VergiNo", "Telefon", "Email",
                 "WebSitesi", "Adres", "Il", "Ilce", "PostaKodu", "VarsayilanSubeId",
                 "ParaBirimi", "TarihFormati", "OlusturmaTarihi")
            VALUES
                (@firmaAdi, '', '', '', '', '', '', '', '', '', '', '', NULL, 'TRY', 'dd.MM.yyyy', @olusturma)
            RETURNING
                "Id", "FirmaAdi", "KisaAd", "LogoUrl", "VergiDairesi", "VergiNo", "Telefon", "Email",
                "WebSitesi", "Adres", "Il", "Ilce", "PostaKodu", "VarsayilanSubeId",
                "ParaBirimi", "TarihFormati", "OlusturmaTarihi", "GuncellemeTarihi"
            """, baglanti);
        komut.Parameters.AddWithValue("firmaAdi", firmaAdi.Trim());
        komut.Parameters.AddWithValue("olusturma", DateTime.UtcNow);

        await using var okuyucu = await komut.ExecuteReaderAsync();
        await okuyucu.ReadAsync();
        return OkuyucudanDto(okuyucu);
    }

    private static async Task<FirmaAyarDto?> KayitOkuAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT
                "Id", "FirmaAdi", "KisaAd", "LogoUrl", "VergiDairesi", "VergiNo", "Telefon", "Email",
                "WebSitesi", "Adres", "Il", "Ilce", "PostaKodu", "VarsayilanSubeId",
                "ParaBirimi", "TarihFormati", "OlusturmaTarihi", "GuncellemeTarihi"
            FROM "FirmaAyar"
            ORDER BY "Id"
            LIMIT 1
            """, baglanti);

        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return null;
        }

        return OkuyucudanDto(okuyucu);
    }

    private static FirmaAyarDto OkuyucudanDto(NpgsqlDataReader okuyucu)
    {
        return new FirmaAyarDto
        {
            Id = okuyucu.GetInt32(0),
            FirmaAdi = okuyucu.GetString(1),
            KisaAd = okuyucu.GetString(2),
            LogoUrl = okuyucu.GetString(3),
            VergiDairesi = okuyucu.GetString(4),
            VergiNo = okuyucu.GetString(5),
            Telefon = okuyucu.GetString(6),
            Email = okuyucu.GetString(7),
            WebSitesi = okuyucu.GetString(8),
            Adres = okuyucu.GetString(9),
            Il = okuyucu.GetString(10),
            Ilce = okuyucu.GetString(11),
            PostaKodu = okuyucu.GetString(12),
            VarsayilanSubeId = okuyucu.IsDBNull(13) ? null : okuyucu.GetInt32(13),
            ParaBirimi = okuyucu.GetString(14),
            TarihFormati = okuyucu.GetString(15),
            OlusturmaTarihi = okuyucu.GetDateTime(16),
            GuncellemeTarihi = okuyucu.IsDBNull(17) ? null : okuyucu.GetDateTime(17)
        };
    }

    private static string Temizle(string? deger) => deger?.Trim() ?? string.Empty;
}
