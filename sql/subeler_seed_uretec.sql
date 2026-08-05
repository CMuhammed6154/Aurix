-- ============================================================
-- Merkez DB (aurix_merkez) — FirmaSube → Subeler INSERT üreteci
-- ============================================================
-- 1) Aşağıdaki sorguyu aurix_merkez'de çalıştırın
-- 2) :firma_id değerini değiştirin
-- 3) Çıkan satırları ilgili firma DB'sinde çalıştırın
-- ============================================================

-- SELECT format(
--   'INSERT INTO "Subeler" ("Id","Guid","SubeAdi","SubeKodu","YetkiliKisi","Telefon","Email","Adres","Il","Ilce","PostaKodu","VergiDairesi","VergiNo","AktifMi","OlusturmaTarihi","GuncellemeTarihi") VALUES (%s, %L::uuid, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %s, %L::timestamp, %s) ON CONFLICT ("Id") DO UPDATE SET "SubeAdi"=EXCLUDED."SubeAdi","SubeKodu"=EXCLUDED."SubeKodu","YetkiliKisi"=EXCLUDED."YetkiliKisi","Telefon"=EXCLUDED."Telefon","Email"=EXCLUDED."Email","Adres"=EXCLUDED."Adres","Il"=EXCLUDED."Il","Ilce"=EXCLUDED."Ilce","PostaKodu"=EXCLUDED."PostaKodu","VergiDairesi"=EXCLUDED."VergiDairesi","VergiNo"=EXCLUDED."VergiNo","AktifMi"=EXCLUDED."AktifMi","GuncellemeTarihi"=EXCLUDED."GuncellemeTarihi";',
--   "Id",
--   "Guid"::text,
--   "SubeAdi",
--   COALESCE("SubeKodu",''),
--   COALESCE("YetkiliKisi",''),
--   COALESCE("Telefon",''),
--   COALESCE("Email",''),
--   COALESCE("Adres",''),
--   COALESCE("Il",''),
--   COALESCE("Ilce",''),
--   COALESCE("PostaKodu",''),
--   COALESCE("VergiDairesi",''),
--   COALESCE("VergiNo",''),
--   CASE WHEN "AktifMi" THEN 'TRUE' ELSE 'FALSE' END,
--   "OlusturmaTarihi"::text,
--   CASE WHEN "GuncellemeTarihi" IS NULL THEN 'NULL' ELSE quote_literal("GuncellemeTarihi"::text) || '::timestamp' END
-- ) AS sql_komut
-- FROM "FirmaSube"
-- WHERE "FirmaId" = 1   -- <-- firma id
-- ORDER BY "Id";

-- Hangi firmanın hangi şubeleri var?
SELECT f."Id" AS "FirmaId", f."FirmaAdi", f."AltAlan",
       COUNT(s."Id") AS "SubeSayisi",
       COUNT(s."Id") FILTER (WHERE s."AktifMi") AS "AktifSube"
FROM "Firma" f
LEFT JOIN "FirmaSube" s ON s."FirmaId" = f."Id"
GROUP BY f."Id", f."FirmaAdi", f."AltAlan"
ORDER BY f."Id";
