-- ============================================================
-- Firma DB migration 010 — Cari Yönetimi
-- Tablolar: Cari, CariAdres, CariYetkili, CariHareket
-- Cari kart: firma bazlı | Cari hareket: firma + şube + kullanıcı
-- ============================================================

-- ------------------------------------------------------------
-- Cari (müşteri / tedarikçi kartı — firma bazlı)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "Cari"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "CariKodu" VARCHAR(50) NOT NULL,
    "Unvan" VARCHAR(250) NOT NULL,
    "CariTipi" VARCHAR(30) NOT NULL,
    "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
    "VergiNumarasi" VARCHAR(50) NOT NULL DEFAULT '',
    "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
    "Email" VARCHAR(200) NOT NULL DEFAULT '',
    "Aciklama" TEXT NOT NULL DEFAULT '',
    "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
    "OlusturanKullaniciId" INTEGER NOT NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    "GuncelleyenKullaniciId" INTEGER NULL,
    "GuncellemeTarihi" TIMESTAMP NULL,
    CONSTRAINT "FK_Cari_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "FK_Cari_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
        REFERENCES "Kullanici" ("Id")
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Cari_FirmaId_CariKodu"
    ON "Cari" ("FirmaId", "CariKodu");

CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId"
    ON "Cari" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_Cari_Unvan"
    ON "Cari" ("Unvan");

CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId_AktifMi"
    ON "Cari" ("FirmaId", "AktifMi");

CREATE INDEX IF NOT EXISTS "IX_Cari_CariTipi"
    ON "Cari" ("CariTipi");


-- ------------------------------------------------------------
-- CariAdres (1 — N)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "CariAdres"
(
    "Id" SERIAL PRIMARY KEY,
    "CariId" INTEGER NOT NULL,
    "AdresTipi" VARCHAR(30) NOT NULL,
    "Adres" TEXT NOT NULL DEFAULT '',
    "Il" VARCHAR(100) NOT NULL DEFAULT '',
    "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
    "VarsayilanMi" BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT "FK_CariAdres_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_CariAdres_CariId"
    ON "CariAdres" ("CariId");

CREATE INDEX IF NOT EXISTS "IX_CariAdres_CariId_VarsayilanMi"
    ON "CariAdres" ("CariId", "VarsayilanMi");


-- ------------------------------------------------------------
-- CariYetkili (1 — N)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "CariYetkili"
(
    "Id" SERIAL PRIMARY KEY,
    "CariId" INTEGER NOT NULL,
    "AdSoyad" VARCHAR(150) NOT NULL,
    "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
    "Email" VARCHAR(200) NOT NULL DEFAULT '',
    "Aciklama" TEXT NOT NULL DEFAULT '',
    CONSTRAINT "FK_CariYetkili_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_CariYetkili_CariId"
    ON "CariYetkili" ("CariId");


-- ------------------------------------------------------------
-- CariHareket (firma + şube + kullanıcı — finans hareketi)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "CariHareket"
(
    "Id" SERIAL PRIMARY KEY,
    "FirmaId" INTEGER NOT NULL,
    "SubeId" INTEGER NOT NULL,
    "CariId" INTEGER NOT NULL,
    "HareketTarihi" TIMESTAMP NOT NULL,
    "HareketTipi" VARCHAR(50) NOT NULL,
    "Aciklama" TEXT NOT NULL DEFAULT '',
    "Borc" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "Alacak" NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
    "KaynakId" INTEGER NULL,
    "OlusturanKullaniciId" INTEGER NOT NULL,
    "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT "FK_CariHareket_Cari" FOREIGN KEY ("CariId")
        REFERENCES "Cari" ("Id"),
    CONSTRAINT "FK_CariHareket_Sube" FOREIGN KEY ("SubeId")
        REFERENCES "Subeler" ("Id"),
    CONSTRAINT "FK_CariHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
        REFERENCES "Kullanici" ("Id"),
    CONSTRAINT "CK_CariHareket_Borc" CHECK ("Borc" >= 0),
    CONSTRAINT "CK_CariHareket_Alacak" CHECK ("Alacak" >= 0)
);

CREATE INDEX IF NOT EXISTS "IX_CariHareket_FirmaId"
    ON "CariHareket" ("FirmaId");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_SubeId"
    ON "CariHareket" ("SubeId");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_CariId"
    ON "CariHareket" ("CariId");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_HareketTarihi"
    ON "CariHareket" ("HareketTarihi");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_FirmaId_SubeId_HareketTarihi"
    ON "CariHareket" ("FirmaId", "SubeId", "HareketTarihi");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_CariId_HareketTarihi"
    ON "CariHareket" ("CariId", "HareketTarihi");

CREATE INDEX IF NOT EXISTS "IX_CariHareket_Kaynak"
    ON "CariHareket" ("KaynakTipi", "KaynakId");
