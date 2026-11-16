-- =============================================================================
-- Aurix V1 — BankaHesap / BankaHareket tabloları
-- Bu dosyayı MANUEL çalıştırın. Agent SQL/migration ÇALIŞTIRMAZ.
-- Firma DB (tenant). Gomulu eşdeğeri: 095_BankaHesap
--
-- Belirti: Banka sayfası açılırken "BankaHesap" nesnesi mevcut değil (42P01) hatası.
-- Neden: Bu firma DB'sinde migration 95 henüz uygulanmamış.
-- Risk: Düşük (idempotent CREATE TABLE IF NOT EXISTS). Mevcut veriye dokunmaz.
-- =============================================================================

CREATE TABLE IF NOT EXISTS "BankaHesap"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "SubeId" INTEGER NOT NULL,
    "BankaAdi" VARCHAR(150) NOT NULL,
    "BankaSubeAdi" VARCHAR(100) NOT NULL DEFAULT '',
    "BankaSubeKodu" VARCHAR(20) NOT NULL DEFAULT '',
    "HesapAdi" VARCHAR(150) NOT NULL,
    "Iban" VARCHAR(34) NOT NULL,
    "HesapNo" VARCHAR(40) NOT NULL DEFAULT '',
    "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
    "Aciklama" TEXT NOT NULL DEFAULT '',
    "Bakiye" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturanKullaniciId" INTEGER NOT NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "GuncelleyenKullaniciId" INTEGER NULL,
    "GuncellemeTarihi" TIMESTAMP NULL,
    CONSTRAINT "FK_BankaHesap_Sube" FOREIGN KEY ("SubeId")
        REFERENCES "Subeler" ("Id"),
    CONSTRAINT "FK_BankaHesap_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "FK_BankaHesap_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "CK_BankaHesap_Bakiye" CHECK ("Bakiye" >= 0),
    CONSTRAINT "CK_BankaHesap_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR'))
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_Iban"
    ON "BankaHesap" ("FirmaId", "Iban");
CREATE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_SubeId"
    ON "BankaHesap" ("FirmaId", "SubeId");
CREATE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_AktifMi"
    ON "BankaHesap" ("FirmaId", "AktifMi");
CREATE INDEX IF NOT EXISTS "IX_BankaHesap_ParaBirimi"
    ON "BankaHesap" ("ParaBirimi");

CREATE TABLE IF NOT EXISTS "BankaHareket"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "SubeId" INTEGER NOT NULL,
    "BankaHesapId" INTEGER NOT NULL,
    "HareketTipi" VARCHAR(30) NOT NULL,
    "Tutar" NUMERIC(18, 2) NOT NULL,
    "ParaBirimi" VARCHAR(3) NOT NULL,
    "OncekiBakiye" NUMERIC(18, 2) NOT NULL,
    "SonrakiBakiye" NUMERIC(18, 2) NOT NULL,
    "CariId" INTEGER NULL,
    "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
    "KaynakId" INTEGER NULL,
    "IlgiliHareketId" INTEGER NULL,
    "HareketTarihi" TIMESTAMP NOT NULL,
    "Aciklama" TEXT NOT NULL DEFAULT '',
    "OlusturanKullaniciId" INTEGER NOT NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT "FK_BankaHareket_Sube" FOREIGN KEY ("SubeId")
        REFERENCES "Subeler" ("Id"),
    CONSTRAINT "FK_BankaHareket_BankaHesap" FOREIGN KEY ("BankaHesapId")
        REFERENCES "BankaHesap" ("Id"),
    CONSTRAINT "FK_BankaHareket_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id"),
    CONSTRAINT "FK_BankaHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "CK_BankaHareket_Tutar" CHECK ("Tutar" > 0),
    CONSTRAINT "CK_BankaHareket_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
    CONSTRAINT "CK_BankaHareket_Bakiye" CHECK ("OncekiBakiye" >= 0 AND "SonrakiBakiye" >= 0),
    CONSTRAINT "CK_BankaHareket_HareketTipi" CHECK ("HareketTipi" IN (
        'GelenHavale', 'GidenHavale', 'Tahsilat', 'Odeme',
        'TransferCikisi', 'TransferGirisi', 'AcilisBakiyesi', 'Duzeltme'
    ))
);

CREATE INDEX IF NOT EXISTS "IX_BankaHareket_FirmaId_SubeId_HareketTarihi"
    ON "BankaHareket" ("FirmaId", "SubeId", "HareketTarihi");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_BankaHesapId"
    ON "BankaHareket" ("BankaHesapId");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_HareketTipi"
    ON "BankaHareket" ("HareketTipi");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_CariId"
    ON "BankaHareket" ("CariId");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_Kaynak"
    ON "BankaHareket" ("KaynakTipi", "KaynakId");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_IlgiliHareketId"
    ON "BankaHareket" ("IlgiliHareketId");
CREATE INDEX IF NOT EXISTS "IX_BankaHareket_ParaBirimi"
    ON "BankaHareket" ("ParaBirimi");

INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
SELECT 'BANKA', 'Banka Hesapları', 56, TRUE
WHERE NOT EXISTS (
    SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'BANKA'
);

INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
SELECT r."Id", s."Id", TRUE, TRUE
FROM "Rol" r
CROSS JOIN "Sayfa" s
WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici')
  AND s."SayfaKodu" = 'BANKA'
  AND NOT EXISTS (
    SELECT 1 FROM "RolSayfaYetki" rsy
    WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
  );

INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
SELECT r."Id", s."Id", TRUE, TRUE
FROM "Rol" r
CROSS JOIN "Sayfa" s
WHERE r."RolAdi" = 'Muhasebe'
  AND s."SayfaKodu" = 'BANKA'
  AND NOT EXISTS (
    SELECT 1 FROM "RolSayfaYetki" rsy
    WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
  );

-- -----------------------------------------------------------------------------
-- DOĞRULAMA
-- -----------------------------------------------------------------------------

SELECT table_name FROM information_schema.tables
WHERE table_schema = 'public' AND table_name IN ('BankaHesap', 'BankaHareket');
