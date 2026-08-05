-- ============================================================
-- Aurix — HataLoglari (merkez DB — merkezi hata yönetimi)
-- PostgreSQL uyumlu
-- ============================================================

-- 1) CREATE TABLE
CREATE TABLE IF NOT EXISTS "HataLoglari"
(
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FirmaId" INTEGER NULL,
    "KullaniciId" INTEGER NULL,
    "HataKodu" VARCHAR(50) NOT NULL DEFAULT 'ERR_500',
    "HataMesaji" TEXT NOT NULL DEFAULT '',
    "StackTrace" TEXT NOT NULL DEFAULT '',
    "RequestUrl" VARCHAR(500) NOT NULL DEFAULT '',
    "HttpMethod" VARCHAR(20) NOT NULL DEFAULT '',
    "IpAdresi" VARCHAR(100) NOT NULL DEFAULT '',
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "Durum" VARCHAR(30) NOT NULL DEFAULT 'Yeni',
    CONSTRAINT "FK_HataLoglari_Firma" FOREIGN KEY ("FirmaId")
        REFERENCES "Firma" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_OlusturmaTarihi"
    ON "HataLoglari" ("OlusturmaTarihi" DESC);

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_FirmaId"
    ON "HataLoglari" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_HataKodu"
    ON "HataLoglari" ("HataKodu");

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_Durum"
    ON "HataLoglari" ("Durum");

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_KullaniciId"
    ON "HataLoglari" ("KullaniciId");


-- 2) ALTER TABLE (mevcut kurulumlara güvenli eklemeler)
ALTER TABLE "HataLoglari"
    ADD COLUMN IF NOT EXISTS "Durum" VARCHAR(30) NOT NULL DEFAULT 'Yeni';

ALTER TABLE "HataLoglari"
    ADD COLUMN IF NOT EXISTS "IpAdresi" VARCHAR(100) NOT NULL DEFAULT '';


-- 3) Test INSERT
INSERT INTO "HataLoglari"
(
    "Id",
    "FirmaId",
    "KullaniciId",
    "HataKodu",
    "HataMesaji",
    "StackTrace",
    "RequestUrl",
    "HttpMethod",
    "IpAdresi",
    "OlusturmaTarihi",
    "Durum"
)
VALUES
(
    'aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee'::uuid,
    NULL,
    NULL,
    'ERR_500',
    'Test sistem hatası (merkezi hata yönetimi).',
    '',
    '/api/test',
    'GET',
    '127.0.0.1',
    NOW(),
    'Yeni'
)
ON CONFLICT ("Id") DO NOTHING;


-- 4) Test SELECT
SELECT
    "Id",
    "FirmaId",
    "KullaniciId",
    "HataKodu",
    "HataMesaji",
    "RequestUrl",
    "HttpMethod",
    "IpAdresi",
    "OlusturmaTarihi",
    "Durum"
FROM "HataLoglari"
ORDER BY "OlusturmaTarihi" DESC
LIMIT 20;
