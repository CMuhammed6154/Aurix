-- ============================================================
-- Firma DB migration 003 — Kullanıcı giriş güvenliği
-- ============================================================

ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;

ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;

ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;
