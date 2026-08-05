namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public sealed record FirmaMigrasyonTanimi(
    int Versiyon,
    string MigrationAdi,
    string Sql);

/// <summary>Sıralı firma DB migration tanımları (embedded).</summary>
public static class FirmaMigrasyonKayitDefteri
{
    /// <summary>Yeni firma oluşturma sonrası baseline (SistemVersiyon tablosu şemada kurulur).</summary>
    public const int BaselineVersiyon = 1;
    public const string BaselineMigrationAdi = "20260805_001_SistemVersiyon";

    public static IReadOnlyList<FirmaMigrasyonTanimi> Tum { get; } =
    [
        new(
            1,
            BaselineMigrationAdi,
            """
            CREATE TABLE IF NOT EXISTS "SistemVersiyon"
            (
                "Id" SERIAL PRIMARY KEY,
                "Versiyon" INTEGER NOT NULL,
                "MigrationAdi" VARCHAR(200) NOT NULL,
                "UygulamaVersiyonu" VARCHAR(50) NOT NULL DEFAULT '',
                "BasariliMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "HataMesaji" TEXT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyon_Versiyon_Basarili"
                ON "SistemVersiyon" ("Versiyon")
                WHERE "BasariliMi" = TRUE;

            CREATE INDEX IF NOT EXISTS "IX_SistemVersiyon_OlusturmaTarihi"
                ON "SistemVersiyon" ("OlusturmaTarihi" DESC);
            """),
        new(
            2,
            "20260805_002_RefreshTokenHash",
            """
            -- Düz metin Token → TokenHash; oturumlar güvenlik nedeniyle sıfırlanır.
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

            CREATE INDEX IF NOT EXISTS "IX_RefreshToken_Gecerlilik"
                ON "RefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");
            """),
        new(
            3,
            "20260805_003_KullaniciGirisGuvenlik",
            """
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;
            """)
    ];

    public static IReadOnlyList<FirmaMigrasyonTanimi> EksikleriBul(int mevcutVersiyon) =>
        Tum.Where(m => m.Versiyon > mevcutVersiyon).OrderBy(m => m.Versiyon).ToList();

    public static int HedefVersiyon => Tum.Count == 0 ? 0 : Tum.Max(m => m.Versiyon);
}
