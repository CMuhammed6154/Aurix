-- =============================================================================
-- Aurix V1 — Düzeltme 18 / 10: CariGrubu tanım tablosu
-- Bu dosyayı MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 083_CariGrubu
--
-- Geri dönüş: DROP CONSTRAINT FK_Cari_CariGrubu; CariGrubuId kolonunu bırakabilirsiniz
-- (veri kaybı yok — eski VARCHAR "CariGrubu" korunur). Tablo DROP yalnızca onay gerekir.
-- Büyük/küçük harf varyantları otomatik birleştirilmez — A bölümü + kullanıcı kararı.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- A) ANALİZ (salt okuma) — önce bunları çalıştırın
-- -----------------------------------------------------------------------------

-- Benzersiz grup metinleri (firma bazlı)
SELECT "FirmaId", TRIM("CariGrubu") AS "Grup", COUNT(*) AS "Adet"
FROM "Cari"
WHERE TRIM(COALESCE("CariGrubu", '')) <> ''
GROUP BY "FirmaId", TRIM("CariGrubu")
ORDER BY "FirmaId", "Grup";

-- Boş / null grup
SELECT COUNT(*) AS "BosVeyaNull"
FROM "Cari"
WHERE "CariGrubu" IS NULL OR TRIM("CariGrubu") = '';

-- Büyük/küçük harf / boşluk varyantları (otomatik birleştirilmez — kullanıcı onayı gerekir)
SELECT "FirmaId", LOWER(TRIM("CariGrubu")) AS "Normalize",
       COUNT(DISTINCT TRIM("CariGrubu")) AS "FarkliYazim",
       STRING_AGG(DISTINCT TRIM("CariGrubu"), ' | ') AS "Ornekler"
FROM "Cari"
WHERE TRIM(COALESCE("CariGrubu", '')) <> ''
GROUP BY "FirmaId", LOWER(TRIM("CariGrubu"))
HAVING COUNT(DISTINCT TRIM("CariGrubu")) > 1;

-- -----------------------------------------------------------------------------
-- B) ŞEMA + VERİ TAŞIMA (idempotent)
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS "CariGrubu"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "Kod" VARCHAR(50) NOT NULL DEFAULT '',
    "Ad" VARCHAR(100) NOT NULL,
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS "IX_CariGrubu_FirmaId"
    ON "CariGrubu" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_CariGrubu_FirmaId_AktifMi"
    ON "CariGrubu" ("FirmaId", "AktifMi");

CREATE UNIQUE INDEX IF NOT EXISTS "UX_CariGrubu_FirmaId_Kod"
    ON "CariGrubu" ("FirmaId", LOWER(TRIM("Kod")))
    WHERE TRIM("Kod") <> '';

ALTER TABLE "Cari"
    ADD COLUMN IF NOT EXISTS "CariGrubuId" INTEGER NULL;

INSERT INTO "CariGrubu" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
SELECT DISTINCT ON (c."FirmaId", TRIM(c."CariGrubu"))
    c."FirmaId",
    '',
    TRIM(c."CariGrubu"),
    TRUE,
    NOW()
FROM "Cari" c
WHERE TRIM(COALESCE(c."CariGrubu", '')) <> ''
  AND NOT EXISTS (
        SELECT 1 FROM "CariGrubu" g
        WHERE g."FirmaId" = c."FirmaId"
          AND TRIM(g."Ad") = TRIM(c."CariGrubu")
    )
ORDER BY c."FirmaId", TRIM(c."CariGrubu");

UPDATE "Cari" c
SET "CariGrubuId" = g."Id"
FROM "CariGrubu" g
WHERE c."CariGrubuId" IS NULL
  AND g."FirmaId" = c."FirmaId"
  AND TRIM(COALESCE(c."CariGrubu", '')) <> ''
  AND TRIM(g."Ad") = TRIM(c."CariGrubu");

DO $cari_grup_fk$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'FK_Cari_CariGrubu'
    ) THEN
        ALTER TABLE "Cari"
            ADD CONSTRAINT "FK_Cari_CariGrubu"
            FOREIGN KEY ("CariGrubuId")
            REFERENCES "CariGrubu" ("Id")
            ON DELETE SET NULL;
    END IF;
END
$cari_grup_fk$;

CREATE INDEX IF NOT EXISTS "IX_Cari_CariGrubuId"
    ON "Cari" ("CariGrubuId");

-- -----------------------------------------------------------------------------
-- C) DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT COUNT(*) AS "IdAtanamayanMetinliCari"
FROM "Cari"
WHERE TRIM(COALESCE("CariGrubu", '')) <> ''
  AND "CariGrubuId" IS NULL;

-- -----------------------------------------------------------------------------
-- D) ESKİ KOLON KALDIRMA (ONAY SONRASI — isteğe bağlı)
-- Uygulama artık CariGrubuId kullanır. Metin kolonunu ancak doğrulama OK ise silin.
-- DELETE/TRUNCATE YOK; yalnızca kolon DROP.
-- -----------------------------------------------------------------------------

-- DROP INDEX IF EXISTS "IX_Cari_CariGrubu";
-- ALTER TABLE "Cari" DROP COLUMN IF EXISTS "CariGrubu";
