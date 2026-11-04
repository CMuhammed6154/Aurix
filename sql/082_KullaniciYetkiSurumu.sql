-- =============================================================================
-- Aurix V1 — Kullanici.YetkiSurumu (JWT stale yetki/şube engeli)
-- Düzeltme 31 / Düzeltme 39 — Bu dosyayı MANUEL çalıştırın.
-- Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 082_KullaniciYetkiSurumu
-- =============================================================================
-- Amaç: Access token içindeki YetkiSurumu claim ile DB sürümü karşılaştırılır.
-- Rol / şube / yetki / pasif / şifre / logout değişince sürüm artar; eski JWT 401 olur.
-- Refresh token'lar da iptal edilir (YetkiSurumuArtir / CikisYap).
-- JWT tenant çözmez; Tenant Host / X-AltAlanAdi → Merkez DB ile kalır.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- Çalışma sırası: her Firma (tenant) DB'sinde ayrı ayrı çalıştırın.
-- Risk: Düşük (idempotent ADD COLUMN). Mevcut satırlar DEFAULT 1 alır.
-- -----------------------------------------------------------------------------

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
