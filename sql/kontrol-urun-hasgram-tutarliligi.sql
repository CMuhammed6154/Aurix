-- Salt okunur tanı sorgusu — hiçbir veri değiştirmez.
-- Her firma (tenant) veritabanında ayrı ayrı çalıştırılır.
-- Amaç: C-1 düzeltmesi öncesi oluşmuş, Gram x Ayar.Milyem ile saklı HasGram değeri
-- uyuşmayan ürün kayıtlarını listelemek. Düzeltme (UPDATE) bu script'in kapsamı dışıdır;
-- sonuçları inceleyip karar vermek firma/admin tarafına aittir.

SELECT
    u."Id",
    u."UrunNo",
    u."UrunAdi",
    u."Gram",
    u."HasGram" AS "KayitliHasGram",
    a."Milyem",
    ROUND(u."Gram" * a."Milyem", 4) AS "BeklenenHasGram",
    ROUND(u."HasGram" - ROUND(u."Gram" * a."Milyem", 4), 4) AS "Fark"
FROM "Urun" u
INNER JOIN "Ayar" a ON a."Id" = u."AyarId"
WHERE u."Gram" IS NOT NULL
  AND u."HasGram" IS NOT NULL
  AND a."Milyem" IS NOT NULL
  AND ABS(u."HasGram" - ROUND(u."Gram" * a."Milyem", 4)) > 0.0001
ORDER BY ABS(u."HasGram" - ROUND(u."Gram" * a."Milyem", 4)) DESC;
