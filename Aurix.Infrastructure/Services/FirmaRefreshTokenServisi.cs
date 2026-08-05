using System.Security.Cryptography;
using Aurix.Application.Helpers;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public enum RefreshTokenDurum
{
    Bulunamadi = 0,
    Gecerli = 1,
    SuresiDolmus = 2,
    Kullanilmis = 3,
    IptalEdilmis = 4
}

public sealed record RefreshTokenDogrulamaSonucu(
    int Id,
    int KullaniciId,
    RefreshTokenDurum Durum);

public interface IFirmaRefreshTokenServisi
{
    Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti);
    /// <summary>Düz token üretir, DB'ye yalnızca hash yazar; düz token'ı döner.</summary>
    Task<string> OlusturAsync(NpgsqlConnection baglanti, int kullaniciId);
    Task<RefreshTokenDogrulamaSonucu> DogrulaAsync(NpgsqlConnection baglanti, string duzToken);
    Task KullanildiIsaretleAsync(NpgsqlConnection baglanti, int kayitId);
    Task IptalEtAsync(NpgsqlConnection baglanti, string duzToken);
    Task KullaniciTokenleriniIptalEtAsync(NpgsqlConnection baglanti, int kullaniciId);
}

/// <summary>
/// Refresh token saklama: düz metin yok; SHA-256 TokenHash.
/// Rotation + reuse detection (KullanildiMi).
/// </summary>
public class FirmaRefreshTokenServisi : IFirmaRefreshTokenServisi
{
    private readonly IConfiguration _configuration;

    public FirmaRefreshTokenServisi(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS "RefreshToken"
            (
                "Id" SERIAL PRIMARY KEY,
                "KullaniciId" INTEGER NOT NULL,
                "TokenHash" TEXT NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "BitisTarihi" TIMESTAMP NOT NULL,
                "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE
            );

            -- Eski şema (düz Token / AktifMi) → güvenli şemaya geçiş; oturumlar sıfırlanır.
            DO $mig$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.columns
                    WHERE table_schema = 'public'
                      AND table_name = 'RefreshToken'
                      AND column_name = 'Token'
                ) THEN
                    DELETE FROM "RefreshToken";

                    ALTER TABLE "RefreshToken" RENAME COLUMN "Token" TO "TokenHash";

                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public'
                          AND table_name = 'RefreshToken'
                          AND column_name = 'SonKullanmaTarihi'
                    ) THEN
                        ALTER TABLE "RefreshToken" RENAME COLUMN "SonKullanmaTarihi" TO "BitisTarihi";
                    END IF;

                    ALTER TABLE "RefreshToken"
                        ADD COLUMN IF NOT EXISTS "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE "RefreshToken"
                        ADD COLUMN IF NOT EXISTS "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE;

                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public'
                          AND table_name = 'RefreshToken'
                          AND column_name = 'AktifMi'
                    ) THEN
                        ALTER TABLE "RefreshToken" DROP COLUMN "AktifMi";
                    END IF;

                    DROP INDEX IF EXISTS "IX_RefreshToken_Token";
                    DROP INDEX IF EXISTS "IX_RefreshToken_Aktif_SonKullanma";
                END IF;
            END
            $mig$;

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_RefreshToken_TokenHash"
                ON "RefreshToken" ("TokenHash");

            CREATE INDEX IF NOT EXISTS "IX_RefreshToken_KullaniciId"
                ON "RefreshToken" ("KullaniciId");

            CREATE INDEX IF NOT EXISTS "IX_RefreshToken_Gecerlilik"
                ON "RefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task<string> OlusturAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        await TabloyuGarantiEtAsync(baglanti);

        var gun = int.Parse(_configuration["Jwt:RefreshTokenSuresiGun"] ?? "7");
        var duzToken = GuvenliTokenUret();
        var tokenHash = RefreshTokenHashYardimcisi.Hashle(duzToken);
        var bitis = DateTime.UtcNow.AddDays(gun);

        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RefreshToken"
                ("KullaniciId", "TokenHash", "OlusturmaTarihi", "BitisTarihi", "KullanildiMi", "IptalEdildiMi")
            VALUES
                (@kullaniciId, @tokenHash, @olusturma, @bitis, FALSE, FALSE)
            """, baglanti);
        komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
        komut.Parameters.AddWithValue("tokenHash", tokenHash);
        komut.Parameters.AddWithValue("olusturma", DateTime.UtcNow);
        komut.Parameters.AddWithValue("bitis", bitis);
        await komut.ExecuteNonQueryAsync();

        return duzToken;
    }

    public async Task<RefreshTokenDogrulamaSonucu> DogrulaAsync(
        NpgsqlConnection baglanti,
        string duzToken)
    {
        if (string.IsNullOrWhiteSpace(duzToken))
        {
            return new RefreshTokenDogrulamaSonucu(0, 0, RefreshTokenDurum.Bulunamadi);
        }

        await TabloyuGarantiEtAsync(baglanti);
        var tokenHash = RefreshTokenHashYardimcisi.Hashle(duzToken);

        await using var komut = new NpgsqlCommand(
            """
            SELECT "Id", "KullaniciId", "BitisTarihi", "KullanildiMi", "IptalEdildiMi"
            FROM "RefreshToken"
            WHERE "TokenHash" = @tokenHash
            LIMIT 1
            """, baglanti);
        komut.Parameters.AddWithValue("tokenHash", tokenHash);

        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return new RefreshTokenDogrulamaSonucu(0, 0, RefreshTokenDurum.Bulunamadi);
        }

        var id = okuyucu.GetInt32(0);
        var kullaniciId = okuyucu.GetInt32(1);
        var bitis = DateTime.SpecifyKind(okuyucu.GetDateTime(2), DateTimeKind.Utc);
        var kullanildiMi = okuyucu.GetBoolean(3);
        var iptalEdildiMi = okuyucu.GetBoolean(4);

        if (iptalEdildiMi)
        {
            return new RefreshTokenDogrulamaSonucu(id, kullaniciId, RefreshTokenDurum.IptalEdilmis);
        }

        if (kullanildiMi)
        {
            return new RefreshTokenDogrulamaSonucu(id, kullaniciId, RefreshTokenDurum.Kullanilmis);
        }

        if (bitis <= DateTime.UtcNow)
        {
            return new RefreshTokenDogrulamaSonucu(id, kullaniciId, RefreshTokenDurum.SuresiDolmus);
        }

        return new RefreshTokenDogrulamaSonucu(id, kullaniciId, RefreshTokenDurum.Gecerli);
    }

    public async Task KullanildiIsaretleAsync(NpgsqlConnection baglanti, int kayitId)
    {
        await using var komut = new NpgsqlCommand(
            """
            UPDATE "RefreshToken"
            SET "KullanildiMi" = TRUE, "IptalEdildiMi" = TRUE
            WHERE "Id" = @id
            """, baglanti);
        komut.Parameters.AddWithValue("id", kayitId);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task IptalEtAsync(NpgsqlConnection baglanti, string duzToken)
    {
        if (string.IsNullOrWhiteSpace(duzToken))
        {
            return;
        }

        await TabloyuGarantiEtAsync(baglanti);
        var tokenHash = RefreshTokenHashYardimcisi.Hashle(duzToken);

        await using var komut = new NpgsqlCommand(
            """
            UPDATE "RefreshToken"
            SET "IptalEdildiMi" = TRUE
            WHERE "TokenHash" = @tokenHash AND "IptalEdildiMi" = FALSE
            """, baglanti);
        komut.Parameters.AddWithValue("tokenHash", tokenHash);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task KullaniciTokenleriniIptalEtAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        await TabloyuGarantiEtAsync(baglanti);

        await using var komut = new NpgsqlCommand(
            """
            UPDATE "RefreshToken"
            SET "IptalEdildiMi" = TRUE
            WHERE "KullaniciId" = @kullaniciId AND "IptalEdildiMi" = FALSE
            """, baglanti);
        komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
        await komut.ExecuteNonQueryAsync();
    }

    private static string GuvenliTokenUret()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
