-- ============================================================
-- Firma DB migration 002 — RefreshToken hash
-- Düz metin Token → TokenHash; eski oturumlar sıfırlanır.
-- ============================================================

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
