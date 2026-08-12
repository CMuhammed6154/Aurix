-- ============================================================
-- Aurix V1 — Satış Modülü (060_Satis)
-- Firma DB'de çalıştırın. DROP / TRUNCATE YOK.
-- SistemVersiyon kaydını API migrasyon runner yazar; bu scriptte INSERT yok.
-- ============================================================

CREATE TABLE IF NOT EXISTS "Satis"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "SubeId" INTEGER NOT NULL,
    "SatisNo" VARCHAR(20) NOT NULL,
    "CariId" INTEGER NULL,
    "SatisTarihi" TIMESTAMP NOT NULL,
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
    CONSTRAINT "FK_Satis_Sube" FOREIGN KEY ("SubeId")
        REFERENCES "Subeler" ("Id"),
    CONSTRAINT "FK_Satis_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id"),
    CONSTRAINT "FK_Satis_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "FK_Satis_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "CK_Satis_AraToplam" CHECK ("AraToplam" >= 0),
    CONSTRAINT "CK_Satis_IndirimTutari" CHECK ("IndirimTutari" >= 0),
    CONSTRAINT "CK_Satis_GenelToplam" CHECK ("GenelToplam" >= 0),
    CONSTRAINT "CK_Satis_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
    CONSTRAINT "CK_Satis_Durum" CHECK ("Durum" IN ('Taslak', 'Tamamlandi', 'Iptal'))
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Satis_FirmaId_SatisNo"
    ON "Satis" ("FirmaId", "SatisNo");
CREATE INDEX IF NOT EXISTS "IX_Satis_FirmaId_SubeId_SatisTarihi"
    ON "Satis" ("FirmaId", "SubeId", "SatisTarihi");
CREATE INDEX IF NOT EXISTS "IX_Satis_CariId"
    ON "Satis" ("CariId");
CREATE INDEX IF NOT EXISTS "IX_Satis_Durum"
    ON "Satis" ("Durum");

CREATE TABLE IF NOT EXISTS "SatisKalem"
(
    "Id" SERIAL PRIMARY KEY,
    "SatisId" INTEGER NOT NULL,
    "UrunId" INTEGER NOT NULL,
    "Miktar" NUMERIC(18, 4) NOT NULL,
    "Gram" NUMERIC(18, 4) NULL,
    "HasGram" NUMERIC(18, 4) NULL,
    "BirimFiyat" NUMERIC(18, 2) NOT NULL,
    "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "KdvOrani" NUMERIC(5, 2) NULL,
    "SatirToplami" NUMERIC(18, 2) NOT NULL,
    "SiraNo" INTEGER NOT NULL DEFAULT 1,
    CONSTRAINT "FK_SatisKalem_Satis" FOREIGN KEY ("SatisId")
        REFERENCES "Satis" ("Id"),
    CONSTRAINT "FK_SatisKalem_Urun" FOREIGN KEY ("UrunId")
        REFERENCES "Urun" ("Id"),
    CONSTRAINT "CK_SatisKalem_Miktar" CHECK ("Miktar" > 0),
    CONSTRAINT "CK_SatisKalem_BirimFiyat" CHECK ("BirimFiyat" >= 0),
    CONSTRAINT "CK_SatisKalem_IndirimTutari" CHECK ("IndirimTutari" >= 0),
    CONSTRAINT "CK_SatisKalem_SatirToplami" CHECK ("SatirToplami" >= 0),
    CONSTRAINT "CK_SatisKalem_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
    CONSTRAINT "CK_SatisKalem_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
);

CREATE INDEX IF NOT EXISTS "IX_SatisKalem_SatisId"
    ON "SatisKalem" ("SatisId");
CREATE INDEX IF NOT EXISTS "IX_SatisKalem_UrunId"
    ON "SatisKalem" ("UrunId");

CREATE TABLE IF NOT EXISTS "SatisOdeme"
(
    "Id" SERIAL PRIMARY KEY,
    "SatisId" INTEGER NOT NULL,
    "OdemeTipi" VARCHAR(30) NOT NULL DEFAULT 'Nakit',
    "KasaId" INTEGER NOT NULL,
    "Tutar" NUMERIC(18, 2) NOT NULL,
    "ParaBirimi" VARCHAR(3) NOT NULL,
    "Aciklama" TEXT NOT NULL DEFAULT '',
    CONSTRAINT "FK_SatisOdeme_Satis" FOREIGN KEY ("SatisId")
        REFERENCES "Satis" ("Id"),
    CONSTRAINT "FK_SatisOdeme_Kasa" FOREIGN KEY ("KasaId")
        REFERENCES "Kasa" ("Id"),
    CONSTRAINT "CK_SatisOdeme_Tutar" CHECK ("Tutar" > 0),
    CONSTRAINT "CK_SatisOdeme_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
    CONSTRAINT "CK_SatisOdeme_OdemeTipi" CHECK ("OdemeTipi" IN ('Nakit'))
);

CREATE INDEX IF NOT EXISTS "IX_SatisOdeme_SatisId"
    ON "SatisOdeme" ("SatisId");
CREATE INDEX IF NOT EXISTS "IX_SatisOdeme_KasaId"
    ON "SatisOdeme" ("KasaId");
