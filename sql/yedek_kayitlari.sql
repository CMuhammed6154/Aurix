-- ============================================================
-- Aurix — YedekKayitlari (merkez DB — yedekleme altyapısı)
-- PostgreSQL uyumlu
-- ============================================================

-- 1) CREATE TABLE
CREATE TABLE IF NOT EXISTS "YedekKayitlari"
(
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FirmaId" INTEGER NULL,
    "DosyaAdi" VARCHAR(255) NOT NULL,
    "DosyaYolu" VARCHAR(500) NOT NULL,
    "DosyaBoyutu" BIGINT NOT NULL DEFAULT 0,
    "YedekTuru" VARCHAR(30) NOT NULL DEFAULT 'Manuel',
    "Durum" VARCHAR(30) NOT NULL DEFAULT 'Bekliyor',
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "OlusturanKullaniciId" INTEGER NULL,
    "TamamlanmaTarihi" TIMESTAMP NULL,
    "HataMesaji" TEXT NOT NULL DEFAULT '',
    CONSTRAINT "FK_YedekKayitlari_Firma" FOREIGN KEY ("FirmaId")
        REFERENCES "Firma" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_YedekKayitlari_OlusturmaTarihi"
    ON "YedekKayitlari" ("OlusturmaTarihi" DESC);

CREATE INDEX IF NOT EXISTS "IX_YedekKayitlari_FirmaId"
    ON "YedekKayitlari" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_YedekKayitlari_Durum"
    ON "YedekKayitlari" ("Durum");

CREATE INDEX IF NOT EXISTS "IX_YedekKayitlari_YedekTuru"
    ON "YedekKayitlari" ("YedekTuru");


-- 2) ALTER TABLE (mevcut kurulumlara güvenli eklemeler)
ALTER TABLE "YedekKayitlari"
    ADD COLUMN IF NOT EXISTS "HataMesaji" TEXT NOT NULL DEFAULT '';

ALTER TABLE "YedekKayitlari"
    ADD COLUMN IF NOT EXISTS "TamamlanmaTarihi" TIMESTAMP NULL;


-- 3) Test INSERT
INSERT INTO "YedekKayitlari"
(
    "Id",
    "FirmaId",
    "DosyaAdi",
    "DosyaYolu",
    "DosyaBoyutu",
    "YedekTuru",
    "Durum",
    "OlusturmaTarihi",
    "OlusturanKullaniciId",
    "TamamlanmaTarihi",
    "HataMesaji"
)
VALUES
(
    'bbbbbbbb-cccc-dddd-eeee-ffffffffffff'::uuid,
    NULL,
    '2026-08-05_120000_backup.dump',
    'merkez/2026-08-05_120000_backup.dump',
    0,
    'Manuel',
    'Tamamlandi',
    NOW(),
    NULL,
    NOW(),
    ''
)
ON CONFLICT ("Id") DO NOTHING;


-- 4) Test SELECT
SELECT
    "Id",
    "FirmaId",
    "DosyaAdi",
    "DosyaYolu",
    "DosyaBoyutu",
    "YedekTuru",
    "Durum",
    "OlusturmaTarihi",
    "OlusturanKullaniciId",
    "TamamlanmaTarihi",
    "HataMesaji"
FROM "YedekKayitlari"
ORDER BY "OlusturmaTarihi" DESC
LIMIT 20;
