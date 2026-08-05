-- ============================================================
-- Aurix V1 öncesi teknik iyileştirme — MANUEL SQL PAKETİ
-- Madde 3 (RefreshToken hash) + Madde 4 (Login kilit) + Madde 5 (Merkez migration)
-- Madde 1–2: yalnızca kod (SQL yok)
--
-- Kullanım:
--   1) Merkez DB (aurix_merkez) üzerinde BÖLÜM A çalıştırın
--   2) Her firma DB üzerinde BÖLÜM B çalıştırın
-- Idempotent: IF NOT EXISTS / güvenli dönüşümler
-- ============================================================


-- ############################################################
-- BÖLÜM A — MERKEZ DB (aurix_merkez)
-- ############################################################

-- A1) Migration takip tablosu (Madde 5)
CREATE TABLE IF NOT EXISTS "SistemVersiyonlari"
(
    "Id" SERIAL PRIMARY KEY,
    "Versiyon" INTEGER NOT NULL,
    "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
    "UygulamaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyonlari_Versiyon"
    ON "SistemVersiyonlari" ("Versiyon");

CREATE INDEX IF NOT EXISTS "IX_SistemVersiyonlari_UygulamaTarihi"
    ON "SistemVersiyonlari" ("UygulamaTarihi" DESC);

-- A2) Bildirim + admin giriş güvenliği (Madde 4 + eski Program.cs / Madde 5-001)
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

-- A3) Bu paketi manuel uyguladıysanız versiyon kaydı (isteğe bağlı)
INSERT INTO "SistemVersiyonlari" ("Versiyon", "Aciklama", "UygulamaTarihi")
SELECT 1, '001_BildirimDuyuruVeGirisGuvenlik.sql: manuel paket', NOW()
WHERE NOT EXISTS (SELECT 1 FROM "SistemVersiyonlari" WHERE "Versiyon" = 1);


-- ############################################################
-- BÖLÜM B — FİRMA DB (her tenant / aurix_firma_*)
-- Madde 3: RefreshToken hash | Madde 4: Kullanıcı giriş kilidi
-- ############################################################

-- B1) RefreshToken → TokenHash (Madde 3)
-- UYARI: Eski düz metin token satırları silinir; kullanıcılar yeniden login olur.
DO $mig$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'RefreshToken'
          AND column_name = 'Token'
    ) THEN
        DELETE FROM "RefreshToken";
        ALTER TABLE "RefreshToken" RENAME COLUMN "Token" TO "TokenHash";

        IF EXISTS (
            SELECT 1 FROM information_schema.columns
            WHERE table_schema = 'public'
              AND table_name = 'RefreshToken'
              AND column_name = 'SonKullanmaTarihi'
        ) THEN
            ALTER TABLE "RefreshToken" RENAME COLUMN "SonKullanmaTarihi" TO "BitisTarihi";
        END IF;

        ALTER TABLE "RefreshToken"
            ADD COLUMN IF NOT EXISTS "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE;
        ALTER TABLE "RefreshToken"
            ADD COLUMN IF NOT EXISTS "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE;

        IF EXISTS (
            SELECT 1 FROM information_schema.columns
            WHERE table_schema = 'public'
              AND table_name = 'RefreshToken'
              AND column_name = 'AktifMi'
        ) THEN
            ALTER TABLE "RefreshToken" DROP COLUMN "AktifMi";
        END IF;

        DROP INDEX IF EXISTS "IX_RefreshToken_Token";
        DROP INDEX IF EXISTS "IX_RefreshToken_Aktif_SonKullanma";
    END IF;
END
$mig$;

CREATE UNIQUE INDEX IF NOT EXISTS "IX_RefreshToken_TokenHash"
    ON "RefreshToken" ("TokenHash");

CREATE INDEX IF NOT EXISTS "IX_RefreshToken_Gecerlilik"
    ON "RefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");

-- B2) Kullanıcı giriş kilidi (Madde 4)
ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
ALTER TABLE "Kullanici"
    ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;

-- B3) Firma SistemVersiyon kayıtları (isteğe bağlı — Admin migrasyon da yazar)
CREATE TABLE IF NOT EXISTS "SistemVersiyon"
(
    "Id" SERIAL PRIMARY KEY,
    "Versiyon" INTEGER NOT NULL,
    "MigrationAdi" VARCHAR(200) NOT NULL,
    "UygulamaVersiyonu" VARCHAR(50) NOT NULL DEFAULT '',
    "BasariliMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "HataMesaji" TEXT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyon_Versiyon_Basarili"
    ON "SistemVersiyon" ("Versiyon")
    WHERE "BasariliMi" = TRUE;
