-- ============================================================
-- Aurix — DosyaBilgileri (merkez DB)
-- PostgreSQL uyumlu
-- ============================================================

-- 1) CREATE TABLE
CREATE TABLE IF NOT EXISTS "DosyaBilgileri"
(
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FirmaId" INTEGER NOT NULL,
    "DosyaAdi" VARCHAR(260) NOT NULL,
    "OrjinalDosyaAdi" VARCHAR(260) NOT NULL,
    "DosyaYolu" TEXT NOT NULL,
    "DosyaUzantisi" VARCHAR(20) NOT NULL DEFAULT '',
    "DosyaBoyutu" BIGINT NOT NULL DEFAULT 0,
    "DosyaTuru" VARCHAR(50) NOT NULL,
    "MimeType" VARCHAR(150) NOT NULL DEFAULT '',
    "YukleyenKullaniciId" INTEGER NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT "FK_DosyaBilgileri_Firma" FOREIGN KEY ("FirmaId")
        REFERENCES "Firma" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_DosyaBilgileri_FirmaId"
    ON "DosyaBilgileri" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_DosyaBilgileri_DosyaTuru"
    ON "DosyaBilgileri" ("DosyaTuru");

CREATE INDEX IF NOT EXISTS "IX_DosyaBilgileri_AktifMi"
    ON "DosyaBilgileri" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_DosyaBilgileri_OlusturmaTarihi"
    ON "DosyaBilgileri" ("OlusturmaTarihi" DESC);


-- 2) ALTER TABLE (mevcut kurulumlara güvenli ek alan / indeks)
ALTER TABLE "DosyaBilgileri"
    ADD COLUMN IF NOT EXISTS "MimeType" VARCHAR(150) NOT NULL DEFAULT '';

ALTER TABLE "DosyaBilgileri"
    ADD COLUMN IF NOT EXISTS "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE;


-- 3) Test INSERT (FirmaId=1 kaydı varsa çalışır)
INSERT INTO "DosyaBilgileri"
(
    "Id",
    "FirmaId",
    "DosyaAdi",
    "OrjinalDosyaAdi",
    "DosyaYolu",
    "DosyaUzantisi",
    "DosyaBoyutu",
    "DosyaTuru",
    "MimeType",
    "YukleyenKullaniciId",
    "OlusturmaTarihi",
    "AktifMi"
)
SELECT
    'aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee'::uuid,
    1,
    'test-logo.png',
    'ornek-logo.png',
    'uploads/firmalar/1/logo/test-logo.png',
    '.png',
    1024,
    'logo',
    'image/png',
    1,
    NOW(),
    TRUE
WHERE EXISTS (SELECT 1 FROM "Firma" WHERE "Id" = 1)
  AND NOT EXISTS (
      SELECT 1 FROM "DosyaBilgileri"
      WHERE "Id" = 'aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee'::uuid
  );


-- 4) Test SELECT
SELECT
    "Id",
    "FirmaId",
    "DosyaAdi",
    "OrjinalDosyaAdi",
    "DosyaYolu",
    "DosyaUzantisi",
    "DosyaBoyutu",
    "DosyaTuru",
    "MimeType",
    "YukleyenKullaniciId",
    "OlusturmaTarihi",
    "AktifMi"
FROM "DosyaBilgileri"
WHERE "AktifMi" = TRUE
ORDER BY "OlusturmaTarihi" DESC
LIMIT 20;
