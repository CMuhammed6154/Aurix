-- =============================================================================
-- Aurix V1 — Kur UNIQUE (FirmaId + KurTuru + Kod + Tarih)
-- Düzeltme 13 / 25. Bu dosyayı MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 081_KurUnique
-- Not: CREATE UNIQUE başarısız olursa önce duplicate temizliği gerekir.
-- DELETE otomatik çalıştırmayın; hangi Id tutulacak kullanıcı kararıdır.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- A) MEVCUT INDEX KONTROLÜ (salt okuma)
-- -----------------------------------------------------------------------------

SELECT indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND tablename = 'Kur'
ORDER BY indexname;

-- -----------------------------------------------------------------------------
-- B) DUPLICATE KONTROLÜ (salt okuma)
-- -----------------------------------------------------------------------------

SELECT
    "FirmaId",
    "KurTuru",
    "Kod",
    "Tarih",
    COUNT(*) AS "Adet"
FROM "Kur"
GROUP BY
    "FirmaId",
    "KurTuru",
    "Kod",
    "Tarih"
HAVING COUNT(*) > 1
ORDER BY
    "FirmaId",
    "Tarih",
    "Kod";

-- -----------------------------------------------------------------------------
-- C) DUPLICATE DETAY (salt okuma — karar için)
-- -----------------------------------------------------------------------------

SELECT
    k."Id",
    k."FirmaId",
    k."KurTuru",
    k."Kod",
    k."Tarih",
    k."Alis",
    k."Satis",
    k."Kaynak",
    k."AktifMi",
    k."OlusturmaTarihi"
FROM "Kur" k
WHERE EXISTS (
    SELECT 1
    FROM "Kur" d
    WHERE d."FirmaId" = k."FirmaId"
      AND d."KurTuru" = k."KurTuru"
      AND d."Kod" = k."Kod"
      AND d."Tarih" = k."Tarih"
    GROUP BY d."FirmaId", d."KurTuru", d."Kod", d."Tarih"
    HAVING COUNT(*) > 1
)
ORDER BY
    k."FirmaId",
    k."KurTuru",
    k."Kod",
    k."Tarih",
    k."OlusturmaTarihi",
    k."Id";

-- Not: Kur.Id başka tablolarda FK ile kullanılmıyor (satış/alış belgeye snapshot
-- kur yazmaz; Kur referansı yok). Yine de DELETE öncesi kullanıcı onayı gerekir.

-- -----------------------------------------------------------------------------
-- D) VERİ DÜZELTME (ONAY SONRASI — otomatik çalıştırmayın)
-- Örnek: aynı business key içinde tutulacak Id dışındakileri pasife al
-- (fiziksel DELETE yerine pasif tercih edilebilir; UNIQUE aktif+pasif hepsine uygulanır).
-- UNIQUE tüm satırlar için geçerlidir; pasif duplicate da index'i engeller.
-- Bu yüzden duplicate satırlardan biri tutulmalı, diğerleri başka Tarih'e
-- kaydırılmalı VEYA (kullanıcı onayıyla) silinmeli.
--
-- ÖRNEK (yorumlu) — yalnızca kullanıcı Id seçtikten sonra:
-- DELETE FROM "Kur"
-- WHERE "Id" = :silinecekId
--   AND "FirmaId" = :firmaId;
--
-- Veya Tarih kaydırma (iş kuralına aykırı olabilir — dikkat):
-- UPDATE "Kur" SET "Tarih" = "Tarih" - 1
-- WHERE "Id" = :silinecekId AND "FirmaId" = :firmaId;
-- -----------------------------------------------------------------------------

-- -----------------------------------------------------------------------------
-- E) TEMİZLİK SONRASI DUPLICATE KONTROL (B tekrar)
-- -----------------------------------------------------------------------------
-- B sorgusu 0 satır dönmeli.

-- -----------------------------------------------------------------------------
-- F) UNIQUE INDEX (duplicate yoksa)
-- -----------------------------------------------------------------------------

CREATE UNIQUE INDEX IF NOT EXISTS "UX_Kur_Firma_Tur_Kod_Tarih"
    ON "Kur" ("FirmaId", "KurTuru", "Kod", "Tarih");

-- -----------------------------------------------------------------------------
-- G) DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename = 'Kur'
  AND indexname = 'UX_Kur_Firma_Tur_Kod_Tarih';

-- -----------------------------------------------------------------------------
-- H) ESKİ NON-UNIQUE INDEX (yalnızca öneri — otomatik çalıştırmayın)
-- IX_Kur_FirmaId_KurTuru_Kod_Tarih liste sıralaması (DESC) içindir;
-- UX equality unique sağlar. İkisi bir arada kalabilir.
-- Disk/bakım için gereksiz görülürse (ölçüm sonrası):
-- DROP INDEX IF EXISTS "IX_Kur_FirmaId_KurTuru_Kod_Tarih";
-- -----------------------------------------------------------------------------
