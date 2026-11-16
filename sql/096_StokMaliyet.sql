-- =============================================================================
-- Aurix V1 — Stok maliyeti / değerleme kolonları
-- Bu dosyayı MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 096_StokMaliyet
--
-- Belirti: Stok sayfası açılırken s.BirimMaliyet sütunu mevcut değil (42703) hatası.
-- Neden: Bu firma DB'sinde migration 96 henüz uygulanmamış.
-- Risk: Düşük (idempotent ADD COLUMN IF NOT EXISTS). Mevcut veriye dokunmaz;
-- yeni kolonlar DEFAULT 0 / NULL ile eklenir.
-- =============================================================================

ALTER TABLE "Stok" ADD COLUMN IF NOT EXISTS "BirimMaliyet" NUMERIC(18, 2) NOT NULL DEFAULT 0;

ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "BirimMaliyet" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "ToplamMaliyet" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "HasMaliyeti" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "IscilikMaliyeti" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18, 2) NULL;
ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "KurDegeri" NUMERIC(18, 6) NULL;

ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18, 2) NOT NULL DEFAULT 0;
ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18, 2) NOT NULL DEFAULT 0;

ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "Maliyet" NUMERIC(18, 2) NULL;
ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "BrutKar" NUMERIC(18, 2) NULL;

-- -----------------------------------------------------------------------------
-- DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT table_name, column_name
FROM information_schema.columns
WHERE table_schema = 'public'
  AND (
    (table_name = 'Stok' AND column_name = 'BirimMaliyet')
    OR (table_name = 'StokHareket' AND column_name IN
        ('BirimMaliyet', 'ToplamMaliyet', 'HasMaliyeti', 'IscilikMaliyeti', 'TasMaliyeti', 'DigerMaliyet', 'KurDegeri'))
    OR (table_name = 'AlisKalem' AND column_name IN ('TasMaliyeti', 'DigerMaliyet'))
    OR (table_name = 'SatisKalem' AND column_name IN ('Maliyet', 'BrutKar'))
  )
ORDER BY table_name, column_name;
