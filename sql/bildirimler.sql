-- ============================================================
-- Aurix — Bildirimler (merkez DB)
-- PostgreSQL uyumlu
-- ============================================================

-- 1) CREATE TABLE
CREATE TABLE IF NOT EXISTS "Bildirimler"
(
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FirmaId" INTEGER NULL,
    "KullaniciId" INTEGER NULL,
    "Baslik" VARCHAR(200) NOT NULL,
    "Mesaj" TEXT NOT NULL DEFAULT '',
    "BildirimTuru" VARCHAR(30) NOT NULL DEFAULT 'Bilgi',
    "OkunduMu" BOOLEAN NOT NULL DEFAULT FALSE,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "OkunmaTarihi" TIMESTAMP NULL,
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT "FK_Bildirimler_Firma" FOREIGN KEY ("FirmaId")
        REFERENCES "Firma" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_FirmaId"
    ON "Bildirimler" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_KullaniciId"
    ON "Bildirimler" ("KullaniciId");

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_OkunduMu"
    ON "Bildirimler" ("OkunduMu");

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_AktifMi"
    ON "Bildirimler" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_OlusturmaTarihi"
    ON "Bildirimler" ("OlusturmaTarihi" DESC);


-- 2) ALTER TABLE (mevcut kurulumlara güvenli eklemeler)
ALTER TABLE "Bildirimler"
    ADD COLUMN IF NOT EXISTS "OkunmaTarihi" TIMESTAMP NULL;

ALTER TABLE "Bildirimler"
    ADD COLUMN IF NOT EXISTS "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE;


-- 3) Test INSERT
INSERT INTO "Bildirimler"
(
    "Id",
    "FirmaId",
    "KullaniciId",
    "Baslik",
    "Mesaj",
    "BildirimTuru",
    "OkunduMu",
    "OlusturmaTarihi",
    "AktifMi"
)
SELECT
    'bbbbbbbb-cccc-dddd-eeee-ffffffffffff'::uuid,
    1,
    NULL,
    'Sistem bakımı',
    'Yarın 02:00–04:00 arasında planlı bakım yapılacaktır.',
    'Sistem',
    FALSE,
    NOW(),
    TRUE
WHERE EXISTS (SELECT 1 FROM "Firma" WHERE "Id" = 1)
  AND NOT EXISTS (
      SELECT 1 FROM "Bildirimler"
      WHERE "Id" = 'bbbbbbbb-cccc-dddd-eeee-ffffffffffff'::uuid
  );

INSERT INTO "Bildirimler"
(
    "Id",
    "FirmaId",
    "KullaniciId",
    "Baslik",
    "Mesaj",
    "BildirimTuru",
    "OkunduMu",
    "OlusturmaTarihi",
    "AktifMi"
)
VALUES
(
    'cccccccc-dddd-eeee-ffff-000000000001'::uuid,
    NULL,
    NULL,
    'Yeni güncelleme yayınlandı',
    'Aurix yönetim paneli için yeni sürüm kullanıma açıldı.',
    'Bilgi',
    FALSE,
    NOW(),
    TRUE
)
ON CONFLICT ("Id") DO NOTHING;


-- 4) Test SELECT
SELECT
    "Id",
    "FirmaId",
    "KullaniciId",
    "Baslik",
    "Mesaj",
    "BildirimTuru",
    "OkunduMu",
    "OlusturmaTarihi",
    "OkunmaTarihi",
    "AktifMi"
FROM "Bildirimler"
WHERE "AktifMi" = TRUE
ORDER BY "OlusturmaTarihi" DESC
LIMIT 20;
