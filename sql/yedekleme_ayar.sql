-- ============================================================
-- Aurix — YedeklemeAyar (merkez DB — otomatik yedekleme)
-- PostgreSQL uyumlu
-- ============================================================

-- 1) CREATE TABLE
CREATE TABLE IF NOT EXISTS "YedeklemeAyar"
(
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FirmaId" INTEGER NULL,
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "YedeklemePeriyodu" VARCHAR(20) NOT NULL DEFAULT 'Gunluk',
    "CalismaSaati" TIME NOT NULL DEFAULT TIME '03:00',
    "SonCalismaTarihi" TIMESTAMP NULL,
    "SonrakiCalismaTarihi" TIMESTAMP NULL,
    "SaklamaGunSayisi" INTEGER NOT NULL DEFAULT 30,
    CONSTRAINT "FK_YedeklemeAyar_Firma" FOREIGN KEY ("FirmaId")
        REFERENCES "Firma" ("Id") ON DELETE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_YedeklemeAyar_FirmaId"
    ON "YedeklemeAyar" ("FirmaId")
    WHERE "FirmaId" IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_YedeklemeAyar_Merkez"
    ON "YedeklemeAyar" ((1))
    WHERE "FirmaId" IS NULL;

CREATE INDEX IF NOT EXISTS "IX_YedeklemeAyar_AktifMi"
    ON "YedeklemeAyar" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_YedeklemeAyar_SonrakiCalismaTarihi"
    ON "YedeklemeAyar" ("SonrakiCalismaTarihi");


-- 2) ALTER TABLE
ALTER TABLE "YedeklemeAyar"
    ADD COLUMN IF NOT EXISTS "SaklamaGunSayisi" INTEGER NOT NULL DEFAULT 30;

ALTER TABLE "YedeklemeAyar"
    ADD COLUMN IF NOT EXISTS "SonrakiCalismaTarihi" TIMESTAMP NULL;


-- 3) Test INSERT (merkez — günlük 03:00)
INSERT INTO "YedeklemeAyar"
(
    "Id",
    "FirmaId",
    "AktifMi",
    "YedeklemePeriyodu",
    "CalismaSaati",
    "SonCalismaTarihi",
    "SonrakiCalismaTarihi",
    "SaklamaGunSayisi"
)
VALUES
(
    'cccccccc-dddd-eeee-ffff-aaaaaaaaaaaa'::uuid,
    NULL,
    FALSE,
    'Gunluk',
    TIME '03:00',
    NULL,
    NULL,
    30
)
ON CONFLICT ("Id") DO NOTHING;


-- 4) Test SELECT
SELECT
    "Id",
    "FirmaId",
    "AktifMi",
    "YedeklemePeriyodu",
    "CalismaSaati",
    "SonCalismaTarihi",
    "SonrakiCalismaTarihi",
    "SaklamaGunSayisi"
FROM "YedeklemeAyar"
ORDER BY "FirmaId" NULLS FIRST;
