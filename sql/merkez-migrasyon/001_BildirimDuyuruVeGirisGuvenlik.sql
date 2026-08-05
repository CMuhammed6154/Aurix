-- Merkez DB migration 001
-- Bildirim duyuru alanları + admin giriş güvenlik kolonları
-- Idempotent (ADD COLUMN IF NOT EXISTS)

ALTER TABLE "Bildirimler"
    ADD COLUMN IF NOT EXISTS "AdminKaynakliMi" BOOLEAN NOT NULL DEFAULT FALSE;
ALTER TABLE "Bildirimler"
    ADD COLUMN IF NOT EXISTS "DuyuruMu" BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE "SistemYoneticisi"
    ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
ALTER TABLE "SistemYoneticisi"
    ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
ALTER TABLE "SistemYoneticisi"
    ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;

UPDATE "Bildirimler"
SET "AdminKaynakliMi" = TRUE
WHERE "FirmaId" IS NULL AND "AdminKaynakliMi" = FALSE;

UPDATE "Bildirimler"
SET "DuyuruMu" = FALSE
WHERE "Baslik" IN (
    'Yeni kullanıcı oluşturuldu',
    'Yetki değiştirildi',
    'Otomatik yedek alındı',
    'Otomatik yedekleme hatası'
);

UPDATE "Bildirimler"
SET "DuyuruMu" = TRUE
WHERE "DuyuruMu" = FALSE
  AND "Baslik" NOT IN (
    'Yeni kullanıcı oluşturuldu',
    'Yetki değiştirildi',
    'Otomatik yedek alındı',
    'Otomatik yedekleme hatası'
  );

CREATE INDEX IF NOT EXISTS "IX_Bildirimler_AdminKaynakliMi"
    ON "Bildirimler" ("AdminKaynakliMi");
CREATE INDEX IF NOT EXISTS "IX_Bildirimler_DuyuruMu"
    ON "Bildirimler" ("DuyuruMu");
