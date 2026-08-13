-- ============================================================
-- Aurix V1 — Alış Modülü (070_Alis)
-- Firma DB'de çalıştırın. DROP / TRUNCATE YOK.
-- SistemVersiyon kaydını API migrasyon runner yazar; bu scriptte INSERT yok.
-- ============================================================

CREATE TABLE IF NOT EXISTS "Alis"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "SubeId" INTEGER NOT NULL,
    "AlisNo" VARCHAR(20) NOT NULL,
    "CariId" INTEGER NULL,
    "AlisTarihi" TIMESTAMP NOT NULL,
    "AraToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "GenelToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
    "Aciklama" TEXT NOT NULL DEFAULT '',
    "Durum" VARCHAR(20) NOT NULL DEFAULT 'Taslak',
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturanKullaniciId" INTEGER NOT NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "GuncelleyenKullaniciId" INTEGER NULL,
    "GuncellemeTarihi" TIMESTAMP NULL,
    CONSTRAINT "FK_Alis_Sube" FOREIGN KEY ("SubeId")
        REFERENCES "Subeler" ("Id"),
    CONSTRAINT "FK_Alis_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id"),
    CONSTRAINT "FK_Alis_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "FK_Alis_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "CK_Alis_AraToplam" CHECK ("AraToplam" >= 0),
    CONSTRAINT "CK_Alis_IndirimTutari" CHECK ("IndirimTutari" >= 0),
    CONSTRAINT "CK_Alis_GenelToplam" CHECK ("GenelToplam" >= 0),
    CONSTRAINT "CK_Alis_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
    CONSTRAINT "CK_Alis_Durum" CHECK ("Durum" IN ('Taslak', 'Tamamlandi', 'Iptal'))
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Alis_FirmaId_AlisNo"
    ON "Alis" ("FirmaId", "AlisNo");
CREATE INDEX IF NOT EXISTS "IX_Alis_FirmaId_SubeId_AlisTarihi"
    ON "Alis" ("FirmaId", "SubeId", "AlisTarihi");
CREATE INDEX IF NOT EXISTS "IX_Alis_CariId"
    ON "Alis" ("CariId");
CREATE INDEX IF NOT EXISTS "IX_Alis_Durum"
    ON "Alis" ("Durum");

CREATE TABLE IF NOT EXISTS "AlisKalem"
(
    "Id" SERIAL PRIMARY KEY,
    "AlisId" INTEGER NOT NULL,
    "UrunId" INTEGER NOT NULL,
    "Miktar" NUMERIC(18, 4) NOT NULL,
    "Gram" NUMERIC(18, 4) NULL,
    "HasGram" NUMERIC(18, 4) NULL,
    "BirimFiyat" NUMERIC(18, 2) NOT NULL,
    "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "KdvOrani" NUMERIC(5, 2) NULL,
    "SatirToplami" NUMERIC(18, 2) NOT NULL,
    "SiraNo" INTEGER NOT NULL DEFAULT 1,
    CONSTRAINT "FK_AlisKalem_Alis" FOREIGN KEY ("AlisId")
        REFERENCES "Alis" ("Id"),
    CONSTRAINT "FK_AlisKalem_Urun" FOREIGN KEY ("UrunId")
        REFERENCES "Urun" ("Id"),
    CONSTRAINT "CK_AlisKalem_Miktar" CHECK ("Miktar" > 0),
    CONSTRAINT "CK_AlisKalem_BirimFiyat" CHECK ("BirimFiyat" >= 0),
    CONSTRAINT "CK_AlisKalem_IndirimTutari" CHECK ("IndirimTutari" >= 0),
    CONSTRAINT "CK_AlisKalem_SatirToplami" CHECK ("SatirToplami" >= 0),
    CONSTRAINT "CK_AlisKalem_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
    CONSTRAINT "CK_AlisKalem_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
);

CREATE INDEX IF NOT EXISTS "IX_AlisKalem_AlisId"
    ON "AlisKalem" ("AlisId");
CREATE INDEX IF NOT EXISTS "IX_AlisKalem_UrunId"
    ON "AlisKalem" ("UrunId");

CREATE TABLE IF NOT EXISTS "AlisOdeme"
(
    "Id" SERIAL PRIMARY KEY,
    "AlisId" INTEGER NOT NULL,
    "OdemeTipi" VARCHAR(30) NOT NULL DEFAULT 'Nakit',
    "KasaId" INTEGER NOT NULL,
    "Tutar" NUMERIC(18, 2) NOT NULL,
    "ParaBirimi" VARCHAR(3) NOT NULL,
    "Aciklama" TEXT NOT NULL DEFAULT '',
    CONSTRAINT "FK_AlisOdeme_Alis" FOREIGN KEY ("AlisId")
        REFERENCES "Alis" ("Id"),
    CONSTRAINT "FK_AlisOdeme_Kasa" FOREIGN KEY ("KasaId")
        REFERENCES "Kasa" ("Id"),
    CONSTRAINT "CK_AlisOdeme_Tutar" CHECK ("Tutar" > 0),
    CONSTRAINT "CK_AlisOdeme_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
    CONSTRAINT "CK_AlisOdeme_OdemeTipi" CHECK ("OdemeTipi" IN ('Nakit'))
);

CREATE INDEX IF NOT EXISTS "IX_AlisOdeme_AlisId"
    ON "AlisOdeme" ("AlisId");
CREATE INDEX IF NOT EXISTS "IX_AlisOdeme_KasaId"
    ON "AlisOdeme" ("KasaId");

INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
SELECT 'ALIS', 'Alış', 45, TRUE
WHERE NOT EXISTS (
    SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'ALIS'
);

INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
SELECT r."Id", s."Id", TRUE, TRUE
FROM "Rol" r
CROSS JOIN "Sayfa" s
WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici', 'DepoPersoneli')
  AND s."SayfaKodu" = 'ALIS'
  AND NOT EXISTS (
    SELECT 1 FROM "RolSayfaYetki" rsy
    WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
  );

INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
SELECT r."Id", s."Id", TRUE, FALSE
FROM "Rol" r
CROSS JOIN "Sayfa" s
WHERE r."RolAdi" = 'Muhasebe'
  AND s."SayfaKodu" = 'ALIS'
  AND NOT EXISTS (
    SELECT 1 FROM "RolSayfaYetki" rsy
    WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
  );
