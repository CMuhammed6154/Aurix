-- =============================================================================
-- Aurix V1 — Düzeltme 19 / 11: Marka + ÜrünGrubu UNIQUE (FirmaId + Kod)
-- MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu: 084_MarkaUrunGrubuUnique
-- Case: LOWER(TRIM(Kod)). Boş Kod UNIQUE dışı (çoklu boş kod serbest).
-- Duplicate varsa UNIQUE oluşturulamaz — önce A + onaylı temizlik.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- A) DUPLICATE ANALİZ (salt okuma)
-- -----------------------------------------------------------------------------

-- Marka: aynı FirmaId + Kod (normalize)
SELECT "FirmaId",
       LOWER(TRIM("Kod")) AS "KodNorm",
       COUNT(*) AS "Adet",
       STRING_AGG("Id"::text, ', ' ORDER BY "Id") AS "Idler",
       STRING_AGG(TRIM("Ad"), ' | ' ORDER BY "Id") AS "Adlar"
FROM "Marka"
WHERE TRIM(COALESCE("Kod", '')) <> ''
GROUP BY "FirmaId", LOWER(TRIM("Kod"))
HAVING COUNT(*) > 1
ORDER BY "FirmaId", "KodNorm";

-- UrunGrubu: aynı FirmaId + Kod (normalize)
SELECT "FirmaId",
       LOWER(TRIM("Kod")) AS "KodNorm",
       COUNT(*) AS "Adet",
       STRING_AGG("Id"::text, ', ' ORDER BY "Id") AS "Idler",
       STRING_AGG(TRIM("Ad"), ' | ' ORDER BY "Id") AS "Adlar"
FROM "UrunGrubu"
WHERE TRIM(COALESCE("Kod", '')) <> ''
GROUP BY "FirmaId", LOWER(TRIM("Kod"))
HAVING COUNT(*) > 1
ORDER BY "FirmaId", "KodNorm";

-- Duplicate Marka'ya bağlı ürünler (karar için)
SELECT m."FirmaId", m."Id" AS "MarkaId", TRIM(m."Kod") AS "Kod", m."Ad",
       COUNT(u."Id") AS "UrunAdet"
FROM "Marka" m
LEFT JOIN "Urun" u ON u."MarkaId" = m."Id" AND u."FirmaId" = m."FirmaId"
WHERE TRIM(COALESCE(m."Kod", '')) <> ''
  AND EXISTS (
        SELECT 1 FROM "Marka" m2
        WHERE m2."FirmaId" = m."FirmaId"
          AND LOWER(TRIM(m2."Kod")) = LOWER(TRIM(m."Kod"))
          AND m2."Id" <> m."Id"
    )
GROUP BY m."FirmaId", m."Id", m."Kod", m."Ad"
ORDER BY m."FirmaId", LOWER(TRIM(m."Kod")), m."Id";

-- Duplicate UrunGrubu'ya bağlı ürünler
SELECT g."FirmaId", g."Id" AS "UrunGrubuId", TRIM(g."Kod") AS "Kod", g."Ad",
       COUNT(u."Id") AS "UrunAdet"
FROM "UrunGrubu" g
LEFT JOIN "Urun" u ON u."UrunGrubuId" = g."Id" AND u."FirmaId" = g."FirmaId"
WHERE TRIM(COALESCE(g."Kod", '')) <> ''
  AND EXISTS (
        SELECT 1 FROM "UrunGrubu" g2
        WHERE g2."FirmaId" = g."FirmaId"
          AND LOWER(TRIM(g2."Kod")) = LOWER(TRIM(g."Kod"))
          AND g2."Id" <> g."Id"
    )
GROUP BY g."FirmaId", g."Id", g."Kod", g."Ad"
ORDER BY g."FirmaId", LOWER(TRIM(g."Kod")), g."Id";

-- -----------------------------------------------------------------------------
-- B) VERİ DÜZELTME (ONAY SONRASI — otomatik çalıştırmayın)
-- Örnek yaklaşım: ürünleri tutulan MarkaId'ye taşı, diğerini pasife al.
-- DELETE/TRUNCATE YOK. Hangi Id tutulacak kullanıcı kararıdır.
-- -----------------------------------------------------------------------------

-- ÖRNEK (yorumlu): ürünleri Marka Id=TUTULAN'a taşı
-- UPDATE "Urun" SET "MarkaId" = :tutulanId
-- WHERE "FirmaId" = :firmaId AND "MarkaId" = :silinecekId;
-- UPDATE "Marka" SET "AktifMi" = FALSE WHERE "Id" = :silinecekId AND "FirmaId" = :firmaId;
-- Aynı mantık UrunGrubu için "UrunGrubuId" / "UrunGrubu".

-- -----------------------------------------------------------------------------
-- C) UNIQUE INDEX (duplicate yoksa)
-- -----------------------------------------------------------------------------

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Marka_FirmaId_Kod"
    ON "Marka" ("FirmaId", LOWER(TRIM("Kod")))
    WHERE TRIM("Kod") <> '';

CREATE UNIQUE INDEX IF NOT EXISTS "UX_UrunGrubu_FirmaId_Kod"
    ON "UrunGrubu" ("FirmaId", LOWER(TRIM("Kod")))
    WHERE TRIM("Kod") <> '';

-- -----------------------------------------------------------------------------
-- D) DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename IN ('Marka', 'UrunGrubu')
  AND indexname LIKE 'UX_%'
ORDER BY tablename, indexname;
