-- ============================================================
-- Aurix V0 → V1: Firma DB şube mimarisi migration
-- ============================================================
-- ÇALIŞTIRMA YERİ: Her firma veritabanı (ör. aurix_demo)
-- Merkez DB'de (aurix_merkez) çalıştırmayın.
--
-- SIRALAMA:
--   A) Bu dosyanın A bölümünü çalıştır
--   B) Seed yap (Admin şube listesi veya aşağıdaki örnek INSERT)
--   C) Bu dosyanın C bölümünü çalıştır
-- ============================================================

-- ========================= A) TABLO + KOLON =========================

CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE IF NOT EXISTS "Subeler"
(
    "Id" INTEGER PRIMARY KEY,
    "Guid" UUID NOT NULL DEFAULT gen_random_uuid(),
    "SubeAdi" VARCHAR(200) NOT NULL,
    "SubeKodu" VARCHAR(50) NOT NULL DEFAULT '',
    "YetkiliKisi" VARCHAR(150) NOT NULL DEFAULT '',
    "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
    "Email" VARCHAR(200) NOT NULL DEFAULT '',
    "Adres" TEXT NOT NULL DEFAULT '',
    "Il" VARCHAR(100) NOT NULL DEFAULT '',
    "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
    "PostaKodu" VARCHAR(20) NOT NULL DEFAULT '',
    "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
    "VergiNo" VARCHAR(50) NOT NULL DEFAULT '',
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "GuncellemeTarihi" TIMESTAMP NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Subeler_SubeKodu"
    ON "Subeler" (LOWER(TRIM("SubeKodu")))
    WHERE TRIM("SubeKodu") <> '';

CREATE INDEX IF NOT EXISTS "IX_Subeler_AktifMi"
    ON "Subeler" ("AktifMi");

ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "VarsayilanSubeId" INTEGER NULL;

-- Yetim KullaniciSube (Subeler'de karşılığı olmayanlar)
DELETE FROM "KullaniciSube"
WHERE NOT EXISTS (
    SELECT 1
    FROM "Subeler"
    WHERE "Subeler"."Id" = "KullaniciSube"."SubeId"
);

-- FirmaAyar yetimleri (kolon yoksa bu satırı atlayın)
UPDATE "FirmaAyar"
SET "VarsayilanSubeId" = NULL
WHERE "VarsayilanSubeId" IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM "Subeler"
      WHERE "Subeler"."Id" = "FirmaAyar"."VarsayilanSubeId"
  );

-- ========================= B) SEED =========================
-- Merkezden Id'leri kopyalayın. Örnek (Id'leri kendi FirmaSube kaydınıza göre değiştirin):
--
-- INSERT INTO "Subeler" (
--   "Id", "Guid", "SubeAdi", "SubeKodu", "YetkiliKisi", "Telefon", "Email",
--   "Adres", "Il", "Ilce", "PostaKodu", "VergiDairesi", "VergiNo",
--   "AktifMi", "OlusturmaTarihi", "GuncellemeTarihi")
-- VALUES (
--   1, gen_random_uuid(), 'Merkez', 'MRK', '', '', '',
--   '', '', '', '', '', '',
--   TRUE, NOW(), NULL)
-- ON CONFLICT ("Id") DO UPDATE SET
--   "SubeAdi" = EXCLUDED."SubeAdi",
--   "SubeKodu" = EXCLUDED."SubeKodu",
--   "AktifMi" = EXCLUDED."AktifMi";
--
-- ALTERNATİF: Admin → Şubeler listesi (firma filtresi) otomatik sync yazar.
-- Seed sonrası KullaniciSube bağlarını kontrol edin / yeniden ekleyin.

-- ========================= C) FK + VARSAYILAN =========================
-- Seed tamamlandıktan sonra çalıştırın.

UPDATE "Kullanici"
SET "VarsayilanSubeId" = (
    SELECT "KullaniciSube"."SubeId"
    FROM "KullaniciSube"
    INNER JOIN "Subeler"
        ON "Subeler"."Id" = "KullaniciSube"."SubeId"
       AND "Subeler"."AktifMi" = TRUE
    WHERE "KullaniciSube"."KullaniciId" = "Kullanici"."Id"
    ORDER BY "KullaniciSube"."SubeId"
    LIMIT 1
)
WHERE "VarsayilanSubeId" IS NULL
   OR NOT EXISTS (
       SELECT 1
       FROM "Subeler"
       WHERE "Subeler"."Id" = "Kullanici"."VarsayilanSubeId"
   );

ALTER TABLE "Kullanici" DROP CONSTRAINT IF EXISTS "FK_Kullanici_VarsayilanSube";
ALTER TABLE "Kullanici"
    ADD CONSTRAINT "FK_Kullanici_VarsayilanSube"
    FOREIGN KEY ("VarsayilanSubeId")
    REFERENCES "Subeler" ("Id")
    ON DELETE SET NULL;

CREATE INDEX IF NOT EXISTS "IX_Kullanici_VarsayilanSubeId"
    ON "Kullanici" ("VarsayilanSubeId");

ALTER TABLE "KullaniciSube" DROP CONSTRAINT IF EXISTS "FK_KullaniciSube_Sube";
ALTER TABLE "KullaniciSube"
    ADD CONSTRAINT "FK_KullaniciSube_Sube"
    FOREIGN KEY ("SubeId")
    REFERENCES "Subeler" ("Id")
    ON DELETE CASCADE;

ALTER TABLE "FirmaAyar" DROP CONSTRAINT IF EXISTS "FK_FirmaAyar_VarsayilanSube";
ALTER TABLE "FirmaAyar"
    ADD CONSTRAINT "FK_FirmaAyar_VarsayilanSube"
    FOREIGN KEY ("VarsayilanSubeId")
    REFERENCES "Subeler" ("Id")
    ON DELETE SET NULL;

CREATE INDEX IF NOT EXISTS "IX_FirmaAyar_VarsayilanSubeId"
    ON "FirmaAyar" ("VarsayilanSubeId");

-- Doğrulama:
-- SELECT "Id", "SubeAdi", "SubeKodu", "AktifMi" FROM "Subeler" ORDER BY "Id";
-- SELECT "Id", "Email", "VarsayilanSubeId" FROM "Kullanici";
