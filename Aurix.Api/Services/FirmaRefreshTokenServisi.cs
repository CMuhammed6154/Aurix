using System.Security.Cryptography;
using Npgsql;

namespace Aurix.Api.Services;

public interface IFirmaRefreshTokenServisi
{
    Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti);
    Task<string> OlusturAsync(NpgsqlConnection baglanti, int kullaniciId);
    Task<(int KullaniciId, bool Gecerli)?> GetirAsync(NpgsqlConnection baglanti, string token);
    Task PasifYapAsync(NpgsqlConnection baglanti, string token);
    Task KullaniciTokenleriniPasifYapAsync(NpgsqlConnection baglanti, int kullaniciId);
}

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
                "Token" TEXT NOT NULL,
                "SonKullanmaTarihi" TIMESTAMP NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_RefreshToken_Token"
                ON "RefreshToken" ("Token");

            CREATE INDEX IF NOT EXISTS "IX_RefreshToken_KullaniciId"
                ON "RefreshToken" ("KullaniciId");
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task<string> OlusturAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        await TabloyuGarantiEtAsync(baglanti);

        var gun = int.Parse(_configuration["Jwt:RefreshTokenSuresiGun"] ?? "7");
        var token = GuvenliTokenUret();
        var sonKullanma = DateTime.UtcNow.AddDays(gun);

        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RefreshToken"
                ("KullaniciId", "Token", "SonKullanmaTarihi", "OlusturmaTarihi", "AktifMi")
            VALUES
                (@kullaniciId, @token, @sonKullanma, @olusturma, TRUE)
            """, baglanti);
        komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
        komut.Parameters.AddWithValue("token", token);
        komut.Parameters.AddWithValue("sonKullanma", sonKullanma);
        komut.Parameters.AddWithValue("olusturma", DateTime.UtcNow);
        await komut.ExecuteNonQueryAsync();

        return token;
    }

    public async Task<(int KullaniciId, bool Gecerli)?> GetirAsync(NpgsqlConnection baglanti, string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        await TabloyuGarantiEtAsync(baglanti);

        await using var komut = new NpgsqlCommand(
            """
            SELECT "KullaniciId", "AktifMi", "SonKullanmaTarihi"
            FROM "RefreshToken"
            WHERE "Token" = @token
            LIMIT 1
            """, baglanti);
        komut.Parameters.AddWithValue("token", token.Trim());

        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return null;
        }

        var kullaniciId = okuyucu.GetInt32(0);
        var aktifMi = okuyucu.GetBoolean(1);
        var sonKullanma = okuyucu.GetDateTime(2);
        var gecerli = aktifMi && sonKullanma > DateTime.UtcNow;
        return (kullaniciId, gecerli);
    }

    public async Task PasifYapAsync(NpgsqlConnection baglanti, string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        await TabloyuGarantiEtAsync(baglanti);

        await using var komut = new NpgsqlCommand(
            """
            UPDATE "RefreshToken"
            SET "AktifMi" = FALSE
            WHERE "Token" = @token AND "AktifMi" = TRUE
            """, baglanti);
        komut.Parameters.AddWithValue("token", token.Trim());
        await komut.ExecuteNonQueryAsync();
    }

    public async Task KullaniciTokenleriniPasifYapAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        await TabloyuGarantiEtAsync(baglanti);

        await using var komut = new NpgsqlCommand(
            """
            UPDATE "RefreshToken"
            SET "AktifMi" = FALSE
            WHERE "KullaniciId" = @kullaniciId AND "AktifMi" = TRUE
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
