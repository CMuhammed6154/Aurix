using Npgsql;

namespace Aurix.Infrastructure.Helpers;

/// <summary>Firma Kullanici tablosuna login güvenlik kolonlarını ekler (idempotent).</summary>
public static class KullaniciGirisGuvenlikSema
{
    public static async Task GarantiEtAsync(NpgsqlConnection baglanti, CancellationToken iptalToken = default)
    {
        await using var komut = new NpgsqlCommand(
            """
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "YetkiSurumu" INTEGER NOT NULL DEFAULT 1;
            """, baglanti);
        await komut.ExecuteNonQueryAsync(iptalToken);
    }
}
