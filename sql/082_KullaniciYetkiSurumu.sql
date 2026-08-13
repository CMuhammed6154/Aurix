-- =============================================================================
-- Aurix V1 — Düzeltme 14: Kullanici.YetkiSurumu (JWT stale yetki/şube engeli)
-- Bu dosyayı MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 082_KullaniciYetkiSurumu
-- =============================================================================
-- Amaç: Access token içindeki YetkiSurumu claim ile DB sürümü karşılaştırılır.
-- Rol / şube / yetki / pasif / şifre / logout değişince sürüm artar; eski JWT 401 olur.
-- Refresh token'lar da iptal edilir (YetkiSurumuArtir / CikisYap).
-- =============================================================================

-- -----------------------------------------------------------------------------
-- A) KOLON KONTROLÜ (salt okuma)
-- -----------------------------------------------------------------------------

SELECT column_name, data_type, column_default, is_nullable
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'Kullanici'
  AND column_name = 'YetkiSurumu';

-- -----------------------------------------------------------------------------
-- B) KOLON EKLEME (idempotent)
-- -----------------------------------------------------------------------------

ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "YetkiSurumu" INTEGER NOT NULL DEFAULT 1;

-- -----------------------------------------------------------------------------
-- C) DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT column_name, data_type, column_default
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'Kullanici'
  AND column_name = 'YetkiSurumu';

-- Örnek: mevcut kullanıcıların sürümü (salt okuma)
-- SELECT "Id", "Email", "AktifMi", "YetkiSurumu" FROM "Kullanici" ORDER BY "Id";
